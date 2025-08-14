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
    /// Represents a specific type of institutional property: a Hospital.
    /// Inherits from the <see cref="Institutuonal"/> class and includes additional details specific to hospitals.
    /// </summary>
    public class Hospital : Institutuonal
    {
        private int PatientCapacity { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Hospital"/> class.
        /// </summary>
        public Hospital(InstitutuonalType estateType, LegalForm legalForm, string id, Address address, decimal price, int patientCapacity, int numberOfEmployees) : base(estateType, legalForm, id, address, price, numberOfEmployees)
        {
            PatientCapacity = patientCapacity;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Patient capacity: {PatientCapacity}";
        }

        /// <summary>
        /// Gets a string that provides detailed information about the hospital.
        /// Overrides the <see cref="GetDetails"/> method from the <see cref="Institutuonal"/> class.
        /// </summary>
        public override string GetDetails()
        {
            string value = ToString();

            return value;
        }
    }
}
