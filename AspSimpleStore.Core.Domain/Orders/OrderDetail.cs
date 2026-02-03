namespace AspSimpleStore.shopUI.Models
{
    public class OrderDetail
    {
        public int Id { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }
    }
}
