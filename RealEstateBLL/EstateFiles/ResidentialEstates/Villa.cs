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
    /// Represents a villa, a type of residential property characterized by the number of rooms and whether it is furnished.
    /// Inherits from the <see cref="Residental"/> class and includes properties specific to a villa.
    /// </summary>
    public class Villa : Residental
    {
        private int NumberOfRooms { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Villa"/> class.
        /// </summary>
        public Villa(ResidentialType estateType, LegalForm legalForm, string id, Address address, decimal price, int numberOfRooms, string furnished) : base(estateType, legalForm, id, address, price, furnished)
        {
            NumberOfRooms = numberOfRooms;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Number of rooms: {NumberOfRooms}";
        }

        /// <summary>
        /// Gets detailed information about the villa.
        /// Overrides the <see cref="GetDetails"/> method from the <see cref="Residental"/> class to include additional details specific to a villa.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}
