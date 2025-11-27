using System;

namespace LangTutor.Api.Contracts
{
    public class CreateHomeworkDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
    }
}
