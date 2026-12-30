using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using SurveyApp.Entity.DTOs.Surveys;
using SurveyApp.Entity.Entities;

namespace SurveyApp.Service.AutoMapper.Surveys
{
    public class SurveyProfile : Profile
    {
        public SurveyProfile()
                {
            CreateMap<Survey, SurveyDto>().ReverseMap();
                }
    }
}
