using BusinessCardAPI.Dto;

namespace BusinessCardAPI.Services.IServices
{
    public interface IBusinessCardService
    {
        Task<GenericResponse<CreateCardResponseDto>> CreateBusinessCardAsync(BusinessCardDto businessCardDto, string userId);
        Task<Result<BusinessCardDto>> GetBusinessCardByIdAsync(string id);
        Task<Result<IEnumerable<BusinessCardResponseDto>>> GetAllBusinessCardsForUserAsync(string userId);
        Task<Result<BusinessCardDto>> UpdateBusinessCardAsync(string id, BusinessCardDto businessCardDto);
        Task<Result> DeleteBusinessCardAsync(string id);
        Task<Result<QRCoodeCountDto>> GetUserTotalQRCodeCreatedAsync(string id);
        Task<Result> TrackQRCodeScanAsync(string id);
        Task<Result<BusinessCardDto>> GetBusinessCardResponseByIdAsync(string id);
    }
}
