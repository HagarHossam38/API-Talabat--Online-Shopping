using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities.Order
{
    public class Address
    {
        public Address() { }
        public Address(string firstName, string lastName, string street, string city, string country)
        {
            FirstName = firstName;
            LastName = lastName;
            Street = street;
            City = city;
            Country = country;
        }

        //Not be represented as a table in DB=>So it's doesn't have an PK
        //it will be a col in Order Table
        public string FirstName {  get; set; }
        public string LastName {  get; set; }
        public string Street {  get; set; }
        public string City {  get; set; }
        public string Country {  get; set; }
    }
}
