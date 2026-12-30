using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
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
        public AnswerOption Value { get; set; }
        public Guid UserId { get; set; }
        public AppUser User { get; set; }
    }

    public class AnswerOption
    {
        public List<Guid>? OptionIds { get; set; }
        public string? Text { get; set; }
        public int? Rating { get; set; }
        public DateTime? Date { get; set; }
    }
}
