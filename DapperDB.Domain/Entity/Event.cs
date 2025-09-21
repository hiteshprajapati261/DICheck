namespace DapperDB.Domain.Entity
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Venue { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndData { get; set; }
        public decimal Price { get; set; }
        public int TotalCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
