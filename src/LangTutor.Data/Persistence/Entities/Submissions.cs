using System;

namespace LangTutor.Data.Persistence.Entities
{
    public class Submissions
    {
        public Guid Id { get; set; }
        public Guid HomeworkId { get; set; }
        public Homeworks Homework { get; set; }
        public Guid StudentId { get; set; }
        public StudentProfile Student { get; set; }
        public DateTime SubmittedAt { get; set; }
        public SubmissionStatus Status { get; set; }
        public int Grade { get; set; }
        public string Feedback { get; set; }
    }
}
