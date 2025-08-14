using RealEstateBLL.EstateFiles.BaseEstate;
using RealEstateBLL.EstateFiles.Enums;

namespace RealEstateBLL.EstateFiles.CommercialEstates
{
    /// <summary>
    /// Represents a specific type of commercial property: a Hotel.
    /// Inherits from the <see cref="Commercial"/> class and includes additional details specific to hotels.
    /// </summary>
    public class Hotel : Commercial
    {
        private int GuestCapacity { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Hotel"/> class.
        /// </summary>
        public Hotel(CommercialType estateType, LegalForm legalForm, string id, Address address, decimal price, int guestCapacity, string propertyName) : base(estateType, legalForm, id, address, price, propertyName)
        {
            GuestCapacity = guestCapacity;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Guest capacity: {GuestCapacity}";
        }

        /// <summary>
        /// Gets a string that provides detailed information about the hotel.
        /// Overrides the <see cref="GetDetails"/> method from the <see cref="Commercial"/> class.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}