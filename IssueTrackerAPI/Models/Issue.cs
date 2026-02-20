namespace IssueTrackerAPI.Models
{
    public class Issue
    {
        public int Id { get; set; }

        public required string Title { get; set; }
        public required string Description { get; set; }

        public required string Status { get; set; }
        public required string Priority { get; set; }

        // Foreign Key
        public int UserId { get; set; }

        // Navigation Property
        public User? User { get; set; }
    }
}
