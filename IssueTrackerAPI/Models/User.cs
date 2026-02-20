namespace IssueTrackerAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        // One user → many issues
        public List<Issue>? Issues { get; set; }
    }
}
