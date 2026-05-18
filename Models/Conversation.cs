using System;

namespace Final_project.Models
{
    public class Conversation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Role { get; set; }
        public string Message { get; set; }
        public string SessionId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
