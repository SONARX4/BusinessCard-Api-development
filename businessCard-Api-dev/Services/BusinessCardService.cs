using BusinessCardAPI.Dto;
using BusinessCardAPI.Services.IServices;
using BusinessCardAPI.Services.Repositories;
using AutoMapper;
using BusinessCardAPI.Models;
using Microsoft.AspNetCore.Identity;
using BusinessCardAPI.Services.UnitOfWorks;
using QRCoder;

namespace BusinessCardAPI.Services
{
    public class BusinessCardService : IBusinessCardService
    {
        private readonly IRepository _repository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public BusinessCardService(IRepository repository, IMapper mapper, UserManager<AppUser> userManager, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        public async Task<GenericResponse<CreateCardResponseDto>> CreateBusinessCardAsync(BusinessCardDto businessCardDto, string userId)
        {
            try
            {
                // Find the user by the provided userId
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return new GenericResponse<CreateCardResponseDto>
                    {
                        Message = "User not found",
                        Success = false,
                    };
                }

                // Create a new BusinessCard entity and populate it with the provided data
                var businessCard = new BusinessCard
                {
                    FullName = businessCardDto.FullName,
                    PersonalEmail = businessCardDto.PersonalEmail,
                    PhoneNumber = businessCardDto.PhoneNumber,
                    WorkEmail = businessCardDto.WorkEmail,
                    CompanyName = businessCardDto.CompanyName,
                    Position = businessCardDto.Position,
                    Address = businessCardDto.Address,
                    CompanyWebsite = businessCardDto.CompanyWebsite,
                    CardUniqueName = $"{businessCardDto.FullName}-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true,
                    AppUser = user,
                    AppUserId = user.Id,
                };

                var qrCode = GenerateQRCodeData(businessCard);
                businessCard.QrCode = qrCode;

                await _repository.AddAsync(businessCard);
                await _unitOfWork.SaveChangesAsync();

                var createdCardId = businessCard.Id;

                var createdBusinessCardDto = new CreateCardResponseDto
                {
                    UserId = userId,
                    FullName = businessCard.FullName,
                    PersonalEmail = businessCard.PersonalEmail,
                    PhoneNumber = businessCard.PhoneNumber,
                    WorkEmail = businessCard.WorkEmail,
                    CompanyName = businessCard.CompanyName,
                    Position = businessCard.Position,
                    Address = businessCard.Address,
                    CompanyWebsite = businessCard.CompanyWebsite,
                    CardUniqueName = businessCard.CardUniqueName,
                };

                return new GenericResponse<CreateCardResponseDto>
                {
                    Message = "Success",
                    Success = true,
                    Data = createdBusinessCardDto
                };
            }
            catch (Exception ex)
            {
                return new GenericResponse<CreateCardResponseDto>
                {
                    Message = ex.Message,
                    Success = false,
                };
            }
        }




        public async Task<Result<BusinessCardDto>> GetBusinessCardByIdAsync(string id)
        {
            var businessCard = await _repository.GetAsync<BusinessCard>(id);
            if (businessCard == null)
                return Result.Failure<BusinessCardDto>(new[] { new Error("NotFound", "Business card not found") });

            var businessCardDto = new BusinessCardDto()
            {
                FullName = businessCard.FullName,
                PersonalEmail = businessCard.PersonalEmail,
                PhoneNumber = businessCard.PhoneNumber,
                WorkEmail = businessCard.WorkEmail,
                CompanyName = businessCard.CompanyName,
                Position = businessCard.Position,
                Address = businessCard.Address,
                CompanyWebsite = businessCard.CompanyWebsite,
                CardUniqueName = businessCard.CardUniqueName,
            };

            return Result.Success(businessCardDto);
        }
        private string GenerateQRCodeData(BusinessCard businessCardDto)
        {
            var qrGenerator = new QRCodeGenerator();

            var qrCodeData = qrGenerator.CreateQrCode(
                 $"https://business-card-client-f5jn3pujf-devwaliyullahis-projects.vercel.app/dashboard/view-details;{businessCardDto.Id};" +
                $"{businessCardDto.PersonalEmail};{businessCardDto.CompanyName};" +
                $"{businessCardDto.Position}; {businessCardDto.CardUniqueName}; {businessCardDto.CreatedAt} ",
                QRCodeGenerator.ECCLevel.Q);

            var qrCode = new Base64QRCode(qrCodeData);

            var qrCodeImageAsBase64 = qrCode.GetGraphic(8); 

            return qrCodeImageAsBase64;
        }

