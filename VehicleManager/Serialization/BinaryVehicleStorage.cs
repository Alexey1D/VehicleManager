using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

using VehicleManager.Models;

namespace VehicleManager.Serialization
{
    /// <summary>
    /// Saves and loads vehicle collections.
    /// </summary>
    public class BinaryVehicleStorage
    {
        public void Save(string fileName,List<Vehicle> vehicles)
        {
            BinaryFormatter formatter = new BinaryFormatter();

            using (FileStream stream = new FileStream(fileName,FileMode.Create))
            {
                formatter.Serialize(stream,vehicles);
            }
        }

        public List<Vehicle> Load(string fileName)
        {
            BinaryFormatter formatter = new BinaryFormatter();

            using (FileStream stream = new FileStream(fileName,FileMode.Open))
            {
                return
                    (List<Vehicle>)
                    formatter.Deserialize(stream);
            }
        }
    }
}