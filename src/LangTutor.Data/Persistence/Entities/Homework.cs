using System;

namespace LangTutor.Data.Persistence.Entities
{
    public class Homework
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
    }
}
