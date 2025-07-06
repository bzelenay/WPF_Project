using Project.Models.Directions;
using System.Threading.Tasks;

namespace Project.BusinessLayer
{
    public interface IDirectionsService
    {
        Task<DirectionsResponse?> GetDirectionsAsync(string transportType, double[] fromCoords, double[] toCoords);
    }
}
