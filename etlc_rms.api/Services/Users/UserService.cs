using etlc_rms.api.Services.Audit;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Users;
using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Identity;
using etlc_rms.domain.Exceptions;
using etlc_rms.infrastructure.Data;
using etlc_rms.infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Users;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetUsersAsync(PagedRequest request, bool includeArchived, CancellationToken cancellationToken);
    Task<UserDto> GetUserByIdAsync(int id, CancellationToken cancellationToken);
    Task<UserDto> CreateUserAsync(CreateUserRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<UserDto> UpdateUserAsync(int id, UpdateUserRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task DeactivateUserAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task ActivateUserAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task ArchiveUserAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task RestoreUserAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task ResetPasswordAsync(int id, ResetPasswordRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<List<RoleDto>> GetRolesAsync(CancellationToken cancellationToken);
    Task<List<PermissionDto>> GetAllPermissionsAsync(CancellationToken cancellationToken);
    Task<RoleDto> UpdateRolePermissionsAsync(int roleId, UpdateRolePermissionsRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
}

public sealed class UserService : IUserService
{
    private readonly RmsDbContext _db;
    private readonly IPasswordService _passwordService;
    private readonly IAuditService _auditService;

    public UserService(RmsDbContext db, IPasswordService passwordService, IAuditService auditService)
    {
        _db = db;
        _passwordService = passwordService;
        _auditService = auditService;
    }

    public async Task<PagedResult<UserDto>> GetUsersAsync(PagedRequest request, bool includeArchived, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = (includeArchived ? _db.Users.IgnoreQueryFilters() : _db.Users)
            .AsNoTracking()
            .Include(u => u.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(u =>
                u.Username.Contains(term) ||
                u.FullName.Contains(term) ||
                (u.Email != null && u.Email.Contains(term)) ||
                u.Role.Name.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(u => u.IsDeleted)
            .ThenBy(u => u.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => MapUserDto(u))
            .ToListAsync(cancellationToken);

        return new PagedResult<UserDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<UserDto> GetUserByIdAsync(int id, CancellationToken cancellationToken)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        return MapUserDto(user);
    }

    public async Task<UserDto> CreateUserAsync(CreateUserRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        if (request is null)
        {
            throw new ArgumentException("Request body is required.");
        }

        var username = (request.Username ?? string.Empty).Trim();
        var fullName = (request.FullName ?? string.Empty).Trim();
        var password = request.Password ?? string.Empty;

        if (username.Length < 3)
        {
            throw new ArgumentException("Username must be at least 3 characters.");
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Full name is required.");
        }

        if (password.Length < 8)
        {
            throw new ArgumentException("Password must be at least 8 characters.");
        }

        var duplicate = await _db.Users.IgnoreQueryFilters()
            .AnyAsync(u => u.Username == username, cancellationToken);
        if (duplicate)
        {
            throw new DomainException($"Username '{username}' is already taken.", "CONFLICT");
        }

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken)
            ?? throw new ArgumentException("Selected role does not exist.");

        var user = new User
        {
            Username = username,
            FullName = fullName,
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            RoleId = role.Id,
            IsActive = true,
            MustChangePassword = true
        };
        user.PasswordHash = _passwordService.HashPassword(user, password);

        _db.Users.Add(user);

        _auditService.AddLog(
            actorUserId,
            actorUsername,
            "Users.Create",
            nameof(User),
            user.Id,
            null,
            new { user.Username, user.FullName, Role = role.Name });

        await _db.SaveChangesAsync(cancellationToken);

        user.Role = role;
        return MapUserDto(user);
    }

    public async Task<UserDto> UpdateUserAsync(int id, UpdateUserRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.FullName))
        {
            throw new ArgumentException("Full name is required.");
        }

        var user = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        var newRole = await _db.Roles.FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken)
            ?? throw new ArgumentException("Selected role does not exist.");

        if (user.Role.Name == Roles.Manager && newRole.Name != Roles.Manager && user.IsActive)
        {
            var activeManagers = await _db.Users
                .CountAsync(u => u.IsActive && u.Role.Name == Roles.Manager && u.Id != user.Id, cancellationToken);
            if (activeManagers == 0)
            {
                throw new DomainException("Cannot change the role of the last active Manager.");
            }
        }

        var oldValues = new { user.FullName, user.Email, user.Phone, Role = user.Role.Name };

        user.FullName = request.FullName.Trim();
        user.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        user.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        user.RoleId = newRole.Id;
        user.Role = newRole;

        _auditService.AddLog(
            actorUserId,
            actorUsername,
            "Users.Update",
            nameof(User),
            user.Id,
            oldValues,
            new { user.FullName, user.Email, user.Phone, Role = newRole.Name });

        await _db.SaveChangesAsync(cancellationToken);
        return MapUserDto(user);
    }

    public async Task DeactivateUserAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var user = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        if (!user.IsActive)
        {
            return;
        }

        if (user.Role.Name == Roles.Manager)
        {
            var otherActiveManagers = await _db.Users
                .CountAsync(u => u.IsActive && u.Role.Name == Roles.Manager && u.Id != user.Id, cancellationToken);
            if (otherActiveManagers == 0)
            {
                throw new DomainException("The last active Manager cannot be deactivated.");
            }
        }

        user.IsActive = false;

        var activeTokens = await _db.RefreshTokens
            .Where(rt => rt.UserId == user.Id && !rt.RevokedAtUtc.HasValue)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        foreach (var token in activeTokens)
        {
            token.RevokedAtUtc = now;
            token.RevokedReason = "UserDeactivated";
        }

        _auditService.AddLog(
            actorUserId,
            actorUsername,
            "Users.Deactivate",
            nameof(User),
            user.Id,
            new { IsActive = true },
            new { IsActive = false });

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ActivateUserAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        user.IsActive = true;
        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;

        _auditService.AddLog(
            actorUserId,
            actorUsername,
            "Users.Activate",
            nameof(User),
            user.Id,
            new { IsActive = false },
            new { IsActive = true });

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ArchiveUserAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var user = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        if (user.Role.Name == Roles.Manager && user.IsActive)
        {
            var otherActiveManagers = await _db.Users
                .CountAsync(u => u.IsActive && u.Role.Name == Roles.Manager && u.Id != user.Id, cancellationToken);
            if (otherActiveManagers == 0)
            {
                throw new DomainException("The last active Manager cannot be archived.");
            }
        }

        user.IsActive = false;
        var activeTokens = await _db.RefreshTokens
            .Where(rt => rt.UserId == user.Id && !rt.RevokedAtUtc.HasValue)
            .ToListAsync(cancellationToken);
        var now = DateTime.UtcNow;
        foreach (var token in activeTokens)
        {
            token.RevokedAtUtc = now;
            token.RevokedReason = "UserArchived";
        }

        _db.Users.Remove(user);
        _auditService.AddLog(actorUserId, actorUsername, "Users.Archive", nameof(User), user.Id, new { user.Username, user.FullName }, new { IsDeleted = true });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RestoreUserAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var user = await _db.Users.IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        user.IsDeleted = false;
        user.IsActive = true;
        _auditService.AddLog(actorUserId, actorUsername, "Users.Restore", nameof(User), user.Id, new { IsDeleted = true }, new { IsDeleted = false });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ResetPasswordAsync(int id, ResetPasswordRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrEmpty(request.NewPassword) || request.NewPassword.Length < 8)
        {
            throw new ArgumentException("New password must be at least 8 characters.");
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        user.PasswordHash = _passwordService.HashPassword(user, request.NewPassword);
        user.MustChangePassword = true;
        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;

        var activeTokens = await _db.RefreshTokens
            .Where(rt => rt.UserId == user.Id && !rt.RevokedAtUtc.HasValue)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        foreach (var token in activeTokens)
        {
            token.RevokedAtUtc = now;
            token.RevokedReason = "PasswordReset";
        }

        _auditService.AddLog(actorUserId, actorUsername, "Users.ResetPassword", nameof(User), user.Id);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<RoleDto>> GetRolesAsync(CancellationToken cancellationToken)
    {
        return await _db.Roles
            .AsNoTracking()
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .OrderBy(r => r.Name)
            .Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                IsSystemRole = r.IsSystemRole,
                PermissionCodes = r.RolePermissions
                    .Select(rp => rp.Permission.Code)
                    .OrderBy(c => c)
                    .ToList()
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<List<PermissionDto>> GetAllPermissionsAsync(CancellationToken cancellationToken)
    {
        return await _db.Permissions
            .AsNoTracking()
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Code)
            .Select(p => new PermissionDto
            {
                Id = p.Id,
                Code = p.Code,
                Module = p.Module,
                Name = p.Name,
                Description = p.Description
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<RoleDto> UpdateRolePermissionsAsync(
        int roleId,
        UpdateRolePermissionsRequest request,
        int actorUserId,
        string actorUsername,
        CancellationToken cancellationToken)
    {
        var role = await _db.Roles
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken)
            ?? throw new KeyNotFoundException("Role not found.");

        var requestedCodes = new HashSet<string>(
            request?.PermissionCodes ?? new List<string>(),
            StringComparer.OrdinalIgnoreCase);

        if (role.Name == Roles.Manager)
        {
            if (!requestedCodes.Contains(Permissions.Users.Manage) || !requestedCodes.Contains(Permissions.Roles.Manage))
            {
                throw new DomainException("Manager role must retain Users.Manage and Roles.Manage permissions.");
            }
        }

        var allPermissions = await _db.Permissions
            .ToDictionaryAsync(p => p.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

        var oldCodes = role.RolePermissions
            .Select(rp => rp.Permission.Code)
            .OrderBy(c => c)
            .ToList();

        var existingByCode = role.RolePermissions
            .ToDictionary(rp => rp.Permission.Code, StringComparer.OrdinalIgnoreCase);

        foreach (var existing in role.RolePermissions.ToList())
        {
            if (!requestedCodes.Contains(existing.Permission.Code))
            {
                _db.RolePermissions.Remove(existing);
            }
        }

        foreach (var code in requestedCodes)
        {
            if (!existingByCode.ContainsKey(code) && allPermissions.TryGetValue(code, out var permission))
            {
                _db.RolePermissions.Add(new RolePermission
                {
                    RoleId = role.Id,
                    PermissionId = permission.Id
                });
            }
        }

        var newCodes = requestedCodes
            .Where(c => allPermissions.ContainsKey(c))
            .OrderBy(c => c)
            .ToList();

        _auditService.AddLog(
            actorUserId,
            actorUsername,
            "Roles.UpdatePermissions",
            nameof(Role),
            role.Id,
            oldCodes,
            newCodes);

        await _db.SaveChangesAsync(cancellationToken);

        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            IsSystemRole = role.IsSystemRole,
            PermissionCodes = newCodes
        };
    }

    private static UserDto MapUserDto(User u)
    {
        return new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            FullName = u.FullName,
            Email = u.Email,
            Phone = u.Phone,
            RoleId = u.RoleId,
            RoleName = u.Role.Name,
            IsActive = u.IsActive,
            IsDeleted = u.IsDeleted,
            MustChangePassword = u.MustChangePassword,
            LastLoginUtc = u.LastLoginUtc,
            CreatedAtUtc = u.CreatedAtUtc
        };
    }
}
