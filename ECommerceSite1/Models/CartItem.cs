using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceSite1.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        public int Quantity { get; set; }

        public string UserId { get; set; }
    }
}
