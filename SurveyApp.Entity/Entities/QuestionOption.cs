using System;
using System.Collections.Generic;
using System.Text;
using SurveyApp.Core.Entities;

namespace SurveyApp.Entity.Entities
{
    public class QuestionOption : EntityBase
    {
        public Guid? QuestionId { get; set; }
        public Question Question { get; set; }
        public string Options { get; set; }
    }
}
