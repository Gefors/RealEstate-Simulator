using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RealEstateBLL.EstateFiles.BaseEstate;
using RealEstateBLL.EstateFiles.Enums;

namespace RealEstateBLL.EstateFiles.CommercialEstates
{
    /// <summary>
    /// Represents a shop, a type of commercial property characterized by the number of parking spaces and the property name.
    /// Inherits from the <see cref="Commercial"/> class and includes properties specific to a shop.
    /// </summary>
    public class Shop : Commercial
    {
        private int numberOfParkingSpaces { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Shop"/> class.
        /// </summary>
        public Shop(CommercialType estateType, LegalForm legalForm, string id, Address address, decimal price, int numberOfParkingSpaces, string propertyName) : base(estateType, legalForm, id, address, price, propertyName)
        {
            this.numberOfParkingSpaces = numberOfParkingSpaces;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Number of parking spaces: {numberOfParkingSpaces}";
        }

        /// <summary>
        /// Gets detailed information about the shop.
        /// Overrides the <see cref="GetDetails"/> method from the <see cref="Commercial"/> class to include additional details specific to a shop.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}
