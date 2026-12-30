using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using SurveyApp.Data.UnitOfWorks;
using SurveyApp.Entity.DTOs.Surveys;
using SurveyApp.Entity.Entities;
using SurveyApp.Service.Services.Abstractions;

namespace SurveyApp.Service.Services.Concretes
{
    public class SurveyService : ISurveyService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SurveyService(IUnitOfWork unitOfWork,IMapper mapper)
                {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<List<SurveyDto>> GetAllSurveysAsync()
        {
            var surveys = await unitOfWork.GetRepository<Survey>().GetAllAsync();
            var map = mapper.Map<List<SurveyDto>>(surveys);
            return map;
        }
    }
}
