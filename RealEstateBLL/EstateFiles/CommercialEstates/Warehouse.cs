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
    /// Represents a warehouse, a type of commercial property characterized by its size in square meters and property name.
    /// Inherits from the <see cref="Commercial"/> class and includes additional properties specific to a warehouse.
    /// </summary>
    public class Warehouse : Commercial
    {
        private int squareMeters { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Warehouse"/> class.
        /// </summary>
        public Warehouse(CommercialType estateType, LegalForm legalForm, string id, Address address, decimal price, int squareMeters, string propertyName) : base(estateType, legalForm, id, address, price, propertyName)
        {
            this.squareMeters = squareMeters;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Square meters: {squareMeters}";
        }

        /// <summary>
        /// Gets detailed information about the warehouse.
        /// Overrides the <see cref="GetDetails"/> method from the <see cref="Commercial"/> class to include additional details specific to a warehouse.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}
