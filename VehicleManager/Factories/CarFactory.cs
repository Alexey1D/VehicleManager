using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleManager.Models;

namespace VehicleManager.Factories
{
    /// <summary>
    /// Creates car objects.
    /// </summary>
    public class CarFactory : IVehicleFactory
    {
        public string Name
        {
            get { return "Car"; }
        }

        public Vehicle Create(
            string brand,
            int year)
        {
            return new Car
            {
                Brand = brand,
                Year = year
            };
        }
    }
}
