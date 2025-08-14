using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RealEstateBLL.EstateFiles.BaseEstate;
using RealEstateBLL.EstateFiles.Enums;

namespace RealEstateBLL.EstateFiles.ResidentialEstates
{
    /// <summary>
    /// Represents an apartment, which is a type of residential estate.
    /// </summary>
    public class Apartment : Residental
    {
        private string Balcony { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Apartment"/> class with the specified
        /// residential type, legal form, id, address, price, balcony description, and furnishing status.
        /// </summary>
        public Apartment(ResidentialType estateType, LegalForm legalform, string id, Address address, decimal price, string balcony, string funrnished) 
            : base(estateType, legalform, id, address, price, funrnished)
        {
            Balcony = balcony;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Balcony: {Balcony}";
        }

        /// <summary>
        /// Returns detailed information about the apartment, including the balcony and furnishing status.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}
