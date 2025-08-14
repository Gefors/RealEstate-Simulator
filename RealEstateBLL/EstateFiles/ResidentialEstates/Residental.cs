using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using RealEstateBLL.EstateFiles.BaseEstate;
using RealEstateBLL.EstateFiles.Enums;

namespace RealEstateBLL.EstateFiles.ResidentialEstates
{
    /// <summary>
    /// Represents a residential estate with additional properties specific to residential properties.
    /// Inherits from the <see cref="Estate"/> class and includes details such as furnishing status.
    /// </summary>
    public abstract class Residental : Estate
    {
        private string Furnished { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Residential"/> class.
        /// </summary>
        public Residental(ResidentialType estateType, LegalForm legalform, string id, Address address, decimal price, string furnished) 
            : base(estateType, legalform, id, address, price)
        {
            Furnished = furnished;
        }

        public override string ToString()
        {
            return $"{base.ToString()} Furnished: {Furnished}";
        }

        /// <summary>
        /// Gets detailed information about the residential estate.
        /// Overrides the <see cref="GetDetails"/> method from the <see cref="Estate"/> class.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }


    }
}
