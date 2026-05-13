using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using VehicleRentalSystem.Classes;
using System.Diagnostics;
using System.Text.Json.Serialization;
using System.Threading.Tasks.Sources;
using VehicleRentalSystem.Menus;


namespace VehicleRentalSystem.Data
{

    /* Topics Covered in this file:
         Collection + LINQ: 
         - Car is stored as a List<CarInfo> - LINQ querys it (Where, Max, etc) 
         - Performance test creates a large list full of dummy cars to test the speed of the queries

         Binary Serialization:
         - SaveBinary() and LoadBinary() handle the writing/reading all cars to a binary .dat file in a fixed order.
         - this keeps the file size small compared to JSON and is harder to edit the file as it not text-written
         - This was added after recieving feedback from tutor, to replace using JSON to Binary - more file compact + less readable

         Robustness + Error handelling
         - Directory.CreateDirectory() makes sure that there is a folder that exists before reading/writing
         - Try / Catch / finally block: used to wrap the File IO so it stops the system from crashing and shows the error in a message output + system creates a new car list
         - Used ?? (null-coalescing operator) and Trim() when handelling strings (adding new car) to stop the null + empty spaces from breaking the binary writer

         Caching + Performance:
         - GetAvailableCarsCache(): cache (stores) the list of cars that arent rented which is more efficent than doing a full scan the entire car list when user opens a menu
         - refreshAvailableCarCache(): refreshes and clears the car cache so its up to date whenever car list has been changed
         - PerformanceTestAvailableCars(): (feature inspired by tutor feedback) measures the speed difference between cache vs full scanning the car list every time
*/


    public class CarData
    {   
        //collection of all cars currently loaded in-memory
        public List<CarInfo> cars = new List<CarInfo>();
        string folder = "vrsData"; //is used to store data file inside of the folder,

        //feedback (moved to binary)
        //old filePath - will comment it all out if not needed (but kept in to show my old file saving way
        //string jsonFilePath = "vrsData\\carsDetails.json"; // file path to store the car data in json - kept in to show in presentation for progression

        //feedback from sir - to use binary as it more secure & file size is smaller
        string binaryFilePath = "vrsData\\carsDetails.dat"; //file path to store cars details in binary;

        public void LoadDataBinary()
        {
            FileStream file = null;
            BinaryReader br = null;

            try
            {   //make sure the data folder exists - so the system file I/O does not crash
                Directory.CreateDirectory(folder);
                #region old binary code kept it to show progression
                //if (!File.Exists(binaryFilePath)) //if theres no binary file it prints out error and creates a new binary list; so the system doesnt get more error.
                //{
                //    Console.WriteLine("Car file does not exist: " + binaryFilePath);
                //    cars = new List<CarInfo>(); //starts an empty list so the program doesnt 
                //    return; // returns back to the start so it doesnt crash the program
                //} 
                #endregion

                if (File.Exists(binaryFilePath)) //if binary file exisi
                {

                    file = File.Open(binaryFilePath, FileMode.Open); //opens the file from binary file path
                    br = new BinaryReader(file);

                    //the first value is the number of cars stored
                    int countData = br.ReadInt32(); // is used to count how many cars stored in the data
                    cars = new List<CarInfo>();

                    for (int i = 0; i < countData; i++) //loads each car using CarInfo.LoadBinary()
                    {
                        var car = new CarInfo();
                        car.LoadBinary(br); //reads one car from the file
                        cars.Add(car); //adds the car to the cars

                    }
                    //clears the cache for available cars whenever the fresh cars loads
                    //this refreshes the up-to-date cars cache
                        _availableCarsCache = null;
                        return;
                }


                //added this so it converts the old json file to the new dat file
                #region old code to convert json -> binary data - one time use code
                /*                if (File.Exists(jsonFilePath))
                                {
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine($"{binaryFilePath} was not found. Importing from json file");
                                    Console.ResetColor();

                                    string json = File.ReadAllText(jsonFilePath);
                                    var loadJson = JsonSerializer.Deserialize<List<CarInfo>>(json); //loadjson - lets me convert into value type to json and then i can deserialize to break them down into the list of my values i have provided; 
                                    cars = loadJson ?? new List<CarInfo>();

                                    Parallel.ForEach(cars, car =>
                                    {
                                        if (string.IsNullOrWhiteSpace(car.requiredTier))
                                        {   //adds the default tier "bronze" if theres any missing or empty tier data for customer
                                            car.requiredTier = "Bronze";
                                        }
                                    });

                                    SaveDataBinary();

                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Console.WriteLine("customers data converted to binary file.");
                                    Console.ResetColor();

                                    return;
                                }*/
                #endregion

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{binaryFilePath} was not found. Creating an empty car list");
                Console.ResetColor();
                cars = new List<CarInfo>();
            }
            catch (Exception ex) 
            {
                // robustness + debug error: catches the error and prints it. -- also creates a new list so the system can work again
                Console.WriteLine("Error Loading Cars (binary): " + ex.Message); 
                cars = new List<CarInfo>(); 
            } 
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
                bw.Write(cars.Count);
                foreach (var car in cars) { car.SaveBinary(bw); }
            }
            catch (Exception ex)
            {
                // debug error: catches the error and prints it
                Console.WriteLine("Error Saving Cars (binary): " + ex.Message);
            }
            finally
            {
                if (bw != null) bw.Close();
                if (file != null) file.Close();
            }
        }

