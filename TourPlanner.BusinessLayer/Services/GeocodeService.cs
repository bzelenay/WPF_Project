using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Project.Models; // Make sure this is the correct namespace for your GeocodeResponse classes

namespace Project.BusinessLayer
{
    public class GeocodeService
    {
        private readonly HttpClient _httpClient;
        private const string ApiKey = "5b3ce3597851110001cf6248e166c81392fb46989925fca7856168ed";   // Kommt dann in die config
        private const string BaseUrl = "https://api.openrouteservice.org/geocode/search";           // Kommt dann in die config

        public GeocodeService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<GeocodeResponse?> GeocodeAddressAsync(string address)
        {
            var url = $"{BaseUrl}?api_key={ApiKey}&text={Uri.EscapeDataString(address)}";
            try
            {
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var geocodeResponse = JsonSerializer.Deserialize<GeocodeResponse>(content, options);
                return geocodeResponse;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
