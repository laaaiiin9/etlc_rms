using System.Threading.Tasks;
using etlc_rms.Common;
using etlc_rms.contracts.Auth;
using etlc_rms.Services.Http;

namespace etlc_rms.Services
{
    public sealed class AuthApiService
    {
        private readonly ApiClient _client;
        private readonly Session _session;

        public AuthApiService(ApiClient client, Session session)
        {
            _client = client;
            _session = session;
        }

        public async Task<SetupStatusResponse> GetSetupStatusAsync()
        {
            var response = await _client.GetAsync<SetupStatusResponse>("api/setup/status", false);
            return response.Data;
        }

        public async Task<LoginResponse> SetupFirstManagerAsync(SetupManagerRequest request)
        {
            var response = await _client.PostAsync<LoginResponse>("api/setup/manager", request, false);
            _session.SetLogin(response.Data);
            return response.Data;
        }

        public async Task<LoginResponse> LoginAsync(string username, string password)
        {
            var response = await _client.PostAsync<LoginResponse>(
                "api/auth/login",
                new LoginRequest { Username = username, Password = password },
                false);
            _session.SetLogin(response.Data);
            return response.Data;
        }

        public async Task LogoutAsync()
        {
            try
            {
                if (_session.IsAuthenticated)
                {
                    await _client.PostAsync<object>(
                        "api/auth/logout",
                        new LogoutRequest { RefreshToken = _session.RefreshToken },
                        true);
                }
            }
            catch
            {
                // Always clear local session even if the service is unreachable.
            }
            finally
            {
                _session.Clear();
            }
        }

        public async Task ChangePasswordAsync(string currentPassword, string newPassword)
        {
            await _client.PostAsync<object>(
                "api/auth/change-password",
                new ChangePasswordRequest
                {
                    CurrentPassword = currentPassword,
                    NewPassword = newPassword
                },
                true);
        }

        public async Task<CurrentUserDto> RefreshCurrentUserAsync()
        {
            var response = await _client.GetAsync<CurrentUserDto>("api/auth/me", true);
            _session.SetCurrentUser(response.Data);
            return response.Data;
        }
    }
}
