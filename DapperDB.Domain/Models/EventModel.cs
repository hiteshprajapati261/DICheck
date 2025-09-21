namespace DapperDB.Domain.Models
{
    public class EventModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Venue { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndData { get; set; }
        public decimal Price { get; set; }
        public int TotalCount { get; set; }
        public DateTime CreatedDate { get; set; }
        public int RemainingCount { get; set; }
    }
}
