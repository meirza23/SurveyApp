using System;
using System.Collections.Generic;
using System.Text;
using SurveyApp.Data.UnitOfWorks;
using SurveyApp.Service.Services.Abstractions;

namespace SurveyApp.Service.Services.Concretes
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
                {
            this.unitOfWork = unitOfWork;
        }
    }
}
