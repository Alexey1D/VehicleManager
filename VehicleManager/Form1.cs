using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VehicleManager.Models;
using VehicleManager.Factories;
using VehicleManager.Collections;
using VehicleManager.Serialization;

namespace VehicleManager
{
    public partial class Form1 : Form
    {
        private VehicleList vehicleList = new VehicleList();

        private List<IVehicleFactory> factories = new List<IVehicleFactory>();

        private BinaryVehicleStorage storage = new BinaryVehicleStorage();
        public Form1()
        {
            InitializeComponent();

            factories.Add(new CarFactory());
            factories.Add(new TruckFactory());
            factories.Add(new BusFactory());
            factories.Add(new MotorcycleFactory());
            factories.Add(new BicycleFactory());
            factories.Add(new ElectricScooterFactory());

            comboBoxType.DataSource = factories;
            comboBoxType.DisplayMember = "Name";
        }
        /// <summary>
        /// Creates a new vehicle and adds it to the list.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            IVehicleFactory factory = (IVehicleFactory) comboBoxType.SelectedItem;

            Vehicle vehicle = factory.Create(textBoxBrand.Text, int.Parse(textBoxYear.Text));

            vehicleList.Add(vehicle);

            RefreshList();
        }
        /// <summary>
        /// Refreshes vehicle list on screen.
        /// </summary>
        private void RefreshList()
        {
            listBoxVehicles.DataSource = null;
            listBoxVehicles.DataSource =
                vehicleList.GetAll();
        }

        /// <summary>
        /// Deletes selected vehicle from the list.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Vehicle vehicle = (Vehicle) listBoxVehicles.SelectedItem;

            if (vehicle != null)
            {
                vehicleList.Remove(vehicle);

                RefreshList();
            }
        }
        /// <summary>
        /// Saves all vehicles to binary file.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            storage.Save("vehicles.dat",vehicleList.GetAll());

            MessageBox.Show("Saved");
        }
        /// <summary>
        /// Loads vehicles from binary file.
        /// </summary>
        private void btnLoad_Click(object sender, EventArgs e)
        {
            vehicleList.SetAll(storage.Load("vehicles.dat"));

            RefreshList();

            MessageBox.Show("Loaded");
        }
        /// <summary>
        /// Updates selected vehicle properties.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Vehicle vehicle =(Vehicle)listBoxVehicles.SelectedItem;

            if (vehicle == null)
            {
                return;
            }

            vehicle.Brand =textBoxBrand.Text;

            vehicle.Year = int.Parse(textBoxYear.Text);

            RefreshList();
        }
        /// <summary>
        /// Loads selected vehicle data into input fields.
        /// </summary>
        private void listBoxVehicles_SelectedIndexChanged(object sender, EventArgs e)
        {
            Vehicle vehicle =(Vehicle)
        listBoxVehicles.SelectedItem;

            if (vehicle == null)
            {
                return;
            }

            textBoxBrand.Text = vehicle.Brand;

            textBoxYear.Text = vehicle.Year.ToString();
        }
    }
}
