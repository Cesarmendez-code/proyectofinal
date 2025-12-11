using System.Net.Http.Json;
using LavadoAuto.Aplication.Dtos;

namespace Auto_Lavado.Frontend
{
    public class EmpleadoService
    {
        private readonly HttpClient _http;
        private readonly ApiConfig _config;

        public EmpleadoService(HttpClient http, ApiConfig config)
        {
            _http = http;
            _config = config;
        }

        // Obtener todos los empleados
        public async Task<List<EmpleadoDto>> GetAllAsync()
        {
            var result = await _http.GetFromJsonAsync<List<EmpleadoDto>>($"{_config.ApiBaseUrl}/api/empleado");
            return result ?? new List<EmpleadoDto>();
        }

        // Obtener un empleado por ID
        public async Task<EmpleadoDto?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<EmpleadoDto>($"{_config.ApiBaseUrl}/api/empleado/{id}");
        }

        // Crear un nuevo empleado
        public async Task<bool> CreateAsync(EmpleadoDto empleado)
        {
            var response = await _http.PostAsJsonAsync($"{_config.ApiBaseUrl}/api/empleado", empleado);
            return response.IsSuccessStatusCode;
        }

        // Actualizar un empleado existente
        public async Task<bool> UpdateAsync(int id, EmpleadoDto empleado)
        {
            var response = await _http.PutAsJsonAsync($"{_config.ApiBaseUrl}/api/empleado/{id}", empleado);
            return response.IsSuccessStatusCode;
        }

        // Eliminar un empleado
        public async Task<bool> DeleteAsync(int id)
        {
            string idtex = id.ToString();
            Console.WriteLine(idtex);
            var response = await _http.DeleteAsync($"{_config.ApiBaseUrl}/api/empleado/{idtex}");
            return response.IsSuccessStatusCode;
        }
    }
}