        #region old json code (moved to binary saving from teachers feedback)
        //public void carLoadData()
        //{
        //    StreamReader sr = null; //file reader - learnt it in robustness week 006 of module
        //    try
        //    {
        //        Directory.CreateDirectory(folder);

        //        if (File.Exists(jsonFilePath) == false)
        //        {
        //            Console.WriteLine($"File does not exist:" + jsonFilePath); // error messaging telling user the file does not exist.
        //            cars = new List<CarInfo>(); //starts an empty list so the program doesnt 
        //            return; // returns back to the start so it doesnt crash the program
        //        }

        //        sr = new StreamReader(jsonFilePath); // opens up the file from the file path
        //        string json = sr.ReadToEnd(); // reads all the characters from the start to the end
        //        if (string.IsNullOrEmpty(json))
        //        {
        //            cars = new List<CarInfo>(); //starts an empty list so the program doesnt crash
        //            return; // returns back to the start so it doesnt crash the program
        //        }
        //        List<CarInfo> loadJson = JsonSerializer.Deserialize<List<CarInfo>>(json); //loadjson - lets me convert into value type to json and then i can deserialize to break them down into the list of my values i have provided; 
        //        if (loadJson != null)
        //        {
        //            cars = loadJson; //if not null loads the cars from the data already existing

        //            foreach (var car in cars)
        //            {
        //                if (string.IsNullOrWhiteSpace(car.requiredTier))
        //                {
        //                    car.requiredTier = "Bronze"; // default tier if it missing from the database
        //                }
        //            }
        //        }
        //        else
        //        {
        //            cars = new List<CarInfo>(); //creates a new list if no data is found

        //        }

        //    }
        //    catch (Exception ex) { Console.WriteLine("Error Loading Cars: " + ex.Message); } // debug error: catches the error and prints it.
        //    finally
        //    {
        //        if (sr != null)
        //        {
        //            sr.Close();
        //        } // after files has been read through it closes
        //    }
        //}
        //public void SaveData()
        //{

        //    StreamWriter sw = null; //writes the file 
        //    try
        //    {
        //        Directory.CreateDirectory(folder); //creates folder incase doesnt exist so it doesnt crash the program
        //        var enableJsonOptions = new JsonSerializerOptions();
        //        enableJsonOptions.WriteIndented = true; // this enables the auto indent so it saves and makes data easible viewed instead of having it all on one line
        //        string json = JsonSerializer.Serialize(cars, enableJsonOptions);

        //        sw = new StreamWriter(jsonFilePath, false); //opens the file up -- false makes it overwrite data
        //        sw.Write(json); // uses steamwriter to right the json text into the file

        //        //Console.WriteLine("Cars Data Saved" + filepath); //debug
        //    }
        //    catch (Exception ex)
        //    {
        //        // debug error: catches the error and prints it
        //        Console.WriteLine("Error Saving Cars: " + ex.Message);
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

