using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using SurveyApp.Entity.DTOs.Users;

namespace SurveyApp.Service.Services.Abstractions
{
    public interface IUserService
    {
        Task<(IdentityResult identityResult, ValidationResult validationResult)> RegisterUserAsync(RegisterDto registerDto);
        Task<bool> ConfirmEmailAsync(Guid userId, string token);
        Task SendPasswordResetMailAsync(string email);
        Task<IdentityResult> ResetPasswordAsync(ResetPasswordDto resetPassword);
        Task<UserProfileDto> GetCurrentUserProfileAsync();
        Task<IdentityResult> UpdateCurrentUserProfileAsync(UserProfileDto userProfileDto);
    }
}
