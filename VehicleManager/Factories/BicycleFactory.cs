using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleManager.Models;

namespace VehicleManager.Factories
{
    /// <summary>
    /// Creates bicycle objects.
    /// </summary>
    public class BicycleFactory : IVehicleFactory
    {
        public string Name
        {
            get { return "Bicycle"; }
        }

        public Vehicle Create(
            string brand,
            int year)
        {
            return new Bicycle
            {
                Brand = brand,
                Year = year
            };
        }
    }
}
