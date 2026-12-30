using System;
using System.Collections.Generic;
using System.Text;
using SurveyApp.Core.Entities;

namespace SurveyApp.Entity.Entities
{
    public class Question : EntityBase
    {
        public string Text { get; set; }
        public QuestionType QuestionType { get; set; }
        public ICollection<QuestionOption> QuestionOptions { get; set; }
    }
    public enum QuestionType
    {
        singlechoice = 1,
        multiplechoice = 2,
        openended = 3,
        rating = 4,
        date = 5
    }
}
