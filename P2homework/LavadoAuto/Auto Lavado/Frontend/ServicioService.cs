
using LavadoAuto.Aplication.Dtos;
using System.Net.Http.Json;

namespace Auto_Lavado.Frontend
{
    public class ServicioService
    {
        private readonly HttpClient _http;
        private readonly ApiConfig _config;

        public ServicioService(HttpClient http, ApiConfig config)
        {
            _http = http;
            _config = config;
        }

        // Obtener todos los servicios
        public async Task<List<ServicioDto>> GetAllAsync()
        {
            var result = await _http.GetFromJsonAsync<List<ServicioDto>>($"{_config.ApiBaseUrl}/api/servicio");
            return result ?? new List<ServicioDto>();
        }

        // Obtener un servicio por ID
        public async Task<ServicioDto?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<ServicioDto>($"{_config.ApiBaseUrl}/api/servicio/{id}");
        }

        // Crear un nuevo servicio
        public async Task<bool> CreateAsync(ServicioDto servicio)
        {
            var response = await _http.PostAsJsonAsync($"{_config.ApiBaseUrl}/api/servicio", servicio);
            return response.IsSuccessStatusCode;
        }

        // Actualizar un servicio existente
        public async Task<bool> UpdateAsync(int id, ServicioDto servicio)
        {
            var response = await _http.PutAsJsonAsync($"{_config.ApiBaseUrl}/api/servicio/{id}", servicio);
            return response.IsSuccessStatusCode;
        }

        // Eliminar un servicio
        public async Task<bool> DeleteAsync(int id)
        {
            string idtex = id.ToString();
            Console.WriteLine(idtex);
            var response = await _http.DeleteAsync($"{_config.ApiBaseUrl}/api/servicio/{idtex}");
            return response.IsSuccessStatusCode;
        }
    }
}