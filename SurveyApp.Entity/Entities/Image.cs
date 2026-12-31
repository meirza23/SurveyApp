using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualBasic.FileIO;
using SurveyApp.Core.Entities;

namespace SurveyApp.Entity.Entities
{
    public class Image : EntityBase
    {

        public Image()
                {
                    
                }

        public Image(string fileName, string fileType, string createdBy)
        {
            FileName = fileName;
            FileType = fileType;
            CreatedBy = createdBy;
        }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public ICollection<Survey> Surveys { get; set; }
        public ICollection<AppUser> Users { get; set; }
        
    }
}
