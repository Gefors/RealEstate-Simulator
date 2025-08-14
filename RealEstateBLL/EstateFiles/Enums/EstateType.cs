using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstateBLL.EstateFiles.Enums
{
    /// <summary>
    ///An enum class with diffrent types.
    /// </summary>

    public enum CatagoryType
    {
        Residental,
        Commercial,
        Institutuonal
    }

    public enum ResidentialType
    {
        Apartment,
        Villa,
        Rowhouse
    }
    public enum CommercialType
    {
        Warehouse,
        Shop,
        Hotel,
        Factory
    }
    public enum InstitutuonalType
    {
        School,
        University,
        Hospital
    }

}
