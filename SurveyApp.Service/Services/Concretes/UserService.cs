using System.Net;
using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Routing;
using SurveyApp.Data.UnitOfWorks;
using SurveyApp.Entity.DTOs.Users;
using SurveyApp.Entity.Entities;
using SurveyApp.Entity.Enums;
using SurveyApp.Service.Helpers.Images;
using SurveyApp.Service.Services.Abstractions;

namespace SurveyApp.Service.Services.Concretes
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<AppUser> userManager;
        private readonly IMapper mapper;
        private readonly IValidator<AppUser> validator;
        private readonly LinkGenerator linkGenerator;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IMailService mailService;
        private readonly SignInManager<AppUser> signInManager;
        private readonly IImageHelper imageHelper;

        public UserService(IUnitOfWork unitOfWork,UserManager<AppUser> userManager, IMapper mapper, IValidator<AppUser> validator, LinkGenerator linkGenerator, IHttpContextAccessor httpContextAccessor,IMailService mailService, SignInManager<AppUser> signInManager, IImageHelper imageHelper)
                {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.mapper = mapper;
            this.validator = validator;
            this.linkGenerator = linkGenerator;
            this.httpContextAccessor = httpContextAccessor;
            this.mailService = mailService;
            this.signInManager = signInManager;
            this.imageHelper = imageHelper;
        }

        public async Task<(IdentityResult identityResult, ValidationResult validationResult)> RegisterUserAsync(RegisterDto registerDto)
        {
            var user = mapper.Map<AppUser>(registerDto);
            user.UserName = registerDto.Email;

            var validation = await validator.ValidateAsync(user);

            if (!validation.IsValid)
                return (IdentityResult.Failed(), validation);

            var result = await userManager.CreateAsync(user,registerDto.Password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "Staff");

                try
                {
                    await SendConfirmationMailAsync(user);
                }
                catch
                {
                    await userManager.DeleteAsync(user);
                    return (Fail("Doğrulama maili gönderilemedi, lütfen tekrar deneyin."), validation);
                }
            }
            return (result, validation);
        }

        private async Task SendConfirmationMailAsync(AppUser user)
        {
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

            var link = linkGenerator.GetUriByAction(
                httpContextAccessor.HttpContext,
                action: "ConfirmEmail",
                controller: "Auth",
                values: new { area = "Home", userId = user.Id, token = token}
                );
            var body = $"<p>Merhaba {WebUtility.HtmlEncode(user.FirstName)},</p><p>Hesabını doğrulamak için <a href=\"{link}\">buraya tıkla</a>.</p>";

            await mailService.SendAsync(user.Email, "E-posta doğrulama", body);
        }

        public async Task<bool> ConfirmEmailAsync(Guid userId, string token)
        {
            var user = await userManager.FindByIdAsync(userId.ToString());

            if (user == null)
                return false;

            var result = await userManager.ConfirmEmailAsync(user, token);

            return result.Succeeded;
        }

        public async Task SendPasswordResetMailAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
                return;
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var link = linkGenerator.GetUriByAction(
                httpContextAccessor.HttpContext,
                action: "ResetPassword",
                controller: "Auth",
                values: new { area = "Home", userId = user.Id, token = token });
            var body = $"<p>Merhaba {WebUtility.HtmlEncode(user.FirstName)},</p>" +
           $"<p>Şifreni sıfırlamak için <a href=\"{link}\">buraya tıkla</a>.</p>" +
           "<p>Bu isteği sen yapmadıysan bu maili dikkate alma, şifren değişmez.</p>"; 
            await mailService.SendAsync(email, "Şifre Sıfırlama",body);
        }

        public async Task<IdentityResult> ResetPasswordAsync(ResetPasswordDto resetPassword)
        {
            var user = await userManager.FindByIdAsync(resetPassword.UserId.ToString());

            if(user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "Link geçersiz." });
            }

            return await userManager.ResetPasswordAsync(user, resetPassword.Token, resetPassword.Password);
        }

        public async Task<UserProfileDto> GetCurrentUserProfileAsync()
        {
            var user = await GetCurrentUserAsync();

            if (user is null)
                return null;

            var map = mapper.Map<UserProfileDto>(user);
            map.ImageFileName = await GetImageFileNameAsync(user.ImageId);

            return map;
        }

        public async Task<IdentityResult> UpdateCurrentUserProfileAsync(UserProfileDto userProfileDto)
        {
            var user = await GetCurrentUserAsync();
            if (user is null)
                return Fail("Kullanıcı bulunamadı.");

            var isVerified = await userManager.CheckPasswordAsync(user, userProfileDto.CurrentPassword);
            if (!isVerified)
                return Fail("Mevcut şifreniz hatalı");

            if (!string.IsNullOrEmpty(userProfileDto.NewPassword))
            {
                var passResult = await userManager.ChangePasswordAsync(
                    user, userProfileDto.CurrentPassword, userProfileDto.NewPassword);
                if (!passResult.Succeeded)
                    return passResult;
            }

            if (userProfileDto.Photo is not null)
            {
                var imageUpload = await imageHelper.Upload(
                    $"{userProfileDto.FirstName}{userProfileDto.LastName}",
                    userProfileDto.Photo,
                    ImageType.User);

                Image image = new(imageUpload.FullName, userProfileDto.Photo.ContentType, userProfileDto.Email);

                await unitOfWork.GetRepository<Image>().AddAsync(image);
                await unitOfWork.SaveAsync();

                user.ImageId = image.Id;
            }

            user.FirstName = userProfileDto.FirstName;
            user.LastName = userProfileDto.LastName;
            user.PhoneNumber = userProfileDto.PhoneNumber;

            var result = await userManager.UpdateAsync(user);

            if (result.Succeeded)
                await signInManager.RefreshSignInAsync(user);

            return result;

        }

        private async Task<string?> GetImageFileNameAsync(Guid? imageId)
        {
            if (imageId is null)
                return null;

            var image = await unitOfWork.GetRepository<Image>().GetByGuidAsync(imageId.Value);
            return image?.FileName;
        }
        private async Task<AppUser?> GetCurrentUserAsync()
        {
            var principal = httpContextAccessor.HttpContext?.User;

            if (principal is null)
                return null;

            return await userManager.GetUserAsync(principal);
        }
        private static IdentityResult Fail(string message)
            => IdentityResult.Failed(new IdentityError { Description = message });
    }
}
