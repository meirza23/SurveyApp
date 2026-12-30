using System;
using System.Collections.Generic;
using System.Text;
using SurveyApp.Core.Entities;

namespace SurveyApp.Entity.Entities
{
    public class Survey : EntityBase
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public State State { get; set; }
        public Guid ImageId { get; set; }
        public Image Image { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public bool IsArchived { get; set; } = false;
        public bool IsTemplate { get; set; } = false;
        public ICollection<SurveyQuestion> SurveyQuestions { get; set; }
        public ICollection<SurveyDepartment> SurveyDepartments { get; set; }
        public ICollection<SurveyResponse> SurveyResponses { get; set; }
    }
    public enum State
    {
        Taslak = 1,
        Yayında = 2,
        Kapandı = 3
    }
}
