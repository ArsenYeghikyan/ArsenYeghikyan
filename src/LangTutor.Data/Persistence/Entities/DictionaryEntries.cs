using System;

namespace LangTutor.Data.Persistence.Entities
{
    public class DictionaryEntries
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public StudentProfile Student { get; set; }
        public string Term { get; set; }
        public string Translation { get; set; }
        public string Note { get; set; }
        public string Tags { get; set; }
        public int Progress { get; set; }
    }
}
