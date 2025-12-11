using System.Net.Http.Json;
using LavadoAuto.Aplication.Dtos;

namespace Auto_Lavado.Frontend
{
    public class VehiculoService
    {
        private readonly HttpClient _http;
        private readonly ApiConfig _config;

        public VehiculoService(HttpClient http, ApiConfig config)
        {
            _http = http;
            _config = config;
        }

        // Obtener todos los vehículos
        public async Task<List<VehiculoDto>> GetAllAsync()
        {
            var result = await _http.GetFromJsonAsync<List<VehiculoDto>>($"{_config.ApiBaseUrl}/api/vehiculo");
            return result ?? new List<VehiculoDto>();
        }

        // Obtener un vehículo por ID
        public async Task<VehiculoDto?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<VehiculoDto>($"{_config.ApiBaseUrl}/api/vehiculo/{id}");
        }

        // Crear un nuevo vehículo
        public async Task<bool> CreateAsync(VehiculoDto vehiculo)
        {
            var response = await _http.PostAsJsonAsync($"{_config.ApiBaseUrl}/api/vehiculo", vehiculo);
            return response.IsSuccessStatusCode;
        }

        // Actualizar un vehículo existente
        public async Task<bool> UpdateAsync(int id, VehiculoDto vehiculo)
        {
            var response = await _http.PutAsJsonAsync($"{_config.ApiBaseUrl}/api/vehiculo/{id}", vehiculo);
            return response.IsSuccessStatusCode;
        }

        // Eliminar un vehículo
        public async Task<bool> DeleteAsync(int id)
        {
            string idtex = id.ToString();
            Console.WriteLine(idtex);
            var response = await _http.DeleteAsync($"{_config.ApiBaseUrl}/api/vehiculo/{idtex}");
            return response.IsSuccessStatusCode;
        }
    }
}