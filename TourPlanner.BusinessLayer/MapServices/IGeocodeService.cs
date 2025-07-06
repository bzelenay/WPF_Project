using Project.Models.Geocoding;
using System.Threading.Tasks;

namespace Project.BusinessLayer
{
    public interface IGeocodeService
    {
        Task<GeocodeResponse?> GeocodeAddressAsync(string address);
    }
}
