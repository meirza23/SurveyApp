using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace SurveyApp.Entity.Entities
{
    public class AppUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? ImageId { get; set; }
        public Image Image { get; set; }
        public Guid? DepartmentId { get; set; }
        public Department Department { get; set; }
        public ICollection<Survey> Surveys { get; set; }
    }
}
