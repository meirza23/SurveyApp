using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using SurveyApp.Entity.DTOs.Users;
using SurveyApp.Entity.Entities;

namespace SurveyApp.Service.AutoMapper.Users
{
    public class UserProfile : Profile 
    {
        public UserProfile()
        {
            CreateMap<AppUser, UsersLoginDto>().ReverseMap();
            CreateMap<AppUser, RegisterDto>().ReverseMap();
            CreateMap<AppUser, UserDto>().ReverseMap();
            CreateMap<AppUser, UserProfileDto>().ReverseMap();
        }
    }
}
