using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace DartsApi.Services
{
    public class DartsService
    {
        private readonly HttpClient _client;
        private readonly string _baseUrl = "https://darts.sulla.hu/darts";

        public DartsService()
        {
            _client = new HttpClient();
        }

        // READ (Összes)
        public async Task<List<Darts>> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<List<Darts>>(_baseUrl) ?? new List<Darts>();
        }

        // READ (Egy konkrét ID alapján)
        public async Task<Darts?> GetByIdAsync(int id)
        {
            var response = await _client.GetAsync($"{_baseUrl}/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<Darts>();
        }

        // CREATE (Új hozzáadása - POST)
        public async Task<bool> CreateAsync(Darts ujJatekos)
        {
            var response = await _client.PostAsJsonAsync(_baseUrl, ujJatekos);
            return response.IsSuccessStatusCode;
        }

        // UPDATE (Módosítás - PUT)
        public async Task<bool> UpdateAsync(int id, Darts modositottJatekos)
        {
            var response = await _client.PutAsJsonAsync($"{_baseUrl}/{id}", modositottJatekos);
            return response.IsSuccessStatusCode;
        }

        // DELETE (Törlés - DELETE)
        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _client.DeleteAsync($"{_baseUrl}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
