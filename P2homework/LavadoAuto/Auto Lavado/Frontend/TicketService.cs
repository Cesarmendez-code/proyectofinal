using System.Net.Http.Json;
using LavadoAuto.Aplication.Dtos;

namespace Auto_Lavado.Frontend
{
    public class TicketService
    {
        private readonly HttpClient _http;
        private readonly ApiConfig _config;

        public TicketService(HttpClient http, ApiConfig config)
        {
            _http = http;
            _config = config;
        }

        // Obtener todos los tickets
        public async Task<List<TicketDto>> GetAllAsync()
        {
            var result = await _http.GetFromJsonAsync<List<TicketDto>>($"{_config.ApiBaseUrl}/api/ticket");
            return result ?? new List<TicketDto>();
        }

        // Obtener un ticket por ID
        public async Task<TicketDto?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<TicketDto>($"{_config.ApiBaseUrl}/api/ticket/{id}");
        }

        // Crear un nuevo ticket
        public async Task<bool> CreateAsync(TicketDto ticket)
        {
            var response = await _http.PostAsJsonAsync($"{_config.ApiBaseUrl}/api/ticket", ticket);
            return response.IsSuccessStatusCode;
        }

        // Actualizar un ticket existente
        public async Task<bool> UpdateAsync(int id, TicketDto ticket)
        {
            var response = await _http.PutAsJsonAsync($"{_config.ApiBaseUrl}/api/ticket/{id}", ticket);
            return response.IsSuccessStatusCode;
        }

        // Eliminar un ticket
        public async Task<bool> DeleteAsync(int id)
        {
            string idtex = id.ToString();
            Console.WriteLine(idtex);
            var response = await _http.DeleteAsync($"{_config.ApiBaseUrl}/api/ticket/{idtex}");
            return response.IsSuccessStatusCode;
        }
    }
}