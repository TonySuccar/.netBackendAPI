using Microsoft.EntityFrameworkCore;
using TonySuccarBackendAssessment.Data;
using TonySuccarBackendAssessment.Models;
using TonySuccarBackendAssessment.Dtos;
using TonySuccarBackendAssessment.Exceptions;
using TonySuccarBackendAssessment.Utilities;

namespace TonySuccarBackendAssessment.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateUserAsync(CreateUserDto createUserDto, CancellationToken cancellationToken = default)
        {
            // Defensive normalization (DTO already normalizes but this is safe)
            var ic = createUserDto.ICNumber?.Trim().ToUpperInvariant() ?? throw new ArgumentException("ICNumber is required");
            var email = createUserDto.Email?.Trim().ToLowerInvariant() ?? throw new ArgumentException("Email is required");
            var mobile = createUserDto.MobileNumber?.Trim() ?? throw new ArgumentException("MobileNumber is required");

            // Use a transaction in case you later add related inserts
            await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                // Existence checks (use AsNoTracking for read-only)
                if (await _context.Users.AsNoTracking().AnyAsync(u => u.ICNumber == ic, cancellationToken))
                    throw new DuplicateUserException("IC number");

                if (await _context.Users.AsNoTracking().AnyAsync(u => u.Email.ToLower() == email, cancellationToken))
                    throw new DuplicateUserException("email");

                if (await _context.Users.AsNoTracking().AnyAsync(u => u.MobileNumber == mobile, cancellationToken))
                    throw new DuplicateUserException("mobile number");

                var user = new User
                {
                    FullName = createUserDto.FullName.Trim(),
                    Email = email,
                    ICNumber = ic,
                    MobileNumber = mobile,
                    PinHash = null,
                    IsMobileVerified = false,
                    IsEmailVerified = false,
                    BiometricsEnabled = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync(cancellationToken);

                await tx.CommitAsync(cancellationToken);
                return user;
            }
            catch (DbUpdateException)
            {
                // In rare race conditions the DB unique index may still fail us — translate to friendly message.
                await tx.RollbackAsync(cancellationToken);
                // You could inspect inner exception to map which field, but that's provider-specific.
                throw new DuplicateUserException("IC number / email / mobile"); // generic fallback
            }
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync(CancellationToken ct)
        {
            var users = await _context.Users.AsNoTracking().ToListAsync(ct);

            return users.Select(user => new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                ICNumber = user.ICNumber,
                MobileNumber = user.MobileNumber,
                IsMobileVerified = user.IsMobileVerified,
                IsEmailVerified = user.IsEmailVerified,
                PrivacyPolicyAccepted = user.PrivacyPolicyAccepted,
                BiometricsEnabled = user.BiometricsEnabled,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            }).ToList();
        }

        public async Task<UserResponseDto?> GetUserByIcNumberAsync(string icNumber, CancellationToken ct)
        {
            // Normalize the IC number for consistent lookup
            var normalizedIcNumber = icNumber?.Trim().ToUpperInvariant() ?? throw new ArgumentException("IC number is required.");

            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.ICNumber == normalizedIcNumber, ct);

            if (user == null)
            {
                return null;
            }

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                ICNumber = user.ICNumber,
                MobileNumber = user.MobileNumber,
                IsMobileVerified = user.IsMobileVerified,
                IsEmailVerified = user.IsEmailVerified,
                PrivacyPolicyAccepted = user.PrivacyPolicyAccepted,
                BiometricsEnabled = user.BiometricsEnabled,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        public async Task<UpdateSettingsResponseDto> UpdatePrivacyPolicyAsync(UpdatePrivacyPolicyDto updatePrivacyPolicyDto, CancellationToken ct)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == updatePrivacyPolicyDto.UserId, ct);
            if (user == null)
            {
                throw new InvalidOperationException($"User with ID {updatePrivacyPolicyDto.UserId} not found.");
            }

            user.PrivacyPolicyAccepted = updatePrivacyPolicyDto.PrivacyPolicyAccepted;
            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync(ct);

            return new UpdateSettingsResponseDto
            {
                UserId = user.Id,
                Message = updatePrivacyPolicyDto.PrivacyPolicyAccepted 
                    ? "Privacy policy accepted successfully." 
                    : "Privacy policy acceptance withdrawn.",
                PrivacyPolicyAccepted = user.PrivacyPolicyAccepted,
                BiometricsEnabled = user.BiometricsEnabled,
                UpdatedAt = user.UpdatedAt ?? DateTime.UtcNow
            };
        }

        public async Task<UpdateSettingsResponseDto> UpdateBiometricsAsync(UpdateBiometricsDto updateBiometricsDto, CancellationToken ct)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == updateBiometricsDto.UserId, ct);
            if (user == null)
            {
                throw new InvalidOperationException($"User with ID {updateBiometricsDto.UserId} not found.");
            }

            user.BiometricsEnabled = updateBiometricsDto.BiometricsEnabled;
            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync(ct);

            return new UpdateSettingsResponseDto
            {
                UserId = user.Id,
                Message = updateBiometricsDto.BiometricsEnabled 
                    ? "Biometrics enabled successfully." 
                    : "Biometrics disabled successfully.",
                PrivacyPolicyAccepted = user.PrivacyPolicyAccepted,
                BiometricsEnabled = user.BiometricsEnabled,
                UpdatedAt = user.UpdatedAt ?? DateTime.UtcNow
            };
        }

        public async Task<PinResponseDto> CreatePinAsync(CreatePinDto createPinDto, CancellationToken ct)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == createPinDto.UserId, ct);
            if (user == null)
            {
                throw new InvalidOperationException($"User with ID {createPinDto.UserId} not found.");
            }

            // Hash the PIN and store it
            user.PinHash = PinHashingUtility.HashPin(createPinDto.Pin);
            user.IsPinVerified = false;  // Reset verification status when creating new PIN
            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync(ct);

            return new PinResponseDto
            {
                UserId = user.Id,
                Message = "PIN created successfully. Please verify your PIN using the confirm endpoint.",
                Success = true,
                UpdatedAt = user.UpdatedAt ?? DateTime.UtcNow
            };
        }

        public async Task<PinResponseDto> ConfirmPinAsync(ConfirmPinDto confirmPinDto, CancellationToken ct)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == confirmPinDto.UserId, ct);
            if (user == null)
            {
                throw new InvalidOperationException($"User with ID {confirmPinDto.UserId} not found.");
            }

            if (string.IsNullOrEmpty(user.PinHash))
            {
                return new PinResponseDto
                {
                    UserId = user.Id,
                    Message = "User has not set a PIN yet.",
                    Success = false,
                    UpdatedAt = DateTime.UtcNow
                };
            }

            // Verify the provided PIN against the stored hash
            bool isValid = PinHashingUtility.VerifyPin(confirmPinDto.Pin, user.PinHash);

            if (!isValid)
            {
                return new PinResponseDto
                {
                    UserId = user.Id,
                    Message = "Invalid PIN.",
                    Success = false,
                    UpdatedAt = DateTime.UtcNow
                };
            }

            // PIN is valid - set verified flag
            user.IsPinVerified = true;
            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync(ct);

            return new PinResponseDto
            {
                UserId = user.Id,
                Message = "PIN verified successfully.",
                Success = true,
                UpdatedAt = user.UpdatedAt ?? DateTime.UtcNow
            };
        }
    }
}
