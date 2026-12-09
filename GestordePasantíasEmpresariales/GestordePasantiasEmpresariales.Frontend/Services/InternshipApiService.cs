using System.Net.Http.Json;
using GestordePasantiasEmpresariales.Frontend.Models;

namespace GestordePasantiasEmpresariales.Frontend.Services
{
    public class InternshipApiService
    {
        private readonly HttpClient _http;

        public InternshipApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<InternshipModel>> GetAllAsync()
        {
            return await _http.GetFromJsonAsync<List<InternshipModel>>(
                "api/Internship") ?? new();
        }

        public async Task<InternshipModel?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<InternshipModel>(
                $"api/Internship/{id}");
        }

        public async Task CreateAsync(InternshipModel item)
        {
            var dto = new
            {
                item.Title,
                item.Description,
                item.StartDate,
                item.EndDate,
                item.StudentId
            };

            using var response = await _http.PostAsJsonAsync(
                "api/Internship", dto);

            await ValidateResponse(response);
        }

        public async Task UpdateAsync(InternshipModel item)
        {
            var dto = new
            {
                item.Title,
                item.Description,
                item.StartDate,
                item.EndDate,
                item.StudentId,
                item.IsActive
            };

            using var response = await _http.PutAsJsonAsync(
                $"api/Internship/{item.InternshipId}", dto);

            await ValidateResponse(response);
        }

        public async Task DeleteAsync(int id)
        {
            using var response = await _http.DeleteAsync(
                $"api/Internship/{id}");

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
