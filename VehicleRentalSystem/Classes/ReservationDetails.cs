using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleRentalSystem.Classes
{
    public class ReservationDetails
    {
        /* Topics Covered in this file:
         Encapsulation: 
         - each reservation is shown as one object containing its id, customer, car, date and daily rate
         - Auto-Properties are used so that data can be read and updated safely without showing the internal logic

            -Example of encapsulation using Auto Properties:
                - public int reservationID { get; set; } 
                - public string username { get; set; } 
                - public DateTime startDate { get; set; }
                  
         Binary Serialization:
         - SaveBinary() and LoadBinary() handle the writing/reading the object into the binary dat.file in a fixed order.
         - this keeps the file size small compared to JSON and is harder to edit the file as it not text-written
         - Dates are written using DateTime.ToBinary() to avoid any formatting issues and keeps the file size small as it stored in binary

         Robustness:
         - Used ?? (null-coalescing operator) when saving strings so the null values cannot break the binary writer and reader
         - Dates stored as long ticks (DateTime.ToBinary()) to avoid formating issues and fixes any parsing errors
         - isActive is used to set the car booking as returned/cancelled without deleting it from binary data 

         Data Integrity:
         - dailyRateAtBooking + totalCost are written with the reservations (when booking) so if rate price changes it does not affect the old bookings
         - keeps the old daily rate price from the new changed rate price seperately so it doesn't conflict with data + keeps it accurate
        */

        public int reservationID { get; set; } //unique id for the reservation
        public int carID { get; set; } //the id for car that is booked
        public string username { get; set; } //username of the customer

        // start date and time -> end time for reservation - used to help calculate price for rent
        public DateTime startDate { get; set; }//booking start date
        public DateTime endDate { get; set; } //booking end date

        //used to help calculate the price for booking
        public decimal dailyRateAtBooking { get; set; } // daily rent when renting
                                                        // (this locks in daily rate price used (eg "49.99") when renting
                                                        // - and if price changes (eg. "30.99") it keeps the old price change in the reservation data
        public decimal totalCost { get; set; } //final calculated rental price

        public bool isActive { get; set; } // helps to see if the car is being booked or not 


        public ReservationDetails() // default constructor (needed for loading from files)
        {
            username = ""; //placeholder - avoided null issuses when loading
            isActive = true; //default - reversation is active when created
        }

        //main constructor for creating a new reservation

        public ReservationDetails(
            int reservationID,
            int carID,
            string username,
            DateTime startDate,
            DateTime endDate,
            decimal dailyRateAtBooking,
            decimal totalCost
        )
        {
            this.reservationID = reservationID;
            this.carID = carID;
            this.username = username;
            this.startDate = startDate;
            this.endDate = endDate;
            this.dailyRateAtBooking = dailyRateAtBooking;
            this.totalCost = totalCost;
            this.isActive = true; // reservation is always active when first created
        }

        public void SaveBinary(BinaryWriter bw)// uses binary writer to save all the input data
        {
            bw.Write(reservationID);
            bw.Write(username ?? "");
            bw.Write(carID);
            bw.Write(startDate.ToBinary());
            bw.Write(endDate.ToBinary());
            bw.Write(dailyRateAtBooking);
            bw.Write(totalCost);
            bw.Write(isActive);

        }

        public void LoadBinary(BinaryReader br) //uses binary reader to load all the data from the binary file
        {
            reservationID = br.ReadInt32();
            username = br.ReadString();
            carID = br.ReadInt32();
            startDate = DateTime.FromBinary(br.ReadInt64());//converts the full dateTime(long (int64) back to orginal dateTime format 
            endDate = DateTime.FromBinary(br.ReadInt64()); //using the object dataTime to help us read from binary 
            dailyRateAtBooking = br.ReadDecimal();
            totalCost = br.ReadDecimal();
            isActive = br.ReadBoolean();
        }
    }
}
