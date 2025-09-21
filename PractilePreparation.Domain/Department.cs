using System.ComponentModel.DataAnnotations;

namespace PractilePreparation.Domain
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;
    }
}