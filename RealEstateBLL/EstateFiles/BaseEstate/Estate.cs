using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RealEstateBLL.EstateFiles.Enums;

namespace RealEstateBLL.EstateFiles.BaseEstate
{
    /// <summary>
    /// Represents a general estate with basic properties such as ID, Address, Price, and LegalForm. 
    /// It can represent different estate types such as Residential, Commercial, or Institutional.
    /// </summary>
    public abstract class Estate : IEstate
    {
        public string Id { get; set; }
        public Address Address { get; set; }
        public ResidentialType? ResidentialType { get; set; }
        public CommercialType? CommercialType { get; set; }
        public InstitutuonalType? InstitutuonalType { get; set; }
        public LegalForm LegalForm { get; set; }
        public decimal Price { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Estate"/> class for a residential estate.
        /// </summary>
        public Estate(ResidentialType estateType, LegalForm legalForm, string id, Address address, decimal price)
        {
            ResidentialType = estateType;
            LegalForm = legalForm;
            Id = id;
            Address = address;
            Price = price;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Estate"/> class for a commercial estate.
        /// </summary>
        public Estate(CommercialType estateType, LegalForm legalForm, string id, Address address, decimal price)
        {
            CommercialType = estateType;
            LegalForm = legalForm;
            Id = id;
            Address = address;
            Price = price;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Estate"/> class for an institutional estate.
        /// </summary>
        public Estate(InstitutuonalType estateType, LegalForm legalForm, string id, Address address, decimal price)
        {
            InstitutuonalType = estateType;
            LegalForm = legalForm;
            Id = id;
            Address = address;
            Price = price;
        }

        /// <summary>
        /// Abstract method to get detailed information about the estate. 
        /// This method must be implemented in subclasses.
        /// </summary>
        public abstract string GetDetails();

        /// <summary>
        /// Returns a string representation of the estate, including type, legal form, ID, address, and price.
        /// </summary>
        public override string ToString()
        {
            StringBuilder textOut = new StringBuilder();
            if (ResidentialType.HasValue)
            {
                textOut.Append(ResidentialType.Value).Append("  - ");
            }
            else if (CommercialType.HasValue)
            {
                textOut.Append(CommercialType.Value).Append("  - ");
            }
            else if (InstitutuonalType.HasValue)
            {
                textOut.Append(InstitutuonalType.Value).Append("  - ");
            }
            textOut.Append(LegalForm).Append(" - ID: ");
            textOut.Append(Id).Append(" Address( Street: ");

            if (Address != null)
            {
                textOut.Append(Address.Street).Append(", City: ");
                textOut.Append(Address.City).Append(", ZipCode: ");
                textOut.Append(Address.PostalCode).Append(", Country: ");
                textOut.Append(Address.Country);
            }
            textOut.Append(") Price: ");

            textOut.Append(Price).Append(", ");
            return textOut.ToString();
        }
    }
}
