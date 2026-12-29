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
    }
    public enum QuestionType
    {
        teksecim = 1,
        coksecim = 2,
        acikuclu = 3,
        puanlama = 4,
        tarih = 5
    }
}
