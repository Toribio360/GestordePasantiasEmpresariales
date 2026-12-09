using System.Net;
using System.Net.Http.Json;
using GestordePasantiasEmpresariales.Frontend.Models;
using GestordePasantiasEmpresariales.Frontend.Authentication;

namespace GestordePasantiasEmpresariales.Frontend.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _http;

        private readonly CustomAuthStateProvider _authState;

        public AuthApiService(
            HttpClient http,
            CustomAuthStateProvider authState)
        {
            _http = http;
            _authState = authState;
        }

        public async Task<string?> LoginAsync(
            LoginRequest request)
        {
            try
            {
                using var response =
                    await _http.PostAsJsonAsync(
                        "api/Auth/login", request);

                if (response.StatusCode ==
                    HttpStatusCode.Unauthorized)
                {
                    return "Correo o contraseña incorrectos.";
                }

                if (response.StatusCode ==
                    HttpStatusCode.TooManyRequests)
                {
                    return "Demasiados intentos. Espera un minuto.";
                }

                if (!response.IsSuccessStatusCode)
                {
                    return "No se pudo iniciar sesión.";
                }

                var session = await response.Content
                    .ReadFromJsonAsync<LoginResponse>();

                if (session == null ||
                    string.IsNullOrWhiteSpace(session.Token) ||
                    session.Role != "Administrador" ||
                    session.ExpiresAt.ToUniversalTime()
                        <= DateTime.UtcNow)
                {
                    return "La sesión recibida no es válida.";
                }

                _authState.Login(session);

                return null;
            }
            catch (HttpRequestException)
            {
                return "No se pudo conectar con el servidor.";
            }
            catch (System.Text.Json.JsonException)
            {
                return "Respuesta incorrecta del servidor.";
            }
            catch (TaskCanceledException)
            {
                return "La solicitud tardó demasiado.";
            }
        }

        public void Logout()
        {
            _authState.Logout();
        }
    }
}
