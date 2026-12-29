using System;
using System.Collections.Generic;
using System.Text;
using SurveyApp.Core.Entities;

namespace SurveyApp.Entity.Entities
{
    public class SurveyQuestion : EntityBase
    {
        public Guid SurveyId { get; set; }
        public Survey Survey { get; set; }
        public Guid QuestionId { get; set; }
        public Question Question { get; set; }
        public int OrderNo { get; set; }
        public bool IsRequired { get; set; }
        public int? MaxSelection { get; set; }
    }
}
