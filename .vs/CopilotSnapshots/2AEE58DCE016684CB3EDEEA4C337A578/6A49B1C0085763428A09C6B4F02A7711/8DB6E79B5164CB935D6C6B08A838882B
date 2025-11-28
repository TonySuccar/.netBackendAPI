using Microsoft.AspNetCore.Mvc;
using TonySuccarBackendAssessment.Dtos;
using TonySuccarBackendAssessment.Enums;
using TonySuccarBackendAssessment.Exceptions;
using TonySuccarBackendAssessment.Models;
using TonySuccarBackendAssessment.Services;

namespace TonySuccarBackendAssessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IOtpService _otpService;

        public UsersController(IUserService userService, IOtpService otpService)
        {
            _userService = userService;
            _otpService = otpService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto, CancellationToken ct)
        {
            try
            {
                var created = await _userService.CreateUserAsync(dto, ct);
                var result = new UserResponseDto
                {
                    Id = created.Id,
                    FullName = created.FullName,
                    Email = created.Email,
                    ICNumber = created.ICNumber,
                    MobileNumber = created.MobileNumber,
                    IsMobileVerified = created.IsMobileVerified,
                    IsEmailVerified = created.IsEmailVerified,
                    PrivacyPolicyAccepted = created.PrivacyPolicyAccepted,
                    BiometricsEnabled = created.BiometricsEnabled,
                    CreatedAt = created.CreatedAt,
                    UpdatedAt = created.UpdatedAt
                };
                return CreatedAtAction(nameof(Create), new { id = created.Id }, result);
            }
            catch (DuplicateUserException dex)
            {
                // return 409 Conflict or 400 BadRequest — 409 is appropriate for duplicates
                return Conflict(new { message = "Account already exists", detail = dex.Message, field = dex.Field });
            }
        }

        [HttpPut("update-privacy-policy")]
        public async Task<IActionResult> UpdatePrivacyPolicy([FromBody] UpdatePrivacyPolicyDto dto, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _userService.UpdatePrivacyPolicyAsync(dto, ct);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while updating privacy policy", detail = ex.Message });
            }
        }

        [HttpPut("update-biometrics")]
        public async Task<IActionResult> UpdateBiometrics([FromBody] UpdateBiometricsDto dto, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _userService.UpdateBiometricsAsync(dto, ct);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while updating biometrics", detail = ex.Message });
            }
        }

        [HttpPost("create-pin")]
        public async Task<IActionResult> CreatePin([FromBody] CreatePinDto dto, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _userService.CreatePinAsync(dto, ct);
                
                if (!result.Success)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while creating PIN", detail = ex.Message });
            }
        }

        [HttpPost("confirm-pin")]
        public async Task<IActionResult> ConfirmPin([FromBody] ConfirmPinDto dto, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _userService.ConfirmPinAsync(dto, ct);
                
                if (!result.Success)
                {
                    return Unauthorized(result);
                }

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while confirming PIN", detail = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers(CancellationToken ct)
        {
            try
            {
                var users = await _userService.GetAllUsersAsync(ct);
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while retrieving users", detail = ex.Message });
            }
        }

        [HttpGet("by-ic/{icNumber}")]
        public async Task<IActionResult> GetUserByIcNumber(string icNumber, CancellationToken ct)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(icNumber))
                {
                    return BadRequest(new { message = "IC number is required." });
                }

                var user = await _userService.GetUserByIcNumberAsync(icNumber, ct);
                
                if (user == null)
                {
                    return NotFound(new { message = $"User with IC number '{icNumber}' not found." });
                }

                return Ok(user);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while retrieving the user", detail = ex.Message });
            }
        }

    }
}
