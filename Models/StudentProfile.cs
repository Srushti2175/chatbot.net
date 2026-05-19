using System;

namespace Final_project.Models
{
    public class StudentProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Field { get; set; }
        public string Year { get; set; }
        public string FavSubject { get; set; }
        public string WeakSubject { get; set; }
        public string LearnStyle { get; set; }
        public string AnswerStyle { get; set; }
        public int IsProfileComplete { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
