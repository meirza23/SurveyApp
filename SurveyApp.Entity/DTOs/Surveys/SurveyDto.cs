using System;
using System.Collections.Generic;
using System.Text;
using SurveyApp.Entity.Entities;

namespace SurveyApp.Entity.DTOs.Surveys
{
    public class SurveyDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Image Image { get; set; }
        public State State { get; set; }
        public Category Category { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public DateTime CreatedDate {  get; set; }
        public string CreatedBy { get; set; }
        public AppUser User { get; set; }
      
    }
}
