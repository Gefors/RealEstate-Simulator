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
    /// Represents a specific type of commercial property: a Factory.
    /// Inherits from the <see cref="Commercial"/> class and includes additional details specific to factories.
    /// </summary>
    public class Factory : Commercial
    {
        private int RoofHigth { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Factory"/> class.
        /// </summary>
        public Factory(CommercialType estateType, LegalForm legalForm, string id, Address address, decimal price, int roofHigth, string propertyName) : base(estateType, legalForm, id, address, price, propertyName)
        {
            RoofHigth = roofHigth;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Roof higth: {RoofHigth}";
        }

        /// <summary>
        /// Gets a string that provides detailed information about the factory.
        /// Overrides the <see cref="GetDetails"/> method from the <see cref="Commercial"/> class.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}
