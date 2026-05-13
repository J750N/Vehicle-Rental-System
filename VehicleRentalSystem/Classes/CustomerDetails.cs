using System;
using System.IO;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleRentalSystem.Loyalty;

namespace VehicleRentalSystem.Classes
{
    public class CustomerDetails
    {

        /* Topics Covered in this file:
         Encapsulation: 
         - all customer information data are stored in private field so nothing can be changed directly from an outside class
         - public properties are the only way it can update and read values

         Constructions:
         - the default constructor are used when loading from binary file 
         - the main constructor is used when creating a new customer with known details

         Binary Serialization:
         - SaveBinary() and LoadBinary() handle the writing/reading the object into the binary dat.file in a fixed order.
         - this keeps the file size small compared to JSON and is harder to edit the file as it not text-written

         Robustness
         - Used ?? (null-coalescing operator) when saving strings so the null values cannot break the binary writer and reader
         - Loyalty Tier is always recalculated after loading or updating rental count
        
         Polymorphism + Inheritance
         - Loyalty Tier is an abstract/base type - BronzeTier + SilverTier + GoldTier = are child classes
         - updateLoyaltyTier() decides which child classes to used based on the vehicleRentedCount
            
        */




        // private fields  - actual data is stored here and hidden from outside classes
        private string _username; 
        private string _password;
        private string _firstName;
        private string _lastName;
        private int _vehiclesRentedCount;
        private LoyaltyTier _tier; //using the loyaltytier class


        //default constructor
        //for json to read
        public CustomerDetails() 
        {
            _username = "";
            _password = "";
            _firstName = "";
            _lastName = "";
            _vehiclesRentedCount = 0;
            updateLoyaltyTier(); //sets default tier when object is created
        }


        //main constructor
        //--used when deserialising or when blank object is needed before values are filled in 
        public CustomerDetails(string username, string password, string firstName, string lastName, int vehiclesRentedCount)
        {
            _username = username;
            _password = password;
            _firstName = firstName;
            _lastName = lastName;
            _vehiclesRentedCount = vehiclesRentedCount;
            updateLoyaltyTier(); //sets the default tier (bronze) when the customer account is created
        }

        //feedback from lecturer; binary saving / loading
        //binary saving:
        //writes the customer data into binary fuile in the order
        public void SaveBinary(BinaryWriter bw)
        {
            //writes all text field 
            bw.Write(_username ?? "");
            bw.Write(_password ?? "");
            bw.Write(_firstName ?? "");
            bw.Write(_lastName ?? "");
            //writes the number of completed rentals
            bw.Write(_vehiclesRentedCount); //numeric field - total number of completed rentals
        }
        //reads the customer data back in the same order as it was written/saved as
        public void LoadBinary(BinaryReader br)
        {
            _username = br.ReadString();
            _password = br.ReadString();
            _firstName = br.ReadString();
            _lastName = br.ReadString();
            _vehiclesRentedCount = br.ReadInt32();

            //tier is calculated based on vehicleRentalCount
            updateLoyaltyTier();
        }

        //public properties - controlled access to the private field (encapsulation)

        //property for username
        public string username 
        {
            get { return _username; }
            set { _username = value; }
        }


        //property for password
        public string password 
        { 
            get { return _password; }
            set { _password = value; }
        }

        //property for firstName
        public string firstName 
        { 
            get { return _firstName; }
            set { _firstName = value; }

        }

        //property for lastName
        public string lastName 
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        //property for vehiclesRentedCount
        public int vehiclesRentedCount
        {
            get { return _vehiclesRentedCount; }
            set { 
                _vehiclesRentedCount = value;
                updateLoyaltyTier(); //refreshes and update the loyalty tier - whenever the count changes
                }
        }

        //property for loyaltyTier
        //exposes the loyaty tier object but read-only
        //so other part of the system can access it 
        //can access discount rules or tier name if needed
        public LoyaltyTier Tier 
        {
            get { return _tier; }
        }

        public string loyaltyTier //used for showing loyalty tier name to admin/customers
        {
            get { return _tier.TierName; }
        }

        //method

        //loyalty system method - uses the child classes to pick which tier each customers get.
        //if the rental vehicle account accumalates to each of these conditions the tier changes.
        public void updateLoyaltyTier() 
        {
            //gold = 10 or more rentals
            if (_vehiclesRentedCount >= 10) 
            {
                _tier = new GoldTier();
            }
            //silver = 5-9 rentals

            else if (_vehiclesRentedCount >= 5)
            {
                _tier = new SilverTier();
            }
            //bronze = below 5 rentals
            else
            {
                _tier = new BronzeTier(); 
            }
        }
    }
}
