using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using SurveyApp.Entity.DTOs.Images;
using SurveyApp.Entity.Enums;

namespace SurveyApp.Service.Helpers.Images
{
    public interface IImageHelper
    {
        Task<ImageUploadedDTO> Upload(string name, IFormFile imageFile, ImageType imageType, string folderName = null);
        void Delete(string imageName);
    }
}
