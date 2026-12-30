using System;
using System.Collections.Generic;
using System.Text;
using SurveyApp.Core.Entities;

namespace SurveyApp.Entity.Entities
{
    public class SurveyResponse : EntityBase
    {
        public Guid SurveyId { get; set; }
        public Survey Survey { get; set; }
        public Guid UserId { get; set; }
        public AppUser User { get; set; }
        public bool IsCompleted { get; set; }
    }
}
