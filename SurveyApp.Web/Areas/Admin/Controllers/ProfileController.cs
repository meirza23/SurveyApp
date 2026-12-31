using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using SurveyApp.Entity.DTOs.Users;
using SurveyApp.Service.Extensions;
using SurveyApp.Service.Services.Abstractions;

namespace SurveyApp.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUserService userService;
        private readonly IToastNotification toast;

        public ProfileController(IUserService userService, IToastNotification toast)
        {
            this.userService = userService;
            this.toast = toast;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var profile = await userService.GetCurrentUserProfileAsync();

            if (profile is null)
                return NotFound();
            return View(profile);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(UserProfileDto userProfileDto)
        {
            if(!ModelState.IsValid)
                return View(userProfileDto);
            var result = await userService.UpdateCurrentUserProfileAsync(userProfileDto);

            if (!result.Succeeded)
            {
                result.AddToIdentityModelState(ModelState);
                return View(userProfileDto);
            }
            toast.AddSuccessToastMessage("Bilgileriniz başarıyla güncellendi.",
                new ToastrOptions { Title = "Başarılı" });

            return RedirectToAction(nameof(Index));
        }
    }
}
