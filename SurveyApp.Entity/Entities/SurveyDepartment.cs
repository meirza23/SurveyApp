using System;
using System.Collections.Generic;
using System.Text;
using SurveyApp.Core.Entities;

namespace SurveyApp.Entity.Entities
{
    public class SurveyDepartment : EntityBase
    {
        public Guid SurveyId { get; set; }
        public Survey Survey { get; set; }
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; }
    }
}
