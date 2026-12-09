using System.Net;
using System.Net.Http.Headers;

namespace GestordePasantiasEmpresariales.Frontend.Authentication
{
    public class JwtAuthorizationHandler : DelegatingHandler
    {
        private readonly CustomAuthStateProvider _authState;

        private static readonly Uri ApiAddress =
            new Uri("https://localhost:7079/");

        public JwtAuthorizationHandler(
            CustomAuthStateProvider authState)
        {
            _authState = authState;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var uri = request.RequestUri;

            bool isApi = uri != null &&
                uri.IsAbsoluteUri &&
                uri.Scheme == ApiAddress.Scheme &&
                uri.Host == ApiAddress.Host &&
                uri.Port == ApiAddress.Port;

            bool isLogin = isApi &&
                string.Equals(
                    uri!.AbsolutePath,
                    "/api/Auth/login",
                    StringComparison.OrdinalIgnoreCase);

            if (isApi && !isLogin)
            {
                var token = _authState.GetToken();

                if (!string.IsNullOrWhiteSpace(token))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue(
                            "Bearer", token);
                }
            }

            var response = await base.SendAsync(
                request,
                cancellationToken);

            if (isApi && !isLogin &&
                response.StatusCode == HttpStatusCode.Unauthorized)
            {
                _authState.Logout();
            }

            return response;
        }
    }
}
