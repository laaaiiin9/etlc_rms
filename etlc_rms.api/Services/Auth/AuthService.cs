using etlc_rms.api.Services.Audit;
using etlc_rms.contracts.Auth;
using etlc_rms.contracts.Common;
using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Identity;
using etlc_rms.domain.Exceptions;
using etlc_rms.infrastructure.Data;
using etlc_rms.infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Auth;

public interface IAuthService
{
    Task<SetupStatusResponse> GetSetupStatusAsync(CancellationToken cancellationToken);
    Task<LoginResponse> SetupFirstManagerAsync(SetupManagerRequest request, CancellationToken cancellationToken);
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<LoginResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken);
    Task LogoutAsync(int userId, string username, LogoutRequest request, CancellationToken cancellationToken);
    Task ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken cancellationToken);
    Task<CurrentUserDto> GetCurrentUserAsync(int userId, CancellationToken cancellationToken);
}

public sealed class AuthService : IAuthService
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private readonly RmsDbContext _db;
    private readonly IPasswordService _passwordService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IAuditService _auditService;

    public AuthService(
        RmsDbContext db,
        IPasswordService passwordService,
        IJwtTokenService jwtTokenService,
        IAuditService auditService)
    {
        _db = db;
        _passwordService = passwordService;
        _jwtTokenService = jwtTokenService;
        _auditService = auditService;
    }

    public async Task<SetupStatusResponse> GetSetupStatusAsync(CancellationToken cancellationToken)
    {
        var anyUsers = await _db.Users.IgnoreQueryFilters().AnyAsync(cancellationToken);
        var storeName = await _db.StoreSettings
            .AsNoTracking()
            .Select(s => s.StoreName)
            .FirstOrDefaultAsync(cancellationToken);

        return new SetupStatusResponse
        {
            RequiresSetup = !anyUsers,
            StoreName = storeName ?? "ETLC Retail Store"
        };
    }

    public async Task<LoginResponse> SetupFirstManagerAsync(SetupManagerRequest request, CancellationToken cancellationToken)
    {
        if (request is null)
        {
            throw new ArgumentException("Request body is required.");
        }

        var username = (request.Username ?? string.Empty).Trim();
        var fullName = (request.FullName ?? string.Empty).Trim();
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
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

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var anyUserExists = await _db.Users.IgnoreQueryFilters().AnyAsync(cancellationToken);
        if (anyUserExists)
        {
            throw new DomainException("Initial setup has already been completed.", "CONFLICT");
        }

        var managerRole = await _db.Roles
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Name == Roles.Manager, cancellationToken)
            ?? throw new DomainException("Manager role is not seeded.");

        if (!string.IsNullOrWhiteSpace(request.StoreName))
        {
            var settings = await _db.StoreSettings.FirstOrDefaultAsync(cancellationToken);
            if (settings is not null)
            {
                settings.StoreName = request.StoreName.Trim();
            }
        }

        var user = new User
        {
            Username = username,
            FullName = fullName,
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            RoleId = managerRole.Id,
            IsActive = true,
            MustChangePassword = false,
            LastLoginUtc = DateTime.UtcNow
        };
        user.PasswordHash = _passwordService.HashPassword(user, password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        var permissions = managerRole.RolePermissions
            .Select(rp => rp.Permission.Code)
            .OrderBy(c => c)
            .ToList();

        var response = IssueTokens(user, managerRole.Name, permissions);

        _auditService.AddLog(
            user.Id,
            user.Username,
            "Setup.CreateFirstManager",
            nameof(User),
            user.Id,
            null,
            new { user.Username, user.FullName, Role = managerRole.Name });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return response;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            throw new ArgumentException("Username and password are required.");
        }

        var username = request.Username.Trim();
        var now = DateTime.UtcNow;

        var user = await _db.Users
            .Include(u => u.Role)
            .ThenInclude(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

        if (user is null)
        {
            _auditService.AddLog(null, username, "Auth.LoginFailed", nameof(User), null, null, null, "Unknown username");
            await _db.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        if (!user.IsActive)
        {
            _auditService.AddLog(user.Id, user.Username, "Auth.LoginBlocked", nameof(User), user.Id, null, null, "Account deactivated");
            await _db.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessException("This account has been deactivated. Please contact your Manager.");
        }

        if (user.LockoutEndUtc.HasValue && user.LockoutEndUtc.Value > now)
        {
            var remainingMinutes = (int)Math.Ceiling((user.LockoutEndUtc.Value - now).TotalMinutes);
            _auditService.AddLog(user.Id, user.Username, "Auth.LoginLockedOut", nameof(User), user.Id);
            await _db.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessException($"Account is locked due to failed login attempts. Try again in {remainingMinutes} minute(s).");
        }

        if (!_passwordService.VerifyPassword(user, request.Password, out var needsRehash))
        {
            user.FailedLoginAttempts++;
            if (user.FailedLoginAttempts >= MaxFailedAttempts)
            {
                user.LockoutEndUtc = now.Add(LockoutDuration);
                user.FailedLoginAttempts = 0;
                _auditService.AddLog(user.Id, user.Username, "Auth.AccountLocked", nameof(User), user.Id, null, new { user.LockoutEndUtc });
                await _db.SaveChangesAsync(cancellationToken);
                throw new UnauthorizedAccessException("Too many failed login attempts. Your account is locked for 15 minutes.");
            }

            _auditService.AddLog(user.Id, user.Username, "Auth.LoginFailed", nameof(User), user.Id, null, new { user.FailedLoginAttempts });
            await _db.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;
        user.LastLoginUtc = now;

        if (needsRehash)
        {
            user.PasswordHash = _passwordService.HashPassword(user, request.Password);
        }

        var permissions = user.Role.RolePermissions
            .Select(rp => rp.Permission.Code)
            .OrderBy(c => c)
            .ToList();

        var response = IssueTokens(user, user.Role.Name, permissions);

        _auditService.AddLog(user.Id, user.Username, "Auth.LoginSucceeded", nameof(User), user.Id);
        await _db.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task<LoginResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            throw new UnauthorizedAccessException("Refresh token is required.");
        }

        var hash = _jwtTokenService.HashToken(request.RefreshToken);
        var now = DateTime.UtcNow;

        var existing = await _db.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u.Role)
            .ThenInclude(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(rt => rt.TokenHash == hash, cancellationToken);

        if (existing is null || existing.RevokedAtUtc.HasValue || existing.ExpiresAtUtc <= now || !existing.User.IsActive)
        {
            throw new UnauthorizedAccessException("Session expired. Please sign in again.");
        }

        var permissions = existing.User.Role.RolePermissions
            .Select(rp => rp.Permission.Code)
            .OrderBy(c => c)
            .ToList();

        var (accessToken, accessExpires) = _jwtTokenService.CreateAccessToken(existing.User, existing.User.Role.Name, permissions);
        var (newRawRefresh, newRefreshHash, newRefreshExpires) = _jwtTokenService.CreateRefreshToken();

        var replacement = new RefreshToken
        {
            UserId = existing.UserId,
            TokenHash = newRefreshHash,
            CreatedAtUtc = now,
            ExpiresAtUtc = newRefreshExpires
        };

        _db.RefreshTokens.Add(replacement);
        await _db.SaveChangesAsync(cancellationToken);

        existing.RevokedAtUtc = now;
        existing.RevokedReason = "Rotated";
        existing.ReplacedByTokenId = replacement.Id;

        await _db.SaveChangesAsync(cancellationToken);

        return new LoginResponse
        {
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = accessExpires,
            RefreshToken = newRawRefresh,
            RefreshTokenExpiresAtUtc = newRefreshExpires,
            User = MapCurrentUser(existing.User, existing.User.Role.Name, permissions)
        };
    }

    public async Task LogoutAsync(int userId, string username, LogoutRequest request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request?.RefreshToken))
        {
            var hash = _jwtTokenService.HashToken(request.RefreshToken);
            var token = await _db.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.TokenHash == hash && rt.UserId == userId && !rt.RevokedAtUtc.HasValue, cancellationToken);

            if (token is not null)
            {
                token.RevokedAtUtc = DateTime.UtcNow;
                token.RevokedReason = "Logout";
            }
        }

        _auditService.AddLog(userId, username, "Auth.Logout", nameof(User), userId);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrEmpty(request.CurrentPassword) || string.IsNullOrEmpty(request.NewPassword))
        {
            throw new ArgumentException("Current and new passwords are required.");
        }

        if (request.NewPassword.Length < 8)
        {
            throw new ArgumentException("New password must be at least 8 characters.");
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        if (!_passwordService.VerifyPassword(user, request.CurrentPassword, out _))
        {
            throw new DomainException("Current password is incorrect.");
        }

        user.PasswordHash = _passwordService.HashPassword(user, request.NewPassword);
        user.MustChangePassword = false;

        var activeTokens = await _db.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.RevokedAtUtc.HasValue)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        foreach (var rt in activeTokens)
        {
            rt.RevokedAtUtc = now;
            rt.RevokedReason = "PasswordChanged";
        }

        _auditService.AddLog(user.Id, user.Username, "Auth.PasswordChanged", nameof(User), user.Id);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<CurrentUserDto> GetCurrentUserAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .ThenInclude(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, cancellationToken)
            ?? throw new UnauthorizedAccessException("User account is not active.");

        var permissions = user.Role.RolePermissions
            .Select(rp => rp.Permission.Code)
            .OrderBy(c => c)
            .ToList();

        return MapCurrentUser(user, user.Role.Name, permissions);
    }

    private LoginResponse IssueTokens(User user, string roleName, List<string> permissions)
    {
        var (accessToken, accessExpires) = _jwtTokenService.CreateAccessToken(user, roleName, permissions);
        var (rawRefresh, refreshHash, refreshExpires) = _jwtTokenService.CreateRefreshToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshHash,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = refreshExpires
        });

        return new LoginResponse
        {
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = accessExpires,
            RefreshToken = rawRefresh,
            RefreshTokenExpiresAtUtc = refreshExpires,
            User = MapCurrentUser(user, roleName, permissions)
        };
    }

    private static CurrentUserDto MapCurrentUser(User user, string roleName, List<string> permissions)
    {
        return new CurrentUserDto
        {
            Id = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            RoleId = user.RoleId,
            RoleName = roleName,
            MustChangePassword = user.MustChangePassword,
            Permissions = permissions
        };
    }
}
