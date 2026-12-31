using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SurveyApp.Entity.DTOs.Users;
using SurveyApp.Entity.Entities;
using SurveyApp.Service.Extensions;
using SurveyApp.Service.Services.Abstractions;
using SurveyApp.Service.Services.Concretes;

namespace SurveyApp.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;
        private readonly IUserService userService;

        public AuthController(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager, IUserService userService)
                {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.userService = userService;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UsersLoginDto userLoginDto)
        {
            if (!ModelState.IsValid)
            {
                return View(userLoginDto);
            }
            var user = await userManager.FindByEmailAsync(userLoginDto.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            }
            var result = await signInManager.PasswordSignInAsync(user,userLoginDto.Password,userLoginDto.RememberMe,lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home", new { Area = "Home"});
            }

            ModelState.AddModelError("", result.IsNotAllowed ? "Giriş yapmadan önce e-postanı doğrulamalısın." : "E-posta veya şifre hatalı.");
            return View(userLoginDto);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register() => View(new RegisterDto());

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if(!ModelState.IsValid)
            {
                return View(registerDto);
            }
            var (identityResult, validationResult) = await userService.RegisterUserAsync(registerDto);

            if (identityResult.Succeeded)
            {
                TempData["RegisterMessage"] = "Kaydınız oluşturuldu. Giriş yapabilmek için e-postanıza gönderdiğimiz linke tıklayın.";
                return RedirectToAction("Login");
            }
            validationResult.AddToModelState(ModelState);
            identityResult.AddToIdentityModelState(ModelState);

            return View(registerDto);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(Guid userId, string token)
        {
            var success = await userService.ConfirmEmailAsync(userId, token);

            TempData["RegisterMessage"] = success ? "E-postanız başarı ile doğrulandı" : "E-postanız doğrulanamadı";

            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPassword() => View(new ForgotPasswordDto());

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto forgotPasswordDto)
        {
            if (!ModelState.IsValid)
            {
                return View(new ForgotPasswordDto());
            }

            await userService.SendPasswordResetMailAsync(forgotPasswordDto.Email);

            TempData["RegisterMessage"] = "Bu e-posta adresi kayıtlıysa şifre sıfırlama linki gönderilecektir.";

            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(Guid userId, string token) => View(new ResetPasswordDto { UserId = userId, Token = token });

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            if (!ModelState.IsValid)
            {
                return View(resetPasswordDto);
            }
            var result = await userService.ResetPasswordAsync(resetPasswordDto);

            if (result.Succeeded)
            {
                TempData["RegisterMessage"] = "Şifreniz başarılı bir şekilde değiştirilmiştir.";
                return RedirectToAction("Login");
            }

            result.AddToIdentityModelState(ModelState);
            return View(resetPasswordDto);

        }
    }
}
