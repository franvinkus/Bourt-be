using Bourt.DTOs.Response.Place;
using Bourt.Models;

namespace Bourt.Repositories.Interface
{
    public interface IPlaceRepository
    {
        public Task<(List<PlaceGetResponseModel>, int totalData)> GetPlacePage(string input, string orderState, int pageSize, int pageNumber, CancellationToken cancellationToken);
        public Task<(List<PlaceGetResponseModel>, int totalData)> GetAdminPlacePage(string input, string orderState, int pageSize, int pageNumber, CancellationToken cancellationToken);
        public Task<Place?> GetPlaceDetailById(Guid placeId, CancellationToken cancellationToken);
        public Task<(List<Courts>, int totalData)> GetDetailsFilterPage(Guid placeId, string input, string orderState, int pageSize, int pageNumber, CancellationToken cancellationToken);
        public Task<bool> IsPlaceNameExist(string name, string city, CancellationToken cancellationToken, Guid? id = null);
        public Task<Place?> CheckPlaceById(Guid id, CancellationToken cancellationToken);
        public Task<bool> IsCourtExist(Guid placeId);
        public void AddPlace(Place place);
        public Task SavePlace(CancellationToken cancellationToken);
        public void DeletePlace(Place place);
    }
}
