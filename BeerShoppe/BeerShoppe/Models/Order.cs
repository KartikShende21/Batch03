namespace BeerShoppe.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int BeerId { get; set; }
        public Beer Beer { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
