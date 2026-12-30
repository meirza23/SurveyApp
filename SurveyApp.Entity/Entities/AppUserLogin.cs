using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace SurveyApp.Entity.Entities
{
    public class AppUserLogin : IdentityUserLogin<Guid>
    {
    }
}
