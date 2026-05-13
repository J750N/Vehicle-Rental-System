using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using VehicleRentalSystem.Classes;
using System.Diagnostics;
using VehicleRentalSystem.Menus;

namespace VehicleRentalSystem.Data
{


    /* Topics Covered in this file:
         Collection + LINQ: 
         - All reservations is stored as a List<ReservationDetails> 
         - Method such as getCustomerReservation(), getCarReservation(), CountActiveRes()
           use LINQ to filter and count reservations

         Binary Serialization:
         - SaveBinary() and LoadBinary() handle the writing/reading all reservations to a binary .dat file in a fixed order.
         - this keeps the file size small compared to JSON and is harder to edit the file as it not text-written
         - This was added after recieving feedback from tutor, to replace using JSON to Binary - more file compact + less readable

         Robustness + Error handelling
         - Directory.CreateDirectory(): makes sure that there is a folder that exists before reading/writing
         - Try / Catch / finally block: used to wrap the File IO so it stops the system from crashing and shows the error in a message output + system creates a new reservation list
         - Used ?? (null-coalescing operator) and defaults when no file is found

         Rules:
         - alreadyReserved(): checks for overlapping dates for the same car while the reservations is active
         - endReservation(): marks the reservation as inactive instead of deleting it from the data - so it doesn't break or corrupt existing data linked with this reservation


         Parallel + Performance Testing:
         - PerformanceTestReservations() - creates a large list full of dummy reservations and compares:
            - normal Count() on the list vs
            - As.Parallel().Count()
         - The test shows that that, the normal foreach is alot faster than parallel because its a small helper - main code uses foreach
         - parallel code is kept only for demostration and to show in my presentation
*/


    public class ReservationData
    {
        public List<ReservationDetails> reservations = new List<ReservationDetails>();
        string folder = "vrsData"; //is used to store data file inside of the folder,



/*        //feedback (moved to binary)
        //old filePath - will comment it all out if not needed (but kept in to show my old file saving way
        //string jsonFilePath = "vrsData\\reservationData.json"; // file path to store the reservation data in json - kept in to show in presentation for progression*/
       
        //feedback from sir - to use binary as it more secure & file size is smaller
        string binaryFilePath = "vrsData\\reservationData.dat"; //file path to store reservation data in binary;

        public void LoadDataBinary()
        {
            FileStream file = null;
            BinaryReader br = null;

            try
            {
                Directory.CreateDirectory(folder);

/*
                //if (!File.Exists(binaryFilePath)) //if theres no binary file it prints out error and creates a new binary list; so the system doesnt get more error.
                //{
                //    Console.WriteLine("Reservation file does not exist: " + binaryFilePath);
                //    reservations = new List<ReservationDetails>(); //starts an empty list so the program doesnt 
                //    return; // returns back to the start so it doesnt crash the program
                //}*/


                if (File.Exists(binaryFilePath)) //if binary file exist
                {
                    file = File.Open(binaryFilePath, FileMode.Open); //opens the file from binary file path
                    br = new BinaryReader(file);
                    int countData = br.ReadInt32(); // is used to count how many reservations stored in the data
                    reservations = new List<ReservationDetails>(); //starts an empty list so the program doesnt 

                    for (int i = 0; i < countData; i++)
                    {
                        var res = new ReservationDetails();
                        res.LoadBinary(br); //reads one reservation from the file in the same order as it was saved
                        reservations.Add(res); //adds the reservation to the reservations object
                    }
                    return; //doesnt need to look at json file if file does exist
                }

/*
                //removed cuz of feedback 26/11
                //converts json old file to the dat file if no binary exists
                if (File.Exists(jsonFilePath))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{binaryFilePath} was not found. Importing from json file");
                    Console.ResetColor();

                    string json = File.ReadAllText(jsonFilePath);
                    var loadJson = JsonSerializer.Deserialize<List<ReservationDetails>>(json); //loadjson - lets me convert into value type to json and then i can deserialize to break them down into the list of my values i have provided; 
                    reservations = loadJson ?? new List<ReservationDetails>();

                    SaveDataBinary();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Reservation data converted to binary file.");
                    Console.ResetColor();

                    return;
                }*/

                //if non data was found starts with empty list
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No reservation data file found. Creating an empty reservation list");
                Console.ResetColor();
                reservations = new List<ReservationDetails>();


            }
            catch (Exception ex) { Console.WriteLine("Error Loading Reservations (binary): " + ex.Message); reservations = new List<ReservationDetails>(); } // debug error: catches the error and prints it. -- also creates a new list so the system can work again
            finally
            {
                if (br != null) br.Close(); // after files has been read through it closes the file reader
                if (file != null) file.Close();
            }

        }
        public void SaveDataBinary()
        {
            FileStream file = null;
            BinaryWriter bw = null;

            try
            {
                Directory.CreateDirectory(folder);
                file = File.Open(binaryFilePath, FileMode.Create); //overwrites the file from binary file path

                bw = new BinaryWriter(file); //writing data (not reading data)
                bw.Write(reservations.Count);
                foreach (var res in reservations) { res.SaveBinary(bw); } //each reservations inside of the lists saved.
            }
            catch (Exception ex)
            {
                // debug error: catches the error and prints it
                Console.WriteLine("Error Saving Reservations (binary): " + ex.Message);
            }
            finally
            {
                if (bw != null) bw.Close();
                if (file != null) file.Close();
            }
        }


