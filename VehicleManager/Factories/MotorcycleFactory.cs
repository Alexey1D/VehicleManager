using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleManager.Models;

namespace VehicleManager.Factories
{
    /// <summary>
    /// Creates motorcycle objects.
    /// </summary>
    public class MotorcycleFactory : IVehicleFactory
    {
        public string Name
        {
            get { return "Motorcycle"; }
        }

        public Vehicle Create(
            string brand,
            int year)
        {
            return new Motorcycle
            {
                Brand = brand,
                Year = year
            };
        }
    }
}
