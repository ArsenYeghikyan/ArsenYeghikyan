using System;

namespace LangTutor.Data.Persistence.Entities
{
    public class TeacherStudentLink
    {
        public Guid TeacherId { get; set; }
        public TeacherProfile Teacher { get; set; }
        public Guid StudentId { get; set; }
        public StudentProfile Student { get; set; }
    }
}
