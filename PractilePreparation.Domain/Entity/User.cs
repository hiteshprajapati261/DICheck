using System.ComponentModel.DataAnnotations;

namespace PractilePreparation.Domain.Entity
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } =  null!;

        [Required]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Mobile { get; set; } = null!;

        [Required]
        [StringLength(250)]
        public string Address { get; set; } = null!;

        [Required]
        public int DepartmentId { get; set; }
    }
}