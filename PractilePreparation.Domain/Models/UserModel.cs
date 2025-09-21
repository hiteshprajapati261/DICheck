namespace PractilePreparation.Domain.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Mobile { get; set; }
        public string Address { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
    }
}