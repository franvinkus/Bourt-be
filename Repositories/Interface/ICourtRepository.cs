using Bourt.DTOs.Response.Court;
using Bourt.Models;

namespace Bourt.Repositories.Interface
{
    public interface ICourtRepository
    {
        public Task<CourtGetDetailsResponseModel?> GetDetails(Guid courtId, CancellationToken cancellationToken);
        public Task<Court?> CheckCourtByPlaceId(Guid placeId, string courtName, CancellationToken cancellationToken);
        public Task<bool> IsCourtNumberTaken(Guid placeId, int courtNumber, CancellationToken cancellationToken, Guid? excludeCourtId = null);
        public Task<Court?> GetCourtById(Guid courtId, CancellationToken cancellationToken);
        public void Insert(Court court);
        public void Remove(Court court);
        public Task Save(CancellationToken cancellationToken);
    }
}
