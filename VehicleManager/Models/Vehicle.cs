using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleManager.Models
{
    /// <summary>
    /// Base class for all vehicles.
    /// </summary>
    [Serializable]
    public abstract class Vehicle
    {
        public string Brand { get; set; }

        public int Year { get; set; }

        public override string ToString()
        {
            return GetType().Name + " | " + Brand + " | " + Year;
        }
    }
}
