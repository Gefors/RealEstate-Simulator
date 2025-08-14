using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RealEstateBLL.EstateFiles.Enums;

namespace RealEstateBLL.EstateFiles.BaseEstate
{
    /// <summary>
    /// Defines the contract for an estate, providing the essential properties that any estate class should implement.
    /// </summary>
    public interface IEstate
    {
        string Id { get; set; }
        Address Address { get; set; }
        CommercialType? CommercialType { get; set; }
        ResidentialType? ResidentialType { get; set; }
        InstitutuonalType? InstitutuonalType { get; set; }
        LegalForm LegalForm { get; set; }

    }
}
