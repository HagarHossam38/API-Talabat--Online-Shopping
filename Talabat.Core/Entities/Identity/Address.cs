namespace Talabat.Core.Entities.Identity
{
    public class Address
    {
        public  int Id  { get; set; }
        public string FName { get; set; }//Talabt : name of person that will recived our order
        public string LName { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public  string Country { get; set; }
        public  string AppUserId { get; set; } //Fk - To represent the relation (1 to 1) between Address and AppUSer
    
    }
}