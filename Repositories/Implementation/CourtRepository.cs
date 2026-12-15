using Bourt.Data;
using Bourt.DTOs.Response.Court;
using Bourt.Models;
using Bourt.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Bourt.Repositories.Implementation
{
    public class CourtRepository: ICourtRepository
    {
        private readonly AppDbContext _db;
        public CourtRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<CourtGetDetailsResponseModel?> GetDetails(Guid courtId, CancellationToken cancellationToken)
        {
            return await _db.Courts
                 .Where(p => p.Id == courtId)
                .Select(x => new CourtGetDetailsResponseModel
                {
                    PlaceId = x.PlaceId,
                    CourtName = x.Name,
                    CourtNumber = x.Number,
                    CourtPricePerHour = x.PricePerHour,
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Court?> CheckCourtByPlaceId(Guid placeId, string courtName, CancellationToken cancellationToken)
        {
            var name = courtName.Trim().ToLower();

            return await _db.Courts
                .FirstOrDefaultAsync(x => x.PlaceId == placeId && x.Name == name, cancellationToken);
        }

        public async Task<bool> IsCourtNumberTaken(Guid placeId, int courtNumber, CancellationToken cancellationToken, Guid? excludeCourtId = null)
        {
            var query = _db.Courts
                .Where(x => x.PlaceId == placeId && x.Number == courtNumber);

            if (excludeCourtId.HasValue)
            {
                query = query.Where(x => x.Id != excludeCourtId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public Task<Court?> GetCourtById(Guid courtId, CancellationToken cancellationToken)
        {
            return _db.Courts.FirstOrDefaultAsync(x => x.Id == courtId, cancellationToken);
        }

        public void Insert(Court court)
        {
            _db.Courts.Add(court);
        }

        public void Remove(Court court)
        {
            _db.Courts.Remove(court);
        }

        public async Task Save(CancellationToken cancellationToken)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
