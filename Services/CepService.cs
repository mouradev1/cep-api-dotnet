using System.Net.Http;
using System.Text.Json;
using MinhaApi.Models;

namespace MinhaApi.Services
{
    public class CepService
    {
        private readonly HttpClient _httpClient;

        public CepService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CepResponse?> BuscarCepAsync(string cep)
        {
            var url = $"https://cep.mrmoura.com.br/cep/{cep}";
            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) return null;
            var result = JsonSerializer.Deserialize<CepResponse>(content);
            return result;
        }
    }
}