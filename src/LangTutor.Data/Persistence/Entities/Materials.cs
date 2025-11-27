using System;

namespace LangTutor.Data.Persistence.Entities
{
    public class Materials
    {
        public Guid Id { get; set; }
        public Guid OwnerTeacherId { get; set; }
        public TeacherProfile OwnerTeacher { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string FilePath { get; set; }
        public string Url { get; set; }
        public string Visibility { get; set; }
        public Guid? AssignedStudentId { get; set; }
        public StudentProfile AssignedStudent { get; set; }
    }
}