        #region json old file code
        //loads data from json file
        //public void loadData()
        //{
        //    StreamReader sr = null; //file reader - learnt it in robustness week 006 of module
        //    try
        //    {
        //        Directory.CreateDirectory(folder);


        //        if (File.Exists(jsonFilePath) == false)
        //        {
        //            Console.WriteLine($"File does not exist:" + jsonFilePath); // error messaging telling user the file does not exist.
        //            reservations = new List<ReservationDetails>(); //starts an empty list so the program doesnt 
        //            return; // returns back to the start so it doesnt crash the program
        //        }
        //        sr = new StreamReader(jsonFilePath); // opens up the file from the file path
        //        string json = sr.ReadToEnd(); // reads all the characters from the start to the end
        //        if (string.IsNullOrEmpty(json))
        //        {
        //            reservations = new List<ReservationDetails>(); //starts an empty list so the program doesnt 
        //            return; // returns back to the start so it doesnt crash the program
        //        }

        //        var loadJson = JsonSerializer.Deserialize<List<ReservationDetails>>(json); //loadjson - lets me convert into value type to json and then i can deserialize to break them down into the list of my values i have provided; 
        //        if (loadJson != null)
        //        {
        //            reservations = loadJson; //if not null loads the reservations from the data already existing
        //        }
        //        else
        //        {
        //            reservations = new List<ReservationDetails>(); //creates a new list if no data is found

        //        }
        //    }
        //    catch (Exception ex) { Console.WriteLine("Error Loading Reservations: " + ex.Message); reservations = new List<ReservationDetails>(); } // debug error: catches the error and prints it.
        //    finally
        //    {
        //        if (sr != null)
        //        {
        //            sr.Close();
        //        } // after files has been read through it closes the file reader
        //    }
        //}

        //public void saveData()
        //{
        //    StreamWriter sw = null; //writes the file 
        //    try
        //    {
        //        Directory.CreateDirectory(folder); //creates folder incase doesnt exist so it doesnt crash the program
        //        var enableJsonOptions = new JsonSerializerOptions();
        //        enableJsonOptions.WriteIndented = true; // this enables the auto indent so it saves and makes data easible viewer instead of having it all on one line
        //        string json = JsonSerializer.Serialize(reservations, enableJsonOptions);

        //        sw = new StreamWriter(jsonFilePath, false); //opens the file up -- false makes it overwrite data
        //        sw.Write(json); // uses steamwriter to right the json text into the file
        //    }
        //    catch (Exception ex)
        //    {
        //        // debug error: catches the error and prints it
        //        Console.WriteLine("Error Saving Reservations: " + ex.Message);
        //    }
        //    finally
        //    {
        //        if (sw != null)
        //        {
        //            sw.Close();
        //        } // after files has been read through it closes the file writer
        //        //Console.WriteLine("Data has been sucessesfully saved"); - // used for debugging
        //    }
        //}
        #endregion
        //creates a new reservation id 
        private int generateReservationID() // generates unique id for the cars;
        {

            int ID = 0; //placeholder id
            foreach (var res in reservations) //loops through each reservation inside of the reservation object
            {
                if (res.reservationID > ID) ID = res.reservationID; //assigns a number id to each reservation;

            }
            return ID + 1; //returns a unique id for reservation
        }


