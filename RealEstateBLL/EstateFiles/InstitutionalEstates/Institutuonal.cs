using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RealEstateBLL.EstateFiles.BaseEstate;
using RealEstateBLL.EstateFiles.Enums;

namespace RealEstateBLL.EstateFiles.InstitutuonalEstates
{
    /// <summary>
    /// Represents an institutional estate, which is a subclass of <see cref="Estate"/>.
    /// </summary>
    public abstract class Institutuonal : Estate
    {
        private int NumberOfEmployees { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Institutuonal"/> class with the specified
        /// institutional type, legal form, id, address, price, and number of employees.
        /// </summary>
        public Institutuonal(InstitutuonalType estateType, LegalForm legalForm, string id, Address address, decimal price, int numberOfEmployees) : base(estateType, legalForm, id, address, price)
        {
            NumberOfEmployees = numberOfEmployees;
        }

        public override string ToString()
        {
            return $"{base.ToString()} Number of employees: {NumberOfEmployees}";
        }

        /// <summary>
        /// Returns detailed information about the institutional estate, including the number of employees.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}
