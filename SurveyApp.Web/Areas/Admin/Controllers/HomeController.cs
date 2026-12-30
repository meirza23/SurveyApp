using Microsoft.AspNetCore.Mvc;
using SurveyApp.Service.Services.Abstractions;

namespace SurveyApp.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        private readonly ISurveyService surveyService;

        public HomeController(ISurveyService surveyService)
                {
            this.surveyService = surveyService;
        }

        public async Task<IActionResult> Index()
        {
            var surveys = await surveyService.GetAllSurveysAsync();
            return View(surveys);
        }
    }
}
