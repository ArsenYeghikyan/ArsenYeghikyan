using System;

namespace LangTutor.Api.Contracts
{
    public class CreateHomeworkDto
    {
        public Guid TeacherId { get; set; }
        public Guid AssignedStudentId { get; set; }
        public string Title { get; set; }
        public DateTime DueUtc { get; set; }
    }
}
