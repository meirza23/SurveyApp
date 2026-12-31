using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SurveyApp.Service.FluentValidations;
using SurveyApp.Service.Helpers.Images;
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
            services.AddScoped<IMailService, MailService>();
            services.AddScoped<IImageHelper, ImageHelper>();

            services.AddAutoMapper(cfg => cfg.AddMaps(assembly));

            services.AddValidatorsFromAssemblyContaining<UserValidator>();

            return services;
        }
    }
}
