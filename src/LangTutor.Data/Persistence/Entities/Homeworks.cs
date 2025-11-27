using System;

namespace LangTutor.Data.Persistence.Entities
{
    public class Homeworks
    {
        public Guid Id { get; set; }
        public Guid TeacherId { get; set; }
        public TeacherProfile Teacher { get; set; }
        public Guid AssignedStudentId { get; set; }
        public StudentProfile AssignedStudent { get; set; }
        public string Title { get; set; }
        public DateTime DueUtc { get; set; }
        public ICollection<Submissions> Submissions { get; set; } = new List<Submissions>();
    }
}
