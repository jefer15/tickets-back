namespace tickets_back.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string User { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Abierto";
    }
}
