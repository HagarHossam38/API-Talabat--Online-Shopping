namespace Talabat.Core.Entities
{
    public class BasketItem
    {
        //We didn't use ProductDTo because we need to display in the cart different properties
        public  int Id { get; set; }
        public  string ProductName { get; set; }
        public  string PictureUrl { get; set; }
        public  string Brand { get; set; }
        public  string Category { get; set; }
        public  decimal Price { get; set; }
        public  int Quantity { get; set; }
    
    }
}