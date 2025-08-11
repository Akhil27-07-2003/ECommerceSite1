namespace ECommerceSite1.Models
{
    public class Order
    {
         public int Id { get; set; }
        public string UserId { get; set; } // For authenticated users
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public DateTime OrderDate { get; set; }

        public List<OrderDetail> OrderDetails { get; set; }
    }
}
