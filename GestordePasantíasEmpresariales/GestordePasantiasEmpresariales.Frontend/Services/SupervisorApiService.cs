using System.Net.Http.Json;
using GestordePasantiasEmpresariales.Frontend.Models;

namespace GestordePasantiasEmpresariales.Frontend.Services
{
    public class SupervisorApiService
    {
        private readonly HttpClient _http;

        public SupervisorApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<SupervisorModel>> GetAllAsync()
        {
            return await _http.GetFromJsonAsync<List<SupervisorModel>>(
                "api/Supervisor") ?? new();
        }

        public async Task<SupervisorModel?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<SupervisorModel>(
                $"api/Supervisor/{id}");
        }

        public async Task CreateAsync(SupervisorModel item)
        {
            var dto = new
            {
                item.Name,
                item.Lastname,
                item.Email,
                item.PhoneNumber,
                item.CompanyId,
                item.Position,
                item.HireDate
            };

            using var response = await _http.PostAsJsonAsync(
                "api/Supervisor", dto);

            await ValidateResponse(response);
        }

        public async Task UpdateAsync(SupervisorModel item)
        {
            var dto = new
            {
                item.Name,
                item.Lastname,
                item.Email,
                item.PhoneNumber,
                item.CompanyId,
                item.Position,
                item.HireDate,
                item.IsActive
            };

            using var response = await _http.PutAsJsonAsync(
                $"api/Supervisor/{item.SupervisorId}", dto);

            await ValidateResponse(response);
        }

        public async Task DeleteAsync(int id)
        {
            using var response = await _http.DeleteAsync(
                $"api/Supervisor/{id}");

            await ValidateResponse(response);
        }

        private static async Task ValidateResponse(
            HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    string.IsNullOrWhiteSpace(message)
                    ? $"Error HTTP: {response.StatusCode}"
                    : message);
            }
        }
    }
}
