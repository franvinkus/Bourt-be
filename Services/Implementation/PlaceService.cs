using Bourt.Data;
using Bourt.DTOs.Request.Place;
using Bourt.DTOs.Response.Place;
using Bourt.Models;
using Bourt.Repositories.Interface;
using Bourt.Services.Implementation;
using Microsoft.EntityFrameworkCore;

namespace Bourt.Services.Interface
{
    public class PlaceService: IPlaceService
    {
        private readonly IPlaceRepository _pr;

        public PlaceService(IPlaceRepository pr)
        {
            _pr = pr;
        }

        public async Task<PlaceGetPageModel> Get(PlaceGetRequestModel request, CancellationToken cancellationToken)
        {
            List<PlaceGetResponseModel> place = new List<PlaceGetResponseModel>();
            var totalData = 0;

            var (stringInput, orderState, pageSize, pageNumber) = NormalizePagination(
                request.StringInput, 
                request.OrderState, 
                request.PageSize, 
                request.PageNumber
             );

            (place, totalData) = await _pr.GetPlacePage(stringInput, orderState, pageSize, pageNumber, cancellationToken);

            return new PlaceGetPageModel
            {
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                CurrentPage = pageNumber,
                Datas = place
            };
        }

        public async Task<PlaceGetPageModel> GetAdminPlace(PlaceGetRequestModel request, CancellationToken cancellationToken)
        {
            List<PlaceGetResponseModel> place = new List<PlaceGetResponseModel>();
            var totalData = 0;

            var (stringInput, orderState, pageSize, pageNumber) = NormalizePagination(
                request.StringInput,
                request.OrderState,
                request.PageSize,
                request.PageNumber
                );

            (place, totalData) = await _pr.GetAdminPlacePage(stringInput, orderState, pageSize, pageNumber, cancellationToken);

            return new PlaceGetPageModel
            {
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                CurrentPage = pageNumber,
                Datas = place
            };
        }

        public async Task<PlaceGetDetailsResponseModel> GetDetails(PlaceGetDetailsRequestModel request, CancellationToken cancellationToken)
        {
            var placeDetails = await _pr.GetPlaceDetailById(request.PlaceId, cancellationToken);

            if (placeDetails == null) throw new Exception("Place not found");

            List<Courts> courts = new List<Courts>();
            var totalData = 0;

            var (stringInput, orderState, pageSize, pageNumber) = NormalizePagination(
                request.StringInput,
                request.OrderState,
                request.PageSize,
                request.PageNumber
                );

            (courts, totalData) = await _pr.GetDetailsFilterPage(request.PlaceId, stringInput, orderState, pageSize, pageNumber, cancellationToken);


            return new PlaceGetDetailsResponseModel
            {
                Name = placeDetails.Name,
                Description = placeDetails.Description,
                City = placeDetails.City,
                Address = placeDetails.Address,
                OpenHour = placeDetails.OpenHour.ToString("HH:mm"),
                CloseHour = placeDetails.CloseHour.ToString("HH:mm"),
                OwnerName = placeDetails.OwnerName.Username,
                PagedCourts = new PagedCourts
                {
                    TotalData = totalData,
                    TotalPages = (int)Math.Ceiling(totalData / (double)pageSize),
                    CurrentPage = pageNumber,
                    Datas = courts
                }
            };
        }

        public async Task<PlaceInsertResponseModel> Insert(Guid ownerId, PlaceInsertRequestModel request, CancellationToken cancellationToken)
        {
            var (cleanNameInput, cleanCityInput, cleanAddressInput) = NormalizePlaceInputs(request.Name, request.City, request.Address);

            if (string.IsNullOrEmpty(cleanNameInput) || string.IsNullOrEmpty(cleanCityInput) || string.IsNullOrEmpty(cleanAddressInput))
            {
                return new PlaceInsertResponseModel
                {
                    Message = "Name, City, and Address must be filled"
                };
            }

            if (!TimeOnly.TryParse(request.OpenHour, out var openHour))
            {
                return new PlaceInsertResponseModel
                {
                    Message = "Invalid open hour format (use HH:mm)"
                };
            }

            if (!TimeOnly.TryParse(request.CloseHour, out var closeHour))
            {
                return new PlaceInsertResponseModel
                {
                    Message = "Invalid close hour format (use HH:mm)"
                };
            }

            if (closeHour <= openHour)
            {
                return new PlaceInsertResponseModel
                {
                    Message = "Close hour must be later than open hour"
                };
            }

            var checkDuplicate = await _pr.IsPlaceNameExist(cleanNameInput, cleanCityInput, cancellationToken);

            if (checkDuplicate)
            {
                return new PlaceInsertResponseModel
                {
                    Message = $"There's a place named {request.Name} in {request.City}"
                };
            }

            var places = new Place
            {
                Id = Guid.NewGuid(),
                OwnerId = ownerId,
                Name = request.Name,
                Description = request.Description,
                City = request.City,
                Address = request.Address,
                OpenHour = openHour,
                CloseHour = closeHour,
                CreatedAt = DateTime.UtcNow,
                Status = Enums.PlaceStatus.Requesting,
            };

            _pr.AddPlace(places);
            await _pr.SavePlace(cancellationToken);

            return new PlaceInsertResponseModel
            {
                Message = "Success"
            };
        }

