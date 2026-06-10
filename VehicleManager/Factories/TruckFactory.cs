using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleManager.Models;

namespace VehicleManager.Factories
{
    public class TruckFactory : IVehicleFactory
    {
        public string Name
        {
            get { return "Truck"; }
        }

        public Vehicle Create(
            string brand,
            int year)
        {
            return new Truck
            {
                Brand = brand,
                Year = year
            };
        }
    }
}
