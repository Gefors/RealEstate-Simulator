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
    /// Represents a school, a type of institutional property characterized by the number of students and employees.
    /// Inherits from the <see cref="Institutuonal"/> class and includes properties specific to a school.
    /// </summary>
    public class School : Institutuonal
    {
        private int NumberOfStudents { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="School"/> class.
        /// </summary>
        public School(InstitutuonalType estateType, LegalForm legalForm, string id, Address address, decimal price, int numberOfStudents, int numberOfEmployees) : base(estateType, legalForm, id, address, price, numberOfEmployees)
        {
            NumberOfStudents = numberOfStudents;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Number of students: {NumberOfStudents}";
        }

        /// <summary>
        /// Gets detailed information about the school.
        /// Overrides the <see cref="GetDetails"/> method from the <see cref="Institutuonal"/> class to include additional details specific to a school.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}

