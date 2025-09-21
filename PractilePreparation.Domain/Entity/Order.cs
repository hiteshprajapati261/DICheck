using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PractilePreparation.Domain.Entity
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        [StringLength(24)]
        public string OrderNumber { get; set; } = null!;

        [Required]
        public DateTime OrderDate { get; set; }

        [NotMapped]
        public List<OrderDetail> OrderDetails { get; set; }
    }
}
