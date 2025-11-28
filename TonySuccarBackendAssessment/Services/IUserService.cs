using TonySuccarBackendAssessment.Models;
using TonySuccarBackendAssessment.Dtos;

public interface IUserService
{
    Task<User> CreateUserAsync(CreateUserDto createUserDto, CancellationToken ct);
    Task<UpdateSettingsResponseDto> UpdatePrivacyPolicyAsync(UpdatePrivacyPolicyDto updatePrivacyPolicyDto, CancellationToken ct);
    Task<UpdateSettingsResponseDto> UpdateBiometricsAsync(UpdateBiometricsDto updateBiometricsDto, CancellationToken ct);
    Task<PinResponseDto> CreatePinAsync(CreatePinDto createPinDto, CancellationToken ct);
    Task<PinResponseDto> ConfirmPinAsync(ConfirmPinDto confirmPinDto, CancellationToken ct);
    Task<IEnumerable<UserResponseDto>> GetAllUsersAsync(CancellationToken ct);
    Task<UserResponseDto?> GetUserByIcNumberAsync(string icNumber, CancellationToken ct);
}
