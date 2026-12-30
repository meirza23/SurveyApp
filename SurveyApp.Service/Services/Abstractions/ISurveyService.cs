using SurveyApp.Entity.DTOs.Surveys;
using SurveyApp.Entity.Entities;

namespace SurveyApp.Service.Services.Abstractions
{
    public interface ISurveyService
    {
        Task<List<SurveyDto>> GetAllSurveysAsync();
    }
}