  /*      //is used to check if car is already being reserved by checking the given date time
        //
        //old version
        //public bool alreadyReserved(int carID, DateTime start, DateTime end)
        //{
        //    foreach (var res in reservations)
        //    {
        //        if (res.carID != carID) continue;
        //        if (!res.isActive) continue;

        //        if (start <= res.endDate && res.startDate <= end)
        //        {
        //            return true; // returns true - if start is same as or earlier than end date - vice versa
        //        }
        //    }
        //    return false;
        //}*/
        public bool alreadyReserved(int carID, DateTime start, DateTime end)
        {

/*            //old parallel version from testing: normal version is faster
            return reservations.AsParallel().Any(res => res.carID == carID && res.isActive && start <= res.endDate && res.startDate <= end);
            // it must be the same car and the reservation must still be active - does a date overlap check.
            //it returns true as soon as it finds a match.*/

            foreach (var res in reservations) //checks to the new reservations overlaps any exisiting active reservations for the same car - so it cant be double booked.
                //returns false if theres no overlap - returns true if it found an overlap
            {
                if (res.carID != carID) continue;
                if (!res.isActive) continue;
                if (start <= res.endDate && res.startDate <= end) return true;
            }
            return false;
        }
        public ReservationDetails addReservation(
            int carID,
            string username,
            DateTime start,
            DateTime end,
            decimal dailyRateAtBooking,
            decimal totalCost
        )
        {
            int newID = generateReservationID();

            var res = new ReservationDetails(newID, carID, username, start, end, dailyRateAtBooking, totalCost);
            reservations.Add(res); //adds the reversation with the new ID
/*            //json
            //saveData(); // runs this function after it adding all the new reservation
            //removed because of feedback-26/11
            //SaveDataBinary();*/
            return res;

        }
        
        //gets all the active reservation for the customer
        public List<ReservationDetails> getCustomerReservation(string username)
        {

            /*            //changed it because of the feedback given for 26/11
                        //List<ReservationDetails> list = new List<ReservationDetails>(); // add it into a list object class
                        //foreach (var res in reservations) //searches through the object for each reservation inside of the object class
                        //{
                        //    if (res.username == username && res.isActive)
                        //    {
                        //        list.Add(res);
                        //    }
                        //}
                        //return list;*/


            #region after testing 
            //the filter runs in parallel to be more efficent if theres a lot reservations 
            //return reservations.AsParallel().Where(res => res.username == username && res.isActive).ToList();
            
            //after testing without as parallel was faster for this tiny helper than above
            return reservations.Where(res => res.username == username && res.isActive).ToList(); // filter only active reservation for this user

            #endregion
        }

        //gets all the active reservation for the car
        public List<ReservationDetails> getCarReservation(int carID)
        {
            /*            changed because of the feedback //List<ReservationDetails> list = new List<ReservationDetails>(); // add it into a list object class
                        //foreach (var res in reservations) //searches through the object for each reservation inside of the object class
                        //{
                        //    if (res.carID == carID && res.isActive)
                        //    {
                        //        list.Add(res);
                        //    }
                        //}
                        //return list;*/


            #region after testing 

            //filters by car ID
            //return reservations.AsParallel().Where(res => res.carID == carID && res.isActive).ToList();

            //after testing without as parallel was faster for this tiny helper than above
            return reservations.Where(res => res.carID == carID && res.isActive).ToList();

            #endregion
        }

        public bool endReservation(int reservationID) // this is used to mark the reservation as returned or cancelled 
        {
            foreach (var res in reservations) //searches through the object for each reservation inside of the object class
            {
                if (res.reservationID == reservationID && res.isActive)
                {
                    res.isActive = false; //marks it as finished - doesnt delete from history
                    //saveData();
                    //SaveDataBinary();
                    return true;
                }
            }
            return false;

        }

        //counts how many active reseveration for the current logged in user has.
        //used for the MaxActiveReservation loyalty rule
        public int CountActiveRes(string username)
        {
            /* //int count = 0;//placeholder

              //foreach (var res in reservations) //searches each reservations inside of the reservations object date
              //{
              //    if (res.username == username && res.isActive) //see if the res username matches with username and the vehicle is currently being rented or will be rented
              //    {
              //        count++;
              //    }
              //}
              //return count;*/


            #region after testing 

            //gets all the active reservations
            //return reservations.AsParallel().Count(res => res.username == username && res.isActive);

            //after testing without as parallel was faster for this tiny helper than above
            return reservations.Count(res => res.username == username && res.isActive);

            #endregion

        }



