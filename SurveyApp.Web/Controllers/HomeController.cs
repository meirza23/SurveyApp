using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SurveyApp.Service.Services.Abstractions;
using SurveyApp.Web.Models;

namespace SurveyApp.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> logger;
        private readonly ISurveyService surveyService;

        public HomeController(ILogger<HomeController> logger,ISurveyService surveyService)
                {
            this.logger = logger;
            this.surveyService = surveyService;
        }

        public async Task<IActionResult> Index()
        {
            var surveys = await surveyService.GetAllSurveysAsync();
            return View(surveys);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