        public async Task<Result<IEnumerable<BusinessCardResponseDto>>> GetAllBusinessCardsForUserAsync(string userId)
        {
            var businessCards = await _repository.GetAsync<BusinessCard>();
            var userBusinessCards = businessCards
                .Where(bc => bc.AppUserId == userId)
                .OrderByDescending(bc => bc.CreatedAt)
                .ToList();

            if (!userBusinessCards.Any())
            {
                return Result.Failure<IEnumerable<BusinessCardResponseDto>>(new[] { new Error("NotFound", "No business cards found for this user.") });
            }

            // Map the business cards to DTOs
            var businessCardDtos = userBusinessCards.Select(businessCard => new BusinessCardResponseDto
            {
                businessCardId = businessCard.Id,
                FullName = businessCard.FullName,
                PersonalEmail = businessCard.PersonalEmail,
                PhoneNumber = businessCard.PhoneNumber,
                WorkEmail = businessCard.WorkEmail,
                CompanyName = businessCard.CompanyName,
                Position = businessCard.Position,
                Address = businessCard.Address,
                CompanyWebsite = businessCard.CompanyWebsite,
                CardUniqueName = businessCard.CardUniqueName
            }).AsEnumerable();

            return Result.Success(businessCardDtos);
        }

        public async Task<Result<BusinessCardDto>> UpdateBusinessCardAsync(string id, BusinessCardDto businessCardDto)
        {
            var existingBusinessCard = await _repository.GetAsync<BusinessCard>(id);
            if (existingBusinessCard == null)
                return Result.Failure<BusinessCardDto>(new[] { new Error("NotFound", "Business card not found") });

            existingBusinessCard.FullName = businessCardDto.FullName ?? existingBusinessCard.FullName;
            existingBusinessCard.PersonalEmail = businessCardDto.PersonalEmail ?? existingBusinessCard.PersonalEmail;
            existingBusinessCard.PhoneNumber = businessCardDto.PhoneNumber ?? existingBusinessCard.PhoneNumber;
            existingBusinessCard.WorkEmail = businessCardDto.WorkEmail ?? existingBusinessCard.WorkEmail;
            existingBusinessCard.CompanyName = businessCardDto.CompanyName ?? existingBusinessCard.CompanyName;
            existingBusinessCard.Position = businessCardDto.Position ?? existingBusinessCard.Position;
            existingBusinessCard.Address = businessCardDto.Address ?? existingBusinessCard.Address;
            existingBusinessCard.CompanyWebsite = businessCardDto.CompanyWebsite ?? existingBusinessCard.CompanyWebsite;
            existingBusinessCard.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(existingBusinessCard);
            var resultDto = new BusinessCardDto()
            {
                FullName = existingBusinessCard.FullName,
                PersonalEmail = existingBusinessCard.PersonalEmail,
                PhoneNumber = existingBusinessCard.PhoneNumber,
                WorkEmail = existingBusinessCard.WorkEmail,
                CompanyName = existingBusinessCard.CompanyName,
                Position = existingBusinessCard.Position,
                Address = existingBusinessCard.Address,
                CompanyWebsite = existingBusinessCard.CompanyWebsite,
                CardUniqueName = existingBusinessCard.CardUniqueName,
            };
            return Result.Success(resultDto);
        }

        public async Task<Result> DeleteBusinessCardAsync(string id)
        {
            var businessCard = await _repository.GetAsync<BusinessCard>(id);
            if (businessCard == null)
                return Result.Failure(new[] { new Error("NotFound", "Business card not found") });

            await _repository.DeleteAsync(businessCard);
            return Result.Success();
        }

        public async Task<Result<QRCoodeCountDto>> GetUserTotalQRCodeCreatedAsync(string id)
        {
            {
                var businessCards = await _repository.GetAsync<BusinessCard>();
                var UserBusinessCard = businessCards.Where(x => x.AppUserId == id);
                var totalQRCodeCreated = UserBusinessCard.Where(x => x.QrCode != null).Count();
                var qrCodeCountDto = new QRCoodeCountDto()
                {
                    UserQRCodeCount = totalQRCodeCreated,
                };
                return Result.Success(qrCodeCountDto);
            }
        }

       public async Task<Result> TrackQRCodeScanAsync(string id)
{
    var businessCards = await _repository.GetAsync<BusinessCard>();
    var userBusinessCard = businessCards.FirstOrDefault(x => x.AppUserId == id);
    if (userBusinessCard == null)
        return Result.Failure(new[] { new Error("NotFound", "Business card not found") });
    userBusinessCard.ScanCount += 1;
    await _repository.UpdateAsync(userBusinessCard);
    await _unitOfWork.SaveChangesAsync();
    return Result.Success();
}

        public async Task<Result<BusinessCardDto>> GetBusinessCardResponseByIdAsync(string id)
        {
            var businessCard = await _repository.GetAsync<BusinessCard>(id);
            if (businessCard == null)
                return Result.Failure<BusinessCardDto>(new[] { new Error("NotFound", "Business card not found") });

            var businessCardDto = new BusinessCardDto()
            {
                FullName = businessCard.FullName,
                PersonalEmail = businessCard.PersonalEmail,
                PhoneNumber = businessCard.PhoneNumber,
                WorkEmail = businessCard.WorkEmail,
                CompanyName = businessCard.CompanyName,
                Position = businessCard.Position,
                Address = businessCard.Address,
                CompanyWebsite = businessCard.CompanyWebsite,
                CardUniqueName = businessCard.CardUniqueName,
            };

            return Result.Success(businessCardDto);
        }
    } 
}
