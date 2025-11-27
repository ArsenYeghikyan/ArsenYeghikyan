using System;

namespace LangTutor.Data.Persistence.Entities
{
    public class LessonEvents
    {
        public Guid Id { get; set; }
        public Guid TeacherId { get; set; }
        public TeacherProfile Teacher { get; set; }
        public Guid? StudentId { get; set; }
        public StudentProfile Student { get; set; }
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
        public string Status { get; set; }
    }
}
