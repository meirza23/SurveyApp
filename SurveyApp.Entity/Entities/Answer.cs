using System;
using System.Collections.Generic;
using System.Text;
using SurveyApp.Core.Entities;

namespace SurveyApp.Entity.Entities
{
    public class Answer : EntityBase
    {
        public Guid SurveyId { get; set; }
        public Survey Survey { get; set; }
        public Guid QuestionId { get; set; }
        public Question Question { get; set; }
        public string? Value { get; set; }
        public Guid? QuestionOptionId { get; set; }
        public QuestionOption? QuestionOption { get; set; }
    }
}
