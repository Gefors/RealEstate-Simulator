using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstateBLL.EstateFiles.BaseEstate
{
    /// <summary>
    /// Represents a physical address with street, city, postal code, and country information.
    /// </summary>
    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public int PostalCode { get; set; }
        public Countries Country { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Address"/> class with the specified
        /// street, city, postal code, and country.
        /// </summary>
        public Address(string street, string city, int postalCode, Countries country)
        {
            Street = street;
            City = city;
            PostalCode = postalCode;
            Country = country;
        }
    }
}
