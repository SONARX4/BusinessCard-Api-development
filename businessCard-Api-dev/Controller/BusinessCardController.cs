using BusinessCardAPI.Dto;
using BusinessCardAPI.Models;
using BusinessCardAPI.Services;
using BusinessCardAPI.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BusinessCardAPI.Controllers
{

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BusinessCardController : ControllerBase
    {
        private readonly IBusinessCardService _businessCardService;
        private readonly UserManager<AppUser> _userManager;

        public BusinessCardController(IBusinessCardService businessCardService, UserManager<AppUser> userManager)
        {
            _businessCardService = businessCardService;
            _userManager = userManager;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateBusinessCard([FromBody] BusinessCardDto businessCardDto)
        {
            
            var user = await _userManager.GetUserAsync(User);
            var userId = user.Id;
            // Validate the userId from the query string
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest(new GenericResponse<BusinessCardDto>
                {
                    Message = "User ID is required.",
                    Success = false
                });
            }

            // Call the service method to create the business card
            var result = await _businessCardService.CreateBusinessCardAsync(businessCardDto, userId);

            // Check the result and return the appropriate response
            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBusinessCardById(string id)
        {
            var result = await _businessCardService.GetBusinessCardByIdAsync(id);
            if (result.IsSuccess)
                return Ok(ResponseDto<BusinessCardDto>.Success(result.Data, "Business card retrieved successfully"));

            return NotFound(ResponseDto<BusinessCardDto>.Failure(result.Errors));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllBusinessCardsForUser()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(ResponseDto<IEnumerable<BusinessCardResponseDto>>.Failure(new[] { new Error("Unauthorized", "User is not authenticated.") }));
            }

            var result = await _businessCardService.GetAllBusinessCardsForUserAsync(user.Id);

            if (result.IsSuccess)
            {
                return Ok(ResponseDto<IEnumerable<BusinessCardResponseDto>>.Success(result.Data, "Business cards retrieved successfully."));
            }

            return BadRequest(ResponseDto<IEnumerable<BusinessCardResponseDto>>.Failure(result.Errors));
        }


        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBusinessCard(string id, [FromBody] BusinessCardDto businessCardDto)
        {
            var result = await _businessCardService.UpdateBusinessCardAsync(id, businessCardDto);
            if (result.IsSuccess)
                return Ok(ResponseDto<BusinessCardDto>.Success(result.Data, "Business card updated successfully"));

            return BadRequest(ResponseDto<BusinessCardDto>.Failure(result.Errors));
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBusinessCard(string id)
        {
            var result = await _businessCardService.DeleteBusinessCardAsync(id);
            if (result.IsSuccess)
                return Ok(ResponseDto<object>.Success("Business card deleted successfully"));

            return NotFound(ResponseDto<object>.Failure(result.Errors));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetUserTotalQRCodeCreatedAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _businessCardService.GetUserTotalQRCodeCreatedAsync(user.Id);
            if (result.IsSuccess)
                return Ok(ResponseDto<QRCoodeCountDto>.Success(result.Data));

            return NotFound(ResponseDto<QRCoodeCountDto>.Failure(result.Errors));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> TrackQRCodeScan()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(ResponseDto<object>.Failure(new[] { new Error("Unauthorized", "User is not authenticated.") }));
            }

            var result = await _businessCardService.TrackQRCodeScanAsync(user.Id);

            if (result.IsSuccess)
            {
                return Ok(ResponseDto<object>.Success("QR code scan successfully recorded."));
            }

            return NotFound(ResponseDto<object>.Failure(result.Errors));
        }


    }
}
