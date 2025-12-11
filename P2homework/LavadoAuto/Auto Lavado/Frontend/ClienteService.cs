
using System.Net.Http.Json;

using LavadoAuto.Aplication.Dtos;
namespace Auto_Lavado.Frontend
{
        public class ClienteService
        {
            private readonly HttpClient _http;
            private readonly ApiConfig _config;

            public ClienteService(HttpClient http, ApiConfig config)
            {
                _http = http;
                _config = config;
            }

            // Obtener todos los clientes
            public async Task<List<ClienteDTO>> GetAllAsync()
            {
                var result = await _http.GetFromJsonAsync<List<ClienteDTO>>($"{_config.ApiBaseUrl}/api/cliente");
                return result ?? new List<ClienteDTO>();
            }

            // Obtener un cliente por ID
            public async Task<ClienteDTO?> GetByIdAsync(int id)
            {
                return await _http.GetFromJsonAsync<ClienteDTO>($"{_config.ApiBaseUrl}/api/cliente/{id}");
            }

            // Crear un nuevo cliente
            public async Task<bool> CreateAsync(ClienteDTO cliente)
            {
                var response = await _http.PostAsJsonAsync($"{_config.ApiBaseUrl}/api/cliente", cliente);
                return response.IsSuccessStatusCode;
            }

            // Actualizar un cliente existente
            public async Task<bool> UpdateAsync(int id, ClienteDTO cliente)
            {
                var response = await _http.PutAsJsonAsync($"{_config.ApiBaseUrl}/api/cliente/{id}", cliente);
                return response.IsSuccessStatusCode;
            }

            
            public async Task<bool> DeleteAsync(int id)
            {
          

            string idtex = id.ToString();
            Console.WriteLine(idtex);
            var response = await _http.DeleteAsync($"{_config.ApiBaseUrl}/api/cliente/{idtex}");
                return response.IsSuccessStatusCode;
            }
        }
    }