        //add new car (admin)
        public CarInfo addVehicle(string make, string model, string colour, string registrationPlate, int yearOfManufacture, decimal dailyRate,string requiredTier)
        {
            string mk = (make ?? "").Trim();
            string mdl = (model ?? "").Trim();
            string clr = (colour ?? "").Trim();
            string numberplate = (registrationPlate ?? "").Trim().ToUpper(); // to upper to make it all capital to make it more realistic.


            //basic validation - makes sure all the field have values
            if (mk == "" || mdl == "" || clr == "" || numberplate == "" || yearOfManufacture <= 0 || dailyRate <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Vehicles Details are invalid. Please try again.");
                Console.ResetColor();
                return null;
            }

            //makes sure each registration plate is unique - validation

            bool regExists = cars.Any(c => string.Equals((c.registrationPlate ?? "").Trim(),numberplate, StringComparison.OrdinalIgnoreCase));

            if (regExists)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Error: This registration plate already exists:");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine($"({numberplate})");
                Console.ResetColor();
                return null;

            }


            foreach (CarInfo regExisting in cars)
            {
                if (regExisting.registrationPlate == numberplate)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Registration already exists");
                    Console.ResetColor();
                    return null;
                }
            }

            //validate the require loyalty tier
            string tier = (requiredTier ?? "Bronze").Trim(); //this the default value - incase admin mistypes the tier name it will default back to this tier "Bronze"
            //map input to the proper tier name - ignore cases and anything always fall back to "bronze" incase any mistyped tier name
            tier = tier.Equals("silver", StringComparison.OrdinalIgnoreCase) ? "Silver" : //uses equal method to compare both strings and ignore the orignal string that was inputted and assigns it to proper one - 'silver' To 'Silver'
                   tier.Equals("gold", StringComparison.OrdinalIgnoreCase) ? "Gold" :
                   "Bronze"; //default is Bronze - so anything that isnt silver/gold Silver/Gold - goes back to "Bronze"

            int newID = generateCarID(); //uses function to generate a new car id for each car

            //uses the constructor to 
            CarInfo car = new CarInfo(

                newID, //id of the car
                mk, //make of vehicle
                mdl, //model of vehicle
                clr, //colour of vehicle
                numberplate, // registeration plate
                yearOfManufacture, //year
                dailyRate, // daily rental 
                false, // is a new car - so we set it to fault automatically (isVehicleRented)
                tier // required loyalty tier for this car.
            );


            //adds the new car to the memory list
            cars.Add(car); //adds it to the list

