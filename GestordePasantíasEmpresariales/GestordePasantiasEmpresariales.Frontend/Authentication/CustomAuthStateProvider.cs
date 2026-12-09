using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using GestordePasantiasEmpresariales.Frontend.Models;

namespace GestordePasantiasEmpresariales.Frontend.Authentication
{
    public class CustomAuthStateProvider :
        AuthenticationStateProvider
    {
        private LoginResponse? _session;

        private CancellationTokenSource? _expiration;

        private static ClaimsPrincipal Anonymous =>
            new ClaimsPrincipal(new ClaimsIdentity());

        public string? GetToken()
        {
            if (_session == null)
                return null;

            if (_session.ExpiresAt.ToUniversalTime() <= DateTime.UtcNow)
            {
                Logout();
                return null;
            }

            return _session.Token;
        }

        public override Task<AuthenticationState>
            GetAuthenticationStateAsync()
        {
            if (_session == null ||
                _session.ExpiresAt.ToUniversalTime() <= DateTime.UtcNow)
            {
                return Task.FromResult(
                    new AuthenticationState(Anonymous));
            }

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    _session.UserId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    _session.Name),

                new Claim(
                    ClaimTypes.Email,
                    _session.Email),

                new Claim(
                    ClaimTypes.Role,
                    _session.Role)
            };

            var identity = new ClaimsIdentity(claims, "jwt");

            var principal = new ClaimsPrincipal(identity);

            return Task.FromResult(
                new AuthenticationState(principal));
        }

        public void Login(LoginResponse session)
        {
            _expiration?.Cancel();
            _expiration?.Dispose();

            _session = session;

            _expiration = new CancellationTokenSource();

            NotifyAuthenticationStateChanged(
                GetAuthenticationStateAsync());

            _ = ExpireSessionAsync(
                session.ExpiresAt,
                _expiration.Token);
        }

        private async Task ExpireSessionAsync(
            DateTime expiresAt,
            CancellationToken cancellationToken)
        {
            try
            {
                var delay = expiresAt.ToUniversalTime()
                    - DateTime.UtcNow;

                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, cancellationToken);
                }

                if (!cancellationToken.IsCancellationRequested)
                {
                    Logout();
                }
            }
            catch (OperationCanceledException)
            {
                // La sesión fue reemplazada o cerrada.
            }
        }

        public void Logout()
        {
            _expiration?.Cancel();
            _expiration?.Dispose();
            _expiration = null;

            _session = null;

            NotifyAuthenticationStateChanged(
                GetAuthenticationStateAsync());
        }
    }
}
