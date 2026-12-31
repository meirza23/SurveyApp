using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyApp.Service.Services.Abstractions
{
    public interface IMailService
    {
        Task SendAsync(string to, string subject, string htmlBody);
    }
}