/* feedback change
            //old json save
            //SaveData(); // saves it to the file


            //remove because of feedback -from sir -so all data will be saved when application is closed
            //SaveDataBinary();*/

            //clears cache after car list has changed
            refreshAvailableCarCache();// rebuilds the car list with the new vehicle addded - next time it gets called.

            return car;
        }

        private int generateCarID() // generates unique id for the cars;
        {
            int ID = 0; //placeholder id
            foreach (CarInfo car in cars) //loops through each car inside of the cars object
            {
                if (car.carID > ID) ID = car.carID; //assigns a number id to each car;

            }
            return ID + 1; //returns a unique id for car
        }


        #region test performance
        //Used to test performance of application: -- feedback from tutor during his 2/12/2025 online lecture

        //uses cache for available cars - because customer/admin menu often use the list of cars that are not rented
        //before we didnt use cache - this means that the menu opens up and it scans the whole car list again
        //using cache, allows us to use last result instead of scanning the whole list even if nothing has changed.
        private List<CarInfo> _availableCarsCache;
        private DateTime _availableCarsCacheTime;
        private readonly TimeSpan _availableCarsCacheDuration = TimeSpan.FromSeconds(1); //makes sure the cache is still fresh and less than 1 second


        //gets the list of available cars instead of recalculating from the list - by using cache, if the cache still fresh and less than 1 second
        public List<CarInfo> GetAvailableCarsCache()
        {
            //is used to check if the cache already exists and is fresh still.
            if (_availableCarsCache != null && (DateTime.Now - _availableCarsCacheTime) < _availableCarsCacheDuration)
            {
                return _availableCarsCache; //returns cache
            } 


            //refreshes - if theres no cache or is old - system rebuilds the cache from the mains car list.
            _availableCarsCache = cars.Where(car => !car.isVehicleRented).ToList();
            _availableCarsCacheTime = DateTime.Now;
            return _availableCarsCache;
        }

        public void refreshAvailableCarCache()
        {
            _availableCarsCache = null; // when anything gets updated in the car list - example new car added, reservations added or cancelled, or car has been returned
            //is used to refresh from when the menu is loaded back up again - to rebuild the cache.
        }

        //this runs a Performance test for available cars - feedback from tutor during his 02/12/2025 online lecture
        //ONLY FOR TESTING 
        public void PerformanceTestAvailableCars()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine();
            Console.WriteLine("Admin Performance Test - Available Cars Cache");
            Console.WriteLine("---------------------------------------------");
            Console.ResetColor();

            //back up of the real car list - so nothing breaks in the system
            List<CarInfo> dataCars = cars.ToList(); //this makes a copy of the current car list
            int realCarCount = dataCars.Count;
            //creates a dummy data for testing purposes

            List<CarInfo> dummyCars = new List<CarInfo>();

            //gets/adds the existing cars first so it uses the real vehicles as part of the Performance testing
            dummyCars.AddRange(dataCars);
            int totalTargetCars = 1000000; //testing with 1000000 cars 
            int nextID = dataCars.Count > 0 ? dataCars.Max(c => c.carID) + 1 : 1;

            for (int i = dummyCars.Count; i < totalTargetCars; ++i)
            {
                //dummy test - shows field for performance

                var car = new CarInfo(

                    nextID++, //increments the id
                    "TestMAKE", //make
                    "TestMODEL", //model
                    "Black",// colour
                    "DUMMY" + i,//reg
                    2025, //year
                    50m,///daily rate
                    false, //is rented 
                    "Bronze" //requiredTier
                    );
                dummyCars.Add(car);
            }


            int totalCars = dummyCars.Count();
            int dummyCarsAdded = totalCars - realCarCount; //this gets the number of added dummy cars added


            //swaps the originall list with our dummy list for testing purposes
            cars = dummyCars;
            refreshAvailableCarCache();//clears cache so the test is fair


            //this will run the same query multiple tieems to see the difference
            int run = 100;

            //does the test without the cache (scans the full list)
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < run; i++)
            {
                var noCacheAvailable = cars.Where(car => !car.isVehicleRented).ToList();
            }
            sw.Stop();
            double noCacheTimeMS = sw.Elapsed.TotalMilliseconds;

            //testin with cache now (using GetAvailableCarsCache)
            refreshAvailableCarCache();//clears / refresh the cache before timing
            sw.Restart();

            for (int i = 0; i < run; i++)
            {
                var withCacheAvailable = GetAvailableCarsCache(); //uses cache car list in stead of availible car list (recalculating it)
            }
            sw.Stop();

            double cacheTimeMS = sw.Elapsed.TotalMilliseconds;

            cars = dataCars; //gets the real car list so the system works back to normal
            refreshAvailableCarCache();

            StringBuilder sb = new StringBuilder(); // is used to build up string instead of doing loads of seperate strings

            sb.AppendLine();
            sb.AppendLine("Performance Test Result (Available Cars Cache)");
            sb.AppendLine("---------------------------------------------");
            sb.AppendLine();
            sb.AppendLine($"Total cars loaded from the car data list: {realCarCount}");
            sb.AppendLine($"Total DUMMY cars added in the test: {dummyCarsAdded}");
            sb.AppendLine($"Total cars used in the test: {totalCars}");
            sb.AppendLine($"Interations per test: {run}");
            sb.AppendLine();
            sb.AppendLine($"Without cache (scans full list everytime): {noCacheTimeMS:F3} ms");
            sb.AppendLine($"With cache (uses GetAvailableCarsCache): {cacheTimeMS:F3} ms");
            sb.AppendLine();
            sb.AppendLine(" - Only used dummy data: this data is not being saved inside of the system");

            //cache is alot faster than scanning the full list


            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(sb.ToString()); //prints the full report 
            Console.ResetColor();

            ConsoleViews.Continue();
        }
        #endregion
    }
}
