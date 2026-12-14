using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using etlc_rms.Common;
using etlc_rms.contracts.Auth;
using etlc_rms.contracts.Common;
using Newtonsoft.Json;

namespace etlc_rms.Services.Http
{
    public class ApiException : Exception
    {
        public HttpStatusCode? StatusCode { get; private set; }
        public bool IsServiceUnavailable { get; private set; }

        public ApiException(string message, HttpStatusCode? statusCode = null, bool isServiceUnavailable = false)
            : base(message)
        {
            StatusCode = statusCode;
            IsServiceUnavailable = isServiceUnavailable;
        }
    }

    public sealed class ApiClient
    {
        private static readonly HttpClient SharedHttpClient = CreateHttpClient();
        private readonly Session _session;
        private readonly SemaphoreSlim _refreshLock = new SemaphoreSlim(1, 1);

        public event EventHandler SessionExpired;

        public ApiClient(Session session)
        {
            _session = session;
        }

        private static HttpClient CreateHttpClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5080/"),
                Timeout = TimeSpan.FromSeconds(30)
            };
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        public Task<ApiResponse<T>> GetAsync<T>(string relativeUrl, bool requiresAuth = true)
        {
            return SendAsync<T>(HttpMethod.Get, relativeUrl, null, requiresAuth, true);
        }

        public Task<ApiResponse<T>> PostAsync<T>(string relativeUrl, object body, bool requiresAuth = true)
        {
            return SendAsync<T>(HttpMethod.Post, relativeUrl, body, requiresAuth, true);
        }

        public Task<ApiResponse<T>> PutAsync<T>(string relativeUrl, object body, bool requiresAuth = true)
        {
            return SendAsync<T>(HttpMethod.Put, relativeUrl, body, requiresAuth, true);
        }

        public Task<ApiResponse<T>> DeleteAsync<T>(string relativeUrl, bool requiresAuth = true)
        {
            return SendAsync<T>(HttpMethod.Delete, relativeUrl, null, requiresAuth, true);
        }

