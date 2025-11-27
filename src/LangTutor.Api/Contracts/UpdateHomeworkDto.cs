using System;

namespace LangTutor.Api.Contracts
{
    public class UpdateHomeworkDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
    }
}
