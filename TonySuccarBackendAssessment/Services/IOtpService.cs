using TonySuccarBackendAssessment.Models;
using TonySuccarBackendAssessment.Enums;
using TonySuccarBackendAssessment.Dtos;

namespace TonySuccarBackendAssessment.Services
{
    public interface IOtpService
    {
        Task<OtpResponseDto> SendOtpAsync(SendOtpDto sendOtpDto, CancellationToken ct);
        Task<VerifyOtpResponseDto> VerifyOtpAsync(VerifyOtpDto verifyOtpDto, CancellationToken ct);
    }
}