        public async Task<PlaceUpdateResponseModel> Update(PlaceUpdateRequestModel request,  CancellationToken cancellationToken)
        {
            var (cleanNameInput, cleanCityInput, cleanAddressInput) = NormalizePlaceInputs(request.Name, request.City, request.Address);

            if (string.IsNullOrEmpty(cleanNameInput) || string.IsNullOrEmpty(cleanCityInput) || string.IsNullOrEmpty(cleanAddressInput))
            {
                return new PlaceUpdateResponseModel
                {
                    Message = "Name, City, and Address must be filled"
                };
            }

            if (!TimeOnly.TryParse(request.OpenHour, out var openHour))
            {
                return new PlaceUpdateResponseModel
                {
                    Message = "Invalid open hour format (use HH:mm)"
                };
            }

            if (!TimeOnly.TryParse(request.CloseHour, out var closeHour))
            {
                return new PlaceUpdateResponseModel
                {
                    Message = "Invalid close hour format (use HH:mm)"
                };
            }
            var check = await _pr.CheckPlaceById(request.Id, cancellationToken);

            if (check == null)
            {
                return new PlaceUpdateResponseModel
                {
                    Message = "Place not found"
                };
            }

            if (closeHour <= openHour)
            {
                return new PlaceUpdateResponseModel
                {
                    Message = "Close hour must be later than open hour"
                };
            }

            var checkDuplicate = await _pr.IsPlaceNameExist(cleanNameInput, cleanCityInput, cancellationToken, request.Id);

            if (checkDuplicate)
            {
                return new PlaceUpdateResponseModel
                {
                    Message = "Name already taken by another place"
                };
            }

            check.Name = request.Name;
            check.Description = request.Description;
            check.City = request.City;
            check.Address = request.Address;
            check.OpenHour = openHour;
            check.CloseHour = closeHour;
            check.UpdateAt = DateTime.UtcNow;

            await _pr.SavePlace(cancellationToken);

            return new PlaceUpdateResponseModel
            {
                Message = "Success"
            };
        }

        public async Task<PlaceDeleteResponseModel> Delete(PlaceDeleteRequestModel request, CancellationToken cancellationToken)
        {
            var place = await _pr.CheckPlaceById(request.PlaceId, cancellationToken);

            if (place == null)
            {
                return new PlaceDeleteResponseModel
                {
                    Message = "Id not found"
                };
            }

            var isCourtsExist = await _pr.IsCourtExist(request.PlaceId);

            if (isCourtsExist)
            {
                return new PlaceDeleteResponseModel
                {
                    Message = "Can't delete place when there are still active courts (delete Courts First)"
                };
            }

            _pr.DeletePlace(place);

            await _pr.SavePlace(cancellationToken);

            return new PlaceDeleteResponseModel
            {
                Message = "Success"
            };
        }

        public async Task<PlaceChangeStatusResponseModel> ChangeStatus(PlaceChangeStatusRequestModel request, CancellationToken cancellationToken)
        {
            var placeToChangeStatus = await _pr.CheckPlaceById(request.PlaceId, cancellationToken);

            if(placeToChangeStatus == null)
            {
                return new PlaceChangeStatusResponseModel
                {
                    Message = "Place not found"
                };
            }

            if (request.StatusTo == Enums.PlaceStatus.Accepted.ToString())
            {
                placeToChangeStatus.Status = Enums.PlaceStatus.Accepted;
            }
            else if (request.StatusTo == Enums.PlaceStatus.Rejected.ToString())
            {
                placeToChangeStatus.Status = Enums.PlaceStatus.Rejected;
            }

            await _pr.SavePlace(cancellationToken);
            
            return new PlaceChangeStatusResponseModel
            {
                Message = "Change status Successfully"
            };
        }

        private static (string SearchInput, string OrderState, int PageSize, int PageNumber) NormalizePagination(
        string? stringInput,
        string? orderState,
        int pageSize,
        int pageNumber)
            {
                var cleanInput = string.IsNullOrWhiteSpace(stringInput) ? "" : stringInput.Trim();
                var cleanOrder = orderState?.Trim().ToUpper() == "DESC" ? "DESC" : "ASC";
                var cleanPageSize = pageSize < 1 ? 10 : pageSize;
                var cleanPageNumber = pageNumber < 1 ? 1 : pageNumber;

                return (cleanInput, cleanOrder, cleanPageSize, cleanPageNumber);
            }

        private static (string nameInput, string cityInput, string addressInput) NormalizePlaceInputs(
            string? nameInput,
            string? cityInput,
            string? addressInput)
        {
            var cleanNameInput = string.IsNullOrWhiteSpace(nameInput) ? "" : nameInput.Trim();
            var cleanCityInput = string.IsNullOrWhiteSpace(cityInput) ? "" : cityInput.Trim();
            var cleanAddressInput = string.IsNullOrWhiteSpace(addressInput) ? "" : addressInput.Trim();

            return (cleanNameInput, cleanCityInput, cleanAddressInput);
        }
    }
}
