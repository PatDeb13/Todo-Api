namespace BlogPatience.Models
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Password { get; set; }=string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
