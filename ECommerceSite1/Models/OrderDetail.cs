namespace ECommerceSite1.Models
{
    public class OrderDetail
    {

            public int Id { get; set; }
            public int OrderId { get; set; }
            public int ProductId { get; set; }

            public int Quantity { get; set; }

            // ✅ Add this if missing
            public decimal UnitPrice { get; set; }

            // Navigation properties
            public Product Product { get; set; }
            public Order Order { get; set; }
        }

    }
