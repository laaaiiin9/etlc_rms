using System;
using System.Collections.Generic;
using etlc_rms.contracts.Auth;

namespace etlc_rms.Common
{
    public sealed class Session
    {
        private readonly HashSet<string> _permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public string AccessToken { get; private set; }
        public DateTime AccessTokenExpiresAtUtc { get; private set; }
        public string RefreshToken { get; private set; }
        public DateTime RefreshTokenExpiresAtUtc { get; private set; }
        public CurrentUserDto CurrentUser { get; private set; }

        public bool IsAuthenticated
        {
            get { return !string.IsNullOrEmpty(AccessToken) && CurrentUser != null; }
        }

        public void SetLogin(LoginResponse login)
        {
            if (login == null)
            {
                Clear();
                return;
            }

            AccessToken = login.AccessToken;
            AccessTokenExpiresAtUtc = login.AccessTokenExpiresAtUtc;
            RefreshToken = login.RefreshToken;
            RefreshTokenExpiresAtUtc = login.RefreshTokenExpiresAtUtc;
            SetCurrentUser(login.User);
        }

        public void SetCurrentUser(CurrentUserDto user)
        {
            CurrentUser = user;
            _permissions.Clear();
            if (user != null && user.Permissions != null)
            {
                foreach (var perm in user.Permissions)
                {
                    if (!string.IsNullOrWhiteSpace(perm))
                    {
                        _permissions.Add(perm);
                    }
                }
            }
        }

        public bool HasPermission(string permissionCode)
        {
            if (string.IsNullOrWhiteSpace(permissionCode))
            {
                return false;
            }
            return _permissions.Contains(permissionCode);
        }

        public bool HasAnyPermission(params string[] permissionCodes)
        {
            if (permissionCodes == null || permissionCodes.Length == 0)
            {
                return false;
            }
            for (int i = 0; i < permissionCodes.Length; i++)
            {
                if (HasPermission(permissionCodes[i]))
                {
                    return true;
                }
            }
            return false;
        }

        public void Clear()
        {
            AccessToken = null;
            RefreshToken = null;
            AccessTokenExpiresAtUtc = DateTime.MinValue;
            RefreshTokenExpiresAtUtc = DateTime.MinValue;
            CurrentUser = null;
            _permissions.Clear();
        }
    }
}
