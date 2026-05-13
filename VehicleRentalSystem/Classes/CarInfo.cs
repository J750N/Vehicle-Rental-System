using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleRentalSystem.Classes
{
    public class CarInfo
    {
        //stores vehicle information


        /* Topics Covered in this file:
         Encapsulation: 
         - all car information data are stored in private field so nothing can be changed directly from an outside class
         - public properties are the only way it can update and read values

         Constructions:
         - the empty constructor are used when loading from binary file 
         - the main constructor are used when adding a new car

         Binary Serialization:
         - SaveBinary() and LoadBinary() handle the writing/reading the object into the binary dat.file in a fixed order.
         - this keeps the file size small compared to JSON and is harder to edit the file as it not text-written

         Robustness
         - Used ?? (null-coalescing operator) when saving strings so the null values cannot break the binary writer and reader
        */



        //sets these to private field so they're hidden 
        //stores the actual data internally
        private int _carID; // unique id for car (private class - only this field can set the id)
        private string _make;
        private string _model;
        private string _colour;
        private string _registrationPlate;
        private int _yearOfManufacture;
        private decimal _dailyRate;
        private string _requiredTier; // this sets the required tier for the car
        private bool _isVehicleRented;

        //constructors 

        public CarInfo() { } // placeholder - needed for binary loading


        //main constructor - used for adding new car to the system
        public CarInfo(
            int carID, 
            string make, 
            string model, 
            string colour, 
            string registrationPlate, 
            int yearOfManufacture,
            decimal dailyRate,
            bool isVehicleRented, 
            string requiredTier = "Bronze" //assign a bronze tier as a the default tier
            )
        {
            //stores all the value inside the private field.
            _carID = carID;
            _make = make;
            _model = model;
            _colour = colour;
            _registrationPlate = registrationPlate;
            _yearOfManufacture = yearOfManufacture;
            _dailyRate = dailyRate;
            _requiredTier = requiredTier;
            _isVehicleRented = isVehicleRented;

        }


        //feedback for tutor - binary saving/loading
        //writes car data into binary file in this order
        public void SaveBinary(BinaryWriter bw)
        {
            bw.Write(carID);
            bw.Write(make ?? "");
            bw.Write(model ?? "");
            bw.Write(colour ?? "");
            bw.Write(registrationPlate ?? "");
            bw.Write(yearOfManufacture);
            bw.Write(requiredTier ?? "Bronze");
            bw.Write(dailyRate);
            bw.Write(isVehicleRented);

        }

        //loads the binary in this order
        public void LoadBinary(BinaryReader br)
        {
            carID = br.ReadInt32();
            make = br.ReadString();
            model = br.ReadString();
            colour = br.ReadString();
            registrationPlate = br.ReadString();
            yearOfManufacture = br.ReadInt32();
            requiredTier = br.ReadString();
            dailyRate = br.ReadDecimal();
            isVehicleRented = br.ReadBoolean();
        }


        //public properties -- feeds information to the private fields
        //encapsulation
        public int carID // property for carID
        {
            //reads carID = return the private field
            get { return _carID; }
            //- someone set carID = update the private field
            set { _carID = value; }
        }
        public string make // property for make
        {
            get { return _make; }
            set { _make = value; }
        }
        public string model // property for model
        {
            get { return _model; }
            set { _model = value; }
        }

        public string colour // property for colour
        {
            get { return _colour; }
            set { _colour = value; }
        }
        public string registrationPlate //property for registerationPlate
        {
            get { return _registrationPlate; }
            set { _registrationPlate = value; }
        }

        public int yearOfManufacture //property for yearOfManufacture
        {
            get { return _yearOfManufacture; }
            set { _yearOfManufacture = value; }
        }

        public decimal dailyRate
        {
            get { return _dailyRate; }
            set { _dailyRate = value; }
        }

        public string requiredTier
        {
            get { return _requiredTier; }
            set { _requiredTier = value; }
        }

        public bool isVehicleRented //property for isVehicleRented
        {
            get { return _isVehicleRented; }
            set { _isVehicleRented = value; }
        }
    }
}
