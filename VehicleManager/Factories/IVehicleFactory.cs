using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleManager.Models;

namespace VehicleManager.Factories
{
    /// <summary>
    /// Creates vehicle objects.
    /// </summary>
    public interface IVehicleFactory
    {
        string Name { get; }

        Vehicle Create(
            string brand,
            int year);
    }
}
