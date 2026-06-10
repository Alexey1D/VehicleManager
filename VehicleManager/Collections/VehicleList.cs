using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleManager.Models;

namespace VehicleManager.Collections
{
    /// <summary>
    /// Stores vehicles.
    /// </summary>
    public class VehicleList
    {
        private List<Vehicle> vehicles =
            new List<Vehicle>();

        public void Add(Vehicle vehicle)
        {
            vehicles.Add(vehicle);
        }

        public void Remove(Vehicle vehicle)
        {
            vehicles.Remove(vehicle);
        }

        public List<Vehicle> GetAll()
        {
            return vehicles;
        }

        public void SetAll(
            List<Vehicle> newVehicles)
        {
            vehicles = newVehicles;
        }
    }
}