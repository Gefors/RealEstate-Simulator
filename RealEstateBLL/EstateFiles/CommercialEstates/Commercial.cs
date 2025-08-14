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
    /// Represents a commercial estate, which is a subclass of <see cref="Estate"/>.
    /// </summary>
    public abstract class Commercial : Estate
    {
        private string PropertyName { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Commercial"/> class with the specified
        /// commercial type, legal form, id, address, price, and property name.
        /// </summary>
        public Commercial(CommercialType estateType, LegalForm legalForm, string id, Address address, decimal price, string propertyName) : base(estateType, legalForm, id, address, price)
        {
            PropertyName = propertyName;
        }

        public override string ToString()
        {
            return $"{base.ToString()} Number of employees: {PropertyName}";
        }

        /// <summary>
        /// Returns detailed information about the commercial property, including the property name.
        /// </summary>
        /// 
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}
