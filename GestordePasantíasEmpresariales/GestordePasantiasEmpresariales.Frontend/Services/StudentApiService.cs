using System.Net.Http.Json;
using GestordePasantiasEmpresariales.Frontend.Models;

namespace GestordePasantiasEmpresariales.Frontend.Services
{
    public class StudentApiService
    {
        private readonly HttpClient _http;

        public StudentApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<StudentModel>> GetAllAsync()
        {
            return await _http.GetFromJsonAsync<List<StudentModel>>(
                "api/Student") ?? new List<StudentModel>();
        }

        public async Task<StudentModel?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<StudentModel>(
                $"api/Student/{id}");
        }

        public async Task CreateAsync(StudentModel student)
        {
            var dto = new
            {
                student.Name,
                student.Lastname,
                student.Email,
                student.PhoneNumber,
                student.Address
            };

            var response = await _http.PostAsJsonAsync(
                "api/Student", dto);

            await ValidateResponse(response);
        }

        public async Task UpdateAsync(StudentModel student)
        {
            var dto = new
            {
                student.Name,
                student.Lastname,
                student.Email,
                student.PhoneNumber,
                student.Address,
                student.IsActive
            };

            var response = await _http.PutAsJsonAsync(
                $"api/Student/{student.StudentId}", dto);

            await ValidateResponse(response);
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/Student/{id}");

            await ValidateResponse(response);
        }

        private static async Task ValidateResponse(
            HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content
                    .ReadAsStringAsync();

                throw new Exception(
                    string.IsNullOrWhiteSpace(message)
                    ? $"Error HTTP: {response.StatusCode}"
                    : message);
            }
        }
    }
}
