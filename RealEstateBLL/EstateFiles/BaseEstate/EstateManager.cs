using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstateBLL.EstateFiles.BaseEstate
{
    /// <summary>
    /// Manages a collection of Estate objects, providing operations to add, delete, update, and retrieve estates.
    /// </summary>
    public class EstateManager : ListManager<Estate>
    {

       // private List<Estate> estates;

        /// <summary>
        /// Initializes a new instance of the <see cref="EstateManager"/> class.
        /// </summary>
        public EstateManager()
        {
        }
    }
}