        public async Task<byte[]> GetBytesAsync(string relativeUrl)
        {
            try
            {
                using (var request = BuildRequest(HttpMethod.Get, relativeUrl, null, true))
                using (var response = await SharedHttpClient.SendAsync(request).ConfigureAwait(false))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        return await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                    }

                    string raw = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var parsed = TryDeserialize<ApiResponse<object>>(raw);
                    string msg = (parsed != null && !string.IsNullOrWhiteSpace(parsed.Message))
                        ? parsed.Message
                        : GetDefaultStatusMessage(response.StatusCode);
                    throw new ApiException(msg, response.StatusCode);
                }
            }
            catch (ApiException)
            {
                throw;
            }
            catch (HttpRequestException)
            {
                throw new ApiException("Cannot reach the local ETLC RMS service.", null, true);
            }
        }

        public async Task<ApiResponse<T>> PostFileAsync<T>(string relativeUrl, string filePath)
        {
            try
            {
                byte[] bytes = System.IO.File.ReadAllBytes(filePath);
                string fileName = System.IO.Path.GetFileName(filePath);
                using (var content = new MultipartFormDataContent())
                using (var fileContent = new ByteArrayContent(bytes))
                using (var request = new HttpRequestMessage(HttpMethod.Post, relativeUrl))
                {
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                    content.Add(fileContent, "file", fileName);
                    request.Content = content;

                    if (!string.IsNullOrEmpty(_session.AccessToken))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.AccessToken);
                    }

                    using (var response = await SharedHttpClient.SendAsync(request).ConfigureAwait(false))
                    {
                        string raw = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        var parsed = TryDeserialize<ApiResponse<T>>(raw);
                        if (response.IsSuccessStatusCode && parsed != null && parsed.Success)
                        {
                            return parsed;
                        }

                        string msg = (parsed != null && !string.IsNullOrWhiteSpace(parsed.Message))
                            ? parsed.Message
                            : GetDefaultStatusMessage(response.StatusCode);
                        throw new ApiException(msg, response.StatusCode);
                    }
                }
            }
            catch (ApiException)
            {
                throw;
            }
            catch (HttpRequestException)
            {
                throw new ApiException("Cannot reach the local ETLC RMS service.", null, true);
            }
        }

        private async Task<ApiResponse<T>> SendAsync<T>(
            HttpMethod method,
            string relativeUrl,
            object body,
            bool requiresAuth,
            bool allowRefreshRetry)
        {
            try
            {
                using (var request = BuildRequest(method, relativeUrl, body, requiresAuth))
                using (var response = await SharedHttpClient.SendAsync(request).ConfigureAwait(false))
                {
                    if (response.StatusCode == HttpStatusCode.Unauthorized && requiresAuth && allowRefreshRetry && !string.IsNullOrEmpty(_session.RefreshToken))
                    {
                        bool refreshed = await TryRefreshTokenAsync().ConfigureAwait(false);
                        if (refreshed)
                        {
                            return await SendAsync<T>(method, relativeUrl, body, requiresAuth, false).ConfigureAwait(false);
                        }

                        _session.Clear();
                        RaiseSessionExpired();
                        throw new ApiException("Your session has expired. Please sign in again.", HttpStatusCode.Unauthorized);
                    }

                    string raw = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    ApiResponse<T> parsed = TryDeserialize<ApiResponse<T>>(raw);

                    if (response.IsSuccessStatusCode)
                    {
                        if (parsed != null)
                        {
                            return parsed;
                        }
                        return ApiResponse<T>.Ok(default(T));
                    }

                    string errorMessage = (parsed != null && !string.IsNullOrWhiteSpace(parsed.Message))
                        ? parsed.Message
                        : GetDefaultStatusMessage(response.StatusCode);

                    throw new ApiException(errorMessage, response.StatusCode);
                }
            }
            catch (ApiException)
            {
                throw;
            }
            catch (HttpRequestException)
            {
                throw new ApiException(
                    "Cannot reach the local ETLC RMS service (http://localhost:5080). Please make sure the ETLC RMS API service is running, then click Retry.",
                    null,
                    true);
            }
            catch (TaskCanceledException)
            {
                throw new ApiException(
                    "The request to the local ETLC RMS service timed out. Please verify the service is running and try again.",
                    null,
                    true);
            }
        }

        private HttpRequestMessage BuildRequest(HttpMethod method, string relativeUrl, object body, bool requiresAuth)
        {
            var request = new HttpRequestMessage(method, relativeUrl);
            if (requiresAuth && !string.IsNullOrEmpty(_session.AccessToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.AccessToken);
            }

            if (body != null)
            {
                string json = JsonConvert.SerializeObject(body);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            return request;
        }

        private async Task<bool> TryRefreshTokenAsync()
        {
            await _refreshLock.WaitAsync().ConfigureAwait(false);
            try
            {
                if (string.IsNullOrEmpty(_session.RefreshToken))
                {
                    return false;
                }

                var payload = new RefreshTokenRequest { RefreshToken = _session.RefreshToken };
                using (var req = BuildRequest(HttpMethod.Post, "api/auth/refresh", payload, false))
                using (var resp = await SharedHttpClient.SendAsync(req).ConfigureAwait(false))
                {
                    if (!resp.IsSuccessStatusCode)
                    {
                        return false;
                    }

                    string raw = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var parsed = TryDeserialize<ApiResponse<LoginResponse>>(raw);
                    if (parsed != null && parsed.Success && parsed.Data != null)
                    {
                        _session.SetLogin(parsed.Data);
                        return true;
                    }
                    return false;
                }
            }
            catch
            {
                return false;
            }
            finally
            {
                _refreshLock.Release();
            }
        }

        private static TResult TryDeserialize<TResult>(string json) where TResult : class
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }
            try
            {
                return JsonConvert.DeserializeObject<TResult>(json);
            }
            catch
            {
                return null;
            }
        }

        private static string GetDefaultStatusMessage(HttpStatusCode statusCode)
        {
            switch (statusCode)
            {
                case HttpStatusCode.BadRequest:
                    return "Please check the entered information and try again.";
                case HttpStatusCode.Unauthorized:
                    return "Your session is invalid or expired. Please sign in again.";
                case HttpStatusCode.Forbidden:
                    return "You do not have permission to perform this action.";
                case HttpStatusCode.NotFound:
                    return "The requested record was not found.";
                case HttpStatusCode.Conflict:
                    return "This action conflicts with existing data.";
                default:
                    return "Unable to complete the request. Please try again.";
            }
        }

        private void RaiseSessionExpired()
        {
            var handler = SessionExpired;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
