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
    /// Represents a university, a type of institutional property characterized by the number of programs offered and the number of employees.
    /// Inherits from the <see cref="Institutuonal"/> class and includes properties specific to a university.
    /// </summary>
    public class University : Institutuonal
    {
        private int NumberOfPrograms { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="University"/> class.
        /// </summary>
        public University(InstitutuonalType estateType, LegalForm legalForm, string id, Address address, decimal price, int numberOfPrograms, int numberOfEmployees) : base(estateType, legalForm, id, address, price, numberOfEmployees)
        {
            NumberOfPrograms = numberOfPrograms;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Number of programs: {NumberOfPrograms}";
        }

        /// <summary>
        /// Gets detailed information about the university.
        /// Overrides the <see cref="GetDetails"/> method from the <see cref="Institutuonal"/> class to include additional details specific to a university.
        /// </summary>
        public override string GetDetails()
        {
           string value = ToString();

           return value;
        }
    }
}
