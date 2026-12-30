using SurveyApp.Core.Entities;

namespace SurveyApp.Entity.Entities
{
    public class Department : EntityBase
    {
        public string Name { get; set; }
        public ICollection<AppUser> Users { get; set; }
    }
}
