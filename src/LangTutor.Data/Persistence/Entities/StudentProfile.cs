using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace LangTutor.Data.Persistence.Entities
{
    public class StudentProfile
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
        public string Level { get; set; }
        public string Goals { get; set; }
        public string TimeZone { get; set; }
    }
}
