using System;

namespace Final_project.Models
{
    public class Quiz
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string QuestionsJson { get; set; }
        public string Status { get; set; } // "Pending" or "Completed"
        public string Score { get; set; } // e.g. "4/5"
        public DateTime CreatedAt { get; set; }
    }
}