        #region test performance (reservation search parallel - vs normal )
        //Used to test performance of application: -- feedback from tutor during his 2/12/2025 online lecture

        //this runs a Performance test for searching for reservations  - feedback from tutor during his 02/12/2025 online lecture
        //ONLY FOR TESTING 
        public void PerformanceTestReservations()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine();
            Console.WriteLine("Admin Performance Test - Reservations Searching");
            Console.WriteLine("-----------------------------------------------");
            Console.ResetColor();

            //back up of the real reservations list - so nothing breaks in the system
            List<ReservationDetails> realReservations = reservations.ToList(); //this makes a copy of the current reservations list
            int realReservationsCount = realReservations.Count;
            //creates a dummy data for testing purposes

            //gets/adds the real reservations first so it uses the real reservations as part of the Performance testing
            //creates dummy list for testing
            List<ReservationDetails> dummyReservations = new List<ReservationDetails>();
            dummyReservations.AddRange(realReservations);


            int totalTargetReservations = 1000000; //testing with 1000000 reservations 
            int nextID = realReservations.Count > 0 ? realReservations.Max(res => res.reservationID) + 1 : 1; // if theres existing reservations - takes the max id (highest) add 1 onto it
            //if theres no reservation it starts at 1
            string userTest = "UserTest"; //this is used to search in the test; only for testing

            for (int i = dummyReservations.Count; i < totalTargetReservations; ++i)
            {
                //dummy test - dummy dates and cost just for performance testing

                DateTime start = DateTime.Today.AddDays(i % 30); //start day cycle - today day + 1 day -> today day + 2 day- loops till 30 day
                //is use to cycle the start date so they stay in the 30 day range. - by taking the index loop value and dividing it by 30 and uses the remainder.
                DateTime end = start.AddDays(3); //sets end date
                decimal dailyRate = 30m; //daily rate test valuee
                decimal total = dailyRate * (decimal)(end - start).TotalDays; //calculation to get the total days

                string username = (i % 5 == 0) ? userTest : $"userDummy{i}";
                int carId = (i % 50) + 1;

                var res = new ReservationDetails(
                    nextID++,
                    carId,
                    username,
                    start,
                    end,
                    dailyRate,
                    total
                    );

                dummyReservations.Add(res);
            }


            //uses dummy list for testing
            reservations = dummyReservations;

            int totalReservations = reservations.Count();
            int dummyReservationsAdded = totalReservations - realReservationsCount; //this gets the number of added dummy cars added

            //this will run the same query multiple times to see the difference
            int run = 100;

            //does the test with no parrarel just normal
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < run; i++)
            {
                int normalResCount = reservations.Count(res => res.username == userTest && res.isActive);
            }

            sw.Stop();
            double normalMS = sw.Elapsed.TotalMilliseconds;

            //testing with Parellel Foreach
            sw.Restart(); //restarts the stop watch
            for (int i = 0; i < run; i++)
            {
                int parallelResCount = reservations.AsParallel().Count(res => res.username == userTest && res.isActive);
            }
            sw.Stop();

            double parallelMS = sw.Elapsed.TotalMilliseconds;

            reservations = realReservations; //gets the real reservations list so the system works back to normal


            StringBuilder sb = new StringBuilder(); // is used to build up string instead of doing loads of seperate strings

            sb.AppendLine();
            sb.AppendLine("Performance Test Result (Reservations Search Parallel)");
            sb.AppendLine("---------------------------------------------");
            sb.AppendLine();
            sb.AppendLine($"Total reservations loaded from the customer data list: {realReservationsCount}");
            sb.AppendLine($"Total DUMMY reservations added in the test: {dummyReservationsAdded}");
            sb.AppendLine($"Total reservations used in the test: {totalReservations}");
            sb.AppendLine($"Iterations per test: {run}");
            sb.AppendLine();
            sb.AppendLine($"Without Parallel Execution (count on list): {normalMS:F3} ms");
            sb.AppendLine($"With Parallel (uses Parallel.ForEach): {parallelMS:F3} ms");
            sb.AppendLine();
            sb.AppendLine(" - Only used dummy data: this data is not being saved inside of the system");


            //i tested the normal for each and parallel for each
            //the normal for each was alot faster to count than the AsParallel().Count as it a small tiny helper with small data
            //so i swapped it out back to normal for each for better performance


            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(sb.ToString()); //prints the full report 
            Console.ResetColor();

            ConsoleViews.Continue();
            #endregion
        }
    }
}
