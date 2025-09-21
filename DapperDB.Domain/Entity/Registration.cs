namespace DapperDB.Domain.Entity
{
    public class Registration
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string Name { get; set; } = null!;
        public int TotalSeat { get; set; }
    }
}