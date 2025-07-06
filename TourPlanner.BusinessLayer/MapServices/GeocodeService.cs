using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Project.Models.Geocoding; 
using log4net;

namespace Project.BusinessLayer
{
    public class GeocodeService : IGeocodeService
    {
        private readonly HttpClient _httpClient;
        private readonly ILog _log;

        private const string ApiKey = "5b3ce3597851110001cf6248e166c81392fb46989925fca7856168ed";
        private const string BaseUrl = "https://api.openrouteservice.org/geocode/search";

        public GeocodeService(ILog logger)
        {
            _httpClient = new HttpClient();
            _log = logger;
        }

        public async Task<GeocodeResponse?> GeocodeAddressAsync(string address)
        {
            string viennaLat = "48.2081743";
            string viennaLon = "16.3738189";
            string url = $"{BaseUrl}"
                       + $"?api_key={ApiKey}"
                       + $"&text={Uri.EscapeDataString(address)}"
                       + $"&boundary.country=AT"
                       + $"&focus.point.lat={viennaLat}"
                       + $"&focus.point.lon={viennaLon}";

            try
            {
                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                //_log.Debug($"Geocode API response: {content}");

                if (!response.IsSuccessStatusCode)
                {
                    _log.Warn($"Geocode API failed with status: {response.StatusCode}");
                    return null;
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var geocodeResponse = JsonSerializer.Deserialize<GeocodeResponse>(content, options);
                if (geocodeResponse == null)
                {
                    _log.Warn("Deserialized GeocodeResponse is null.");
                }

                return geocodeResponse;
            }
            catch (Exception ex)
            {
                _log.Error("Error fetching or parsing geocode response.", ex);
                return null;
            }
        }
    }
}
