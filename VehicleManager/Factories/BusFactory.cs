using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleManager.Models;

namespace VehicleManager.Factories
{
    /// <summary>
    /// Creates bus objects.
    /// </summary>
    public class BusFactory : IVehicleFactory
    {
        public string Name
        {
            get { return "Bus"; }
        }

        public Vehicle Create(
            string brand,
            int year)
        {
            return new Bus
            {
                Brand = brand,
                Year = year
            };
        }
    }
}
