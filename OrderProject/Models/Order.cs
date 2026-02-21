
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using OrderProject.Enums;

namespace OrderProject.Models
{
    public class Order
    {
       
        public int OrderId { get; set; }

        [Required]
        [MinLength(2)]
        public string CustomerName { get; set; } = "";
    
        public DateTime OrderDate { get; set; }

        [Range(1, 100000)]
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }

    }
}
