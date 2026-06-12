using System;

namespace KickMulti.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = "";

        public string Email { get; set; } = "";

        public string PasswordHash { get; set; } = "";

        public string Role { get; set; } = "Viewer";

        public int Points { get; set; }

        public double WatchHours { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}