using Project.Models;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Project.BusinessLayer  // muss jedes mal aufgerufen werden wenn eine tour aufgerufen wird 
                                 // store data from API
{
    public class DirectionsService //use interface for the viewmodel
    {
        private readonly HttpClient _httpClient;
        private const string ApiKey = "5b3ce3597851110001cf6248e166c81392fb46989925fca7856168ed"; // Kommt dann in die config
        private const string BaseUrl = "https://api.openrouteservice.org/v2/directions/";         // Kommt dann in die config

        public DirectionsService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<DirectionsResponse?> GetDirectionsAsync(string transportType, double[] fromCoords, double[] toCoords)
        {
            var start = string.Format(CultureInfo.InvariantCulture, "{0},{1}", fromCoords[0], fromCoords[1]);
            var end = string.Format(CultureInfo.InvariantCulture, "{0},{1}", toCoords[0], toCoords[1]);
            var url = $"{BaseUrl}{transportType}?api_key={ApiKey}&start={start}&end={end}";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            var content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            return JsonSerializer.Deserialize<DirectionsResponse>(content, options); // geht nicht
        }
    }
}
