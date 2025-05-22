using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;

namespace Project.BusinessLayer
{
    public class DirectionsService
    {
        private readonly HttpClient _httpClient;
        private const string ApiKey = "5b3ce3597851110001cf6248e166c81392fb46989925fca7856168ed";
        private const string BaseUrl = "https://api.openrouteservice.org/v2/directions/";

        public DirectionsService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string?> GetDirectionsAsync(string transportType, double[] fromCoords, double[] toCoords)
        {
            var start = string.Format(CultureInfo.InvariantCulture, "{0},{1}", fromCoords[0], fromCoords[1]);
            var end = string.Format(CultureInfo.InvariantCulture, "{0},{1}", toCoords[0], toCoords[1]);
            var url = $"{BaseUrl}{transportType}?api_key={ApiKey}&start={start}&end={end}";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return await response.Content.ReadAsStringAsync();
        }
    }
}
