using Bourt.DTOs.Request.Court;
using Bourt.DTOs.Response.Court;
using Bourt.Models;
using Bourt.Repositories.Interface;

namespace Bourt.Services.Implementation
{
    public class CourtService: ICourtService
    {
        private readonly ICourtRepository _cr;

        public CourtService(ICourtRepository cr)
        {
            _cr = cr;
        }

        public async Task<CourtGetDetailsResponseModel> GetDetails(CourtGetDetailsRequestModel request, CancellationToken cancellationToken)
        {
            var courts = await _cr.GetDetails(request.CourtId, cancellationToken);

            if(courts == null)
            {
                throw new Exception("Court not found");
            }

            return courts;
        }

        public async Task<CourtInsertResponseModel> Insert(CourtInsertRequestModel request, CancellationToken cancellationToken)
        {
            var checkCourt = await _cr.CheckCourtByPlaceId(request.PlaceId, request.Name, cancellationToken);

            if (checkCourt != null)
            {
                return new CourtInsertResponseModel
                {
                    Message = "There's a Court with the same name"
                };
            }

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return new CourtInsertResponseModel
                {
                    Message = "Name of the court must be filled"
                };
            }

            if (request.Number <= 0)
            {
                return new CourtInsertResponseModel
                {
                    Message = "Court's number must be filled"
                };
            }

            if (request.PricePerHour <= 0)
            {
                return new CourtInsertResponseModel
                {
                    Message = "Court's price must be filled"
                };
            }

            var checkNumbers = await _cr.IsCourtNumberTaken(request.PlaceId, request.Number, cancellationToken);

            if (checkNumbers)
            {
                return new CourtInsertResponseModel
                {
                    Message = "Court's number must be unique"
                };
            }



            var newCourt = new Court
            {
                PlaceId = request.PlaceId,
                Name = request.Name,
                Number = request.Number,
                PricePerHour = request.PricePerHour,
                CreatedAt = DateTime.UtcNow,
            };

            _cr.Insert(newCourt);
            await _cr.Save(cancellationToken);

            return new CourtInsertResponseModel
            {
                Message = "Success"
            };
        }

        public async Task<CourtUpdateResponseModel> Update(CourtUpdateRequestModel request, CancellationToken cancellationToken)
        {
            var checkCourtExist = await _cr.GetCourtById(request.CourtId, cancellationToken);

            if (checkCourtExist == null)
            {
                return new CourtUpdateResponseModel
                {
                    Message = "Court not found"
                };
            }

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return new CourtUpdateResponseModel
                {
                    Message = "Name of the court must be filled"
                };
            }

            if (request.Number <= 0)
            {
                return new CourtUpdateResponseModel
                {
                    Message = "Court's number must be filled"
                };
            }

            if (request.PricePerHour <= 0)
            {
                return new CourtUpdateResponseModel
                {
                    Message = "Court's price must be filled"
                };
            }

            var checkNumbers = await _cr.IsCourtNumberTaken(checkCourtExist.PlaceId, request.Number, cancellationToken, request.CourtId);

            if (checkNumbers)
            {
                return new CourtUpdateResponseModel
                {
                    Message = "Court's number must be unique"
                };
            }


            checkCourtExist.Name = request.Name;
            checkCourtExist.Number = request.Number;
            checkCourtExist.PricePerHour = request.PricePerHour;
            checkCourtExist.UpdatedAt = DateTime.UtcNow;

            await _cr.Save(cancellationToken);

            return new CourtUpdateResponseModel
            {
                Message = "Success"
            };
        }

        public async Task<CourtDeleteResponseModel> Delete(CourtDeleteRequestModel request,  CancellationToken cancellationToken)
        {
            var checkId = await _cr.GetCourtById(request.CourtId, cancellationToken);

            if (checkId == null)
            {
                return new CourtDeleteResponseModel
                {
                    Message = "Id not found"
                };
            }

            _cr.Remove(checkId);
            await _cr.Save(cancellationToken);

            return new CourtDeleteResponseModel
            {
                Message = "Success"
            };
        }
    }
}
