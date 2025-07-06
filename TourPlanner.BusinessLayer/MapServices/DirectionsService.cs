using Project.Models.Directions;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using log4net;
using System;

namespace Project.BusinessLayer
{
    public class DirectionsService : IDirectionsService
    {
        private readonly ILog _log;
        private readonly HttpClient _httpClient;

        public DirectionsService(ILog logger)
        {
            _log = logger;
            _httpClient = new HttpClient();
        }

        private const string ApiKey = "5b3ce3597851110001cf6248e166c81392fb46989925fca7856168ed";
        private const string BaseUrl = "https://api.openrouteservice.org/v2/directions/";

        public async Task<DirectionsResponse?> GetDirectionsAsync(string transportType, double[] fromCoords, double[] toCoords)
        {
            var start = string.Format(CultureInfo.InvariantCulture, "{0},{1}", fromCoords[0], fromCoords[1]);
            var end = string.Format(CultureInfo.InvariantCulture, "{0},{1}", toCoords[0], toCoords[1]);
            var url = $"{BaseUrl}{transportType}?api_key={ApiKey}&start={start}&end={end}&geometry_format=geojson";

            try
            {
                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                //_log.Debug($"Directions API response: {content}"); to much clutter

                if (!response.IsSuccessStatusCode)
                {
                    _log.Warn($"Directions API failed with status: {response.StatusCode}");
                    return null;
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var directions = JsonSerializer.Deserialize<DirectionsResponse>(content, options);
                if (directions == null)          
                    _log.Warn("Deserialized DirectionsResponse is null.");
                if (directions.BBox == null)
                    _log.Warn("DirectionsResponse.Bbox is null!");


                return directions;
            }
            catch (Exception ex)
            {
                _log.Error("Error fetching or parsing directions from API.", ex);
                return null;
            }
        }
    }
}
