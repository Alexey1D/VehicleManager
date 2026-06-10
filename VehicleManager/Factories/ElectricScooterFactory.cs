using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleManager.Models;

namespace VehicleManager.Factories
{
    /// <summary>
    /// Creates electric scooter objects.
    /// </summary>
    public class ElectricScooterFactory : IVehicleFactory
    {
        public string Name
        {
            get { return "Electric Scooter"; }
        }

        public Vehicle Create(
            string brand,
            int year)
        {
            return new ElectricScooter
            {
                Brand = brand,
                Year = year
            };
        }
    }
}
