namespace Bourt.DTOs.Request.Place
{
    public class PlaceChangeStatusRequestModel
    {
        public Guid PlaceId { get; set; }
        public string StatusTo { get; set; } = string.Empty;
    }
}
