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
    /// Represents a rowhouse, a type of residential property characterized by multiple floors and rooms.
    /// Inherits from the <see cref="Villa"/> class and includes additional properties specific to a rowhouse.
    /// </summary>
    public class Rowhouse : Villa
    {
        private int NumberOfFloors { get; set; }


        /// <summary>
        /// Initializes a new instance of the <see cref="Rowhouse"/> class.
        /// </summary>
        public Rowhouse(ResidentialType estateType, LegalForm legalForm, string id, Address address, decimal price, int numberOfRooms, int numberOfFloors, string furnished) : base(estateType, legalForm, id, address, price, numberOfRooms, furnished)
        {
            NumberOfFloors = numberOfFloors;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Number of rooms: {NumberOfFloors}";
        }

        /// <summary>
        /// Gets detailed information about the rowhouse.
        /// Overrides the <see cref="GetDetails"/> method from the <see cref="Villa"/> class to include additional details specific to a rowhouse.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}
