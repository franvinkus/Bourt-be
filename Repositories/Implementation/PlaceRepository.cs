using Bourt.Data;
using Bourt.DTOs.Response.Place;
using Bourt.Models;
using Bourt.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Bourt.Repositories.Implementation
{
    public class PlaceRepository : IPlaceRepository
    {
        public readonly AppDbContext _db;
        public PlaceRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<(List<PlaceGetResponseModel>, int totalData)> GetPlacePage(string input, string orderState, int pageSize, int pageNumber, CancellationToken cancellationToken)
        {
            var query = _db.Places.AsQueryable();

            query = query.Where(x => x.Status == Enums.PlaceStatus.Accepted);

            if (!string.IsNullOrWhiteSpace(input))
            {
                var searchKeyword = input.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(searchKeyword));
            }

            if (!string.IsNullOrEmpty(orderState))
            {
                if (orderState == "ASC")
                {
                    query = query.OrderBy(x => x.CreatedAt);
                }
                else if (orderState == "DESC")
                {
                    query = query.OrderByDescending(x => x.CreatedAt);
                }
            }

            var totalData = await query.CountAsync(cancellationToken);

            var places = await query
                .Include(x => x.OwnerName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new PlaceGetResponseModel
                {
                    PlaceId = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    City = x.City,
                    Address = x.Address,
                    OpenHour = x.OpenHour.ToString("HH:mm"),
                    CloseHour = x.CloseHour.ToString("HH:mm"),
                    OwnerName = x.OwnerName.Username
                })
                .ToListAsync(cancellationToken);

            return (places, totalData);
        }

        public async Task<(List<PlaceGetResponseModel>, int totalData)> GetAdminPlacePage(string input, string orderState, int pageSize, int pageNumber, CancellationToken cancellationToken)
        {
            var query = _db.Places.AsQueryable();

            //query = query.Where(x => x.Status == Enums.PlaceStatus.Requesting || x.Status == Enums.PlaceStatus.Accepted);

            if (!string.IsNullOrWhiteSpace(input))
            {
                var searchKeyword = input.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(searchKeyword));
            }

            if (!string.IsNullOrEmpty(orderState))
            {
                if (orderState == "ASC")
                {
                    query = query.OrderBy(x => x.CreatedAt);
                }
                else if (orderState == "DESC")
                {
                    query = query.OrderByDescending(x => x.CreatedAt);
                }
            }

            var totalData = await query.CountAsync(cancellationToken);

            var places = await query
                .Include(x => x.OwnerName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new PlaceGetResponseModel
                {
                    PlaceId = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    City = x.City,
                    Address = x.Address,
                    OpenHour = x.OpenHour.ToString("HH:mm"),
                    CloseHour = x.CloseHour.ToString("HH:mm"),
                    OwnerName = x.OwnerName.Username,
                    Status = x.Status.ToString(),
                })
                .ToListAsync(cancellationToken);

            return (places, totalData);
        }

        public async Task<Place?> GetPlaceDetailById(Guid placeId, CancellationToken cancellationToken)
        {
            return await _db.Places
                .Include(x => x.OwnerName)
                .FirstOrDefaultAsync(x => x.Id == placeId, cancellationToken);
        }

        public async Task<(List<Courts>, int totalData)> GetDetailsFilterPage(Guid placeId, string input, string orderState, int pageSize, int pageNumber, CancellationToken cancellationToken)
        {
            var query = _db.Courts.AsQueryable();

            query = query.Where(x => x.PlaceId == placeId);

            if (!string.IsNullOrWhiteSpace(input))
            {
                var searchKeyword = input.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(searchKeyword));
            }

            if (!string.IsNullOrEmpty(orderState))
            {
                if (orderState == "ASC")
                {
                    query = query.OrderBy(x => x.CreatedAt);
                }
                else if (orderState == "DESC")
                {
                    query = query.OrderByDescending(x => x.CreatedAt);
                }
            }
            else
            {
                query = query.OrderBy(x => x.Number);
            }

            var totalDatas = await query.CountAsync(cancellationToken);

            var courts = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new Courts
                {
                    CourtId = x.Id,
                    CourtName = x.Name,
                    CourtNumber = x.Number,
                    PricePerHour = x.PricePerHour,
                }).ToListAsync(cancellationToken);

            return (courts, totalDatas);
        }

        public async Task<bool> IsPlaceNameExist(string name, string city, CancellationToken cancellationToken, Guid? id = null)
        {
            var query = _db.Places
                .Where(x => 
                x.Name.ToLower() == name.ToLower() && 
                x.City.ToLower() == city.ToLower() && 
                x.Status !=  Enums.PlaceStatus.Rejected);

            if(id.HasValue)
            {
                query = query.Where(x => x.Id != id.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public Task<Place?> CheckPlaceById(Guid id, CancellationToken cancellationToken)
        {
            return _db.Places
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public Task<bool> IsCourtExist(Guid placeId)
        {
            return _db.Courts
                .AnyAsync(x => x.PlaceId == placeId);
        }

        public void AddPlace(Place place)
        {
            _db.Places.Add(place);
        }

        public async Task SavePlace(CancellationToken cancellationToken)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }

        public void DeletePlace(Place place)
        {
            _db.Places.Remove(place);
        }
    }
}
