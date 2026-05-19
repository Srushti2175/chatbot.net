using System;

namespace Final_project.Models
{
    public class QuizAttempt
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string SessionId { get; set; }
        public string Topic { get; set; }
        public int TotalQ { get; set; }
        public int Correct { get; set; }
        public decimal Score { get; set; }
        public DateTime TakenAt { get; set; }
    }
}
