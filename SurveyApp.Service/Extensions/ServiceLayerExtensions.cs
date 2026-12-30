using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using SurveyApp.Service.Services.Abstractions;
using SurveyApp.Service.Services.Concretes;

namespace SurveyApp.Service.Extensions
{
    public static class ServiceLayerExtensions
    {
        public static IServiceCollection LoadServiceLayerExtension(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly(); 
            services.AddScoped<ISurveyService, SurveyService>();
            services.AddScoped<IUserService, UserService>();

            services.AddAutoMapper(cfg => cfg.AddMaps(assembly));

            return services;
        }
    }
}
