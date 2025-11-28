using Microsoft.EntityFrameworkCore;
using TonySuccarBackendAssessment.Data;
using TonySuccarBackendAssessment.Models;
using TonySuccarBackendAssessment.Enums;
using TonySuccarBackendAssessment.Dtos;
using TonySuccarBackendAssessment.Utilities.OtpUtility;

namespace TonySuccarBackendAssessment.Services
{
    public class OtpService : IOtpService
    {
        private readonly AppDbContext _context;

        public OtpService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OtpResponseDto> SendOtpAsync(SendOtpDto sendOtpDto, CancellationToken ct)
        {
            // Verify user exists
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == sendOtpDto.UserId, ct);
            if (user == null)
            {
                throw new InvalidOperationException($"User with ID {sendOtpDto.UserId} not found.");
            }

            // Invalidate all previous OTPs of the same type for this user
            var previousOtps = await _context.Otps
                .Where(o => o.UserId == sendOtpDto.UserId && o.Type == sendOtpDto.OtpType && !o.IsUsed)
                .ToListAsync(ct);

            foreach (var previousOtp in previousOtps)
            {
                previousOtp.IsUsed = true;
                previousOtp.UpdatedAt = DateTime.UtcNow;
            }

            if (previousOtps.Count > 0)
            {
                _context.Otps.UpdateRange(previousOtps);
            }

            // Generate a 6-digit OTP code using utility
            var otpCode = OtpUtility.GenerateOtpCode();

            // Set expiration time (10 minutes from now)
            var expiresAt = DateTime.UtcNow.AddMinutes(10);

            // Create OTP record
            var otp = new Otp
            {
                UserId = sendOtpDto.UserId,
                Code = otpCode,
                Type = sendOtpDto.OtpType,
                ExpiresAt = expiresAt,
                IsUsed = false,
                Attempts = 0,
                CreatedAt = DateTime.UtcNow
            };

            // Simulate sending OTP using utility
            OtpUtility.SimulateSendOtp(user, sendOtpDto.OtpType, otpCode);

            // Save OTP to database
            _context.Otps.Add(otp);
            await _context.SaveChangesAsync(ct);

            var response = new OtpResponseDto
            {
                Id = otp.Id,
                UserId = otp.UserId,
                Type = otp.Type,
                ExpiresAt = otp.ExpiresAt,
                Message = $"OTP has been sent to {(sendOtpDto.OtpType == OtpType.Email ? user.Email : user.MobileNumber)}. Valid for 10 minutes."
            };

            return response;
        }

        public async Task<VerifyOtpResponseDto> VerifyOtpAsync(VerifyOtpDto verifyOtpDto, CancellationToken ct)
        {
            // Verify user exists
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == verifyOtpDto.UserId, ct);
            if (user == null)
            {
                return new VerifyOtpResponseDto
                {
                    IsValid = false,
                    Message = "User not found."
                };
            }

            // Find the most recent OTP for this user of the specified type that hasn't been used
            var otp = await _context.Otps
                .Where(o => o.UserId == verifyOtpDto.UserId && o.Type == verifyOtpDto.OtpType && !o.IsUsed)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync(ct);

            if (otp == null)
            {
                return new VerifyOtpResponseDto
                {
                    IsValid = false,
                    Message = $"No active {verifyOtpDto.OtpType} OTP found for this user."
                };
            }

            // Check if OTP has expired
            if (DateTime.UtcNow > otp.ExpiresAt)
            {
                otp.IsUsed = true;
                otp.UpdatedAt = DateTime.UtcNow;
                _context.Otps.Update(otp);
                await _context.SaveChangesAsync(ct);

                return new VerifyOtpResponseDto
                {
                    IsValid = false,
                    Message = "OTP has expired."
                };
            }

            // Check if OTP code matches
            if (otp.Code != verifyOtpDto.Code)
            {
                // Increment attempts
                otp.Attempts++;
                otp.UpdatedAt = DateTime.UtcNow;

                // Lock OTP after 5 failed attempts
                if (otp.Attempts >= 5)
                {
                    otp.IsUsed = true;
                }

                _context.Otps.Update(otp);
                await _context.SaveChangesAsync(ct);

                return new VerifyOtpResponseDto
                {
                    IsValid = false,
                    Message = $"Invalid OTP code. Attempts: {otp.Attempts}/5"
                };
            }

            // OTP code matches - mark as used and update user verification status
            otp.IsUsed = true;
            otp.UpdatedAt = DateTime.UtcNow;

            // Update user verification status based on OTP type
            if (otp.Type == OtpType.Email)
            {
                user.IsEmailVerified = true;
            }
            else if (otp.Type == OtpType.Mobile)
            {
                user.IsMobileVerified = true;
            }

            user.UpdatedAt = DateTime.UtcNow;

            _context.Otps.Update(otp);
            _context.Users.Update(user);
            await _context.SaveChangesAsync(ct);

            return new VerifyOtpResponseDto
            {
                IsValid = true,
                Message = otp.Type == OtpType.Email 
                    ? "Email verified successfully!" 
                    : "Mobile number verified successfully!",
                VerificationType = otp.Type
            };
        }
    }
}