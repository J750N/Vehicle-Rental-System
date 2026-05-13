using System.ComponentModel;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System;
using System.Collections.Generic;
using System.IO;
using VehicleRentalSystem.Data;
using VehicleRentalSystem.Classes;
using VehicleRentalSystem.Menus;
using VehicleRentalSystem.Loyalty ;
using System.Runtime.ExceptionServices;
using System.Runtime.ConstrainedExecution;
using Microsoft.Win32;
using System.Diagnostics;
using System.Drawing;
using System.ComponentModel.Design;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace VehicleRentalSystem
{
    internal class Program
    {


        /* Summary of key concepts used:
         *
             Encapsulation:
             -CustomerData, CarData, ReservationData hide all file I/O + strage logic (private classes) and only exposes the public methods (load, save, search, validation)
            
             Binary Serialisation:
             -All binary files loads in the background of the program start-up - Binary files is used for less file size and better security (BinaryReader/BinaryWriter)

             Input Validation & Robustness:
             -Loads of arguments validations for admin/user commands, this is to prevent it from crashing and handles incorrect data safely
            
             Control Flow & Access Control:
             -Switch Controls for Command Line Interface (CLI) behaviour
              (--admin, --user, --register). 
             Admin-only commands are protected by login credentials checks before allowing any admin commands to run 
             (/add-car, /view-customers and etc)

             Polymorphism Integration:
             -LoyaltyTier (via CustomerMenu) it changes rental cost, vehicles access rule and cancellation behaviour

             Performance Testing:
             -Performance tool testing for car, reservations and loyalty search to compare cached vs non-cached methods
        */

        #region instructions
        //instruction -
        //Resigter:
        //--register Tony Stark Ironman Ironman2005

        //customer-login;
        //--user SaraVIP sara2024
        //--user JasonK Kumar2005

        //admin login:
        //--admin admin admin123
        #endregion


        /* TEST CASE: CTRL+F + "TEST CASE"
         Program.cs
         CustomerMenu.cs
        */

        #region notes for myself
        //notes
        // I think admin should be arg+interactive
        //customer shouldnt be arg - as it not realistic or practical to write out all the commands in order to view car or rent car. this i chose interactive for this.
        #endregion

        #region to do
        // TODO:
        // Do a Final test using different args + edge-case dates.
        #endregion

        #region feedback
        //19/11/2025
        //Tutor Feedback;
        //should switch to using binary as it more security as json can be easily read and modified - file size will decrease- it also wont give me the full mark for the assignment - remeber the order of the binary written as when you read the binary you can remember the order
        //admin dashboard its okay 
        //add more polymorpic to my classes instead of it all returning - if i wanted higher marks - he did like the current setup
        //he liked the work but he said if i wanted to aim for higher higher marks (grade 1 ) i should implement something that i havent done in the module and the topic - also i comment it in to show that i have learnt something new

        //question - if i use arg - would it be better for admin to only to use them as new customers may find it long and confusing to do certain tasks such as viewing cars or renting out cars.
        //if i stick with admin arg i should switch like the ui over such as view cars - view reservations from admin dashboard menu -
        //also on admin dashboard i should get rid of the ones where i have to input stuff (such as edit car) 
        //answer - He likes the dashboard and the args - he did agree with me saying args is more for admin as newer customers may be confused - and told me to add this to my reasoning of to why i choose to do it this way in presentations
        //he said to keep both as u got more fields to play with


        //DONE: switched from json to binary (added a converter from old file json -> dat file - incase .dat file doesnt exist) - will comment it out (json file helper) once sir looks at it;
        //DONE: Add a Admin edit car details (done in args)
        //DONE: Add a small Admin reservation overview (read-only).
        //DONE: Add a Tier to /add-car and interactive menu aswell
        //DONE: customer password change for admin (interactive + arg)




        //26/11/2025
        //TODO
        //newfeedback 1- MENU 1: IN ADMIN VIEW ALL CUSTOMERS - Add their current car that their renting out 
        //newfeedback 2 - MENU 2: IN ADMIN VIEW CARS -  
        //newfeedback 3- use this data instead of writing down the data when changing something - maniuplate the data withe the collections - then when closing down the application you write the file. then file will contain the updata information
        #endregion




        static void Main(string[] args)
        {

            //Enscapsulation + Data classes
            //each data class hides how the data is stored - (collection, file io) and only shows the public methods for manipulating the data.
            //loads the data in the background
            CustomerData customerData = new CustomerData();
            CarData carData = new CarData();
            ReservationData reservationData = new ReservationData();

            #region old json loading code
            //OLD CODE FOR (JSON LOADING)
            //customerData.loadData();
            //carData.carLoadData();
            //reservationData.loadData();
            #endregion




            //Topic 5 - Serialisation / Binary Files
            //uses binary reader + writer instead of json so the file size are smaller
            //better for security as the data isnt text readable compare to json

            //Binary saving (from feedback)
            customerData.LoadDataBinary();
            carData.LoadDataBinary();
            reservationData.LoadDataBinary();


            #region after testing
            // readjust (re-calculates) the current rental from reservations (shows today only) - this is for the /list-cars -  
            /*            Parallel.ForEach
                            (carData.cars, car =>
                             {
                                 car.isVehicleRented = reservationData.reservations.Any(res => res.isActive && res.carID == car.carID && res.startDate <= DateTime.Today && res.endDate >= DateTime.Today); 
                             }
                            ); //it so that /list-cars and admin menu always show the correct - Being Rented: True/False
            */

            //after testing
            //it was a lot faster to use normal linq instead of parallel
            //therefore i changed it 
            var today = DateTime.Today;

            foreach (var car in carData.cars)
            {
                bool resActiveToday = reservationData.reservations.Any
                    (res => res.isActive && res.carID == car.carID && res.startDate 
                    <= DateTime.Today && res.endDate >= DateTime.Today);
                car.isVehicleRented = resActiveToday;
            }
            #endregion

            try // Feedback from 26/11 - wrapped the main logic so that we can save on close.
            {
                ConsoleViews.ShowTitleMenu();
                ConsoleViews.ShowTitleBar();

                /* TEST CASE: No arguments is provided when program started
                   CONDITION: Stops the system from crashes and provides a help() guide when no inputted is passed in
                   METHOD: Check arg.Length == 0 and shows the help usage instead of continuing with the logic
                   RESULT: shows the help guide and exists the program safely 
                */


                if (args.Length == 0)
                {
                    help(); //shows the usage command so if user doesnt input anything and tries to enter no data it shows the help guide
                    return; // returns back so it doesnt crash
                }

                #region old code
                //if (args.Length != 1 && args.Length != 3) //this helps the program not to crash if the user does not input any arguments inside of the cmd line: (arg 1 = --help or --quit, for example) (arg 3 - login in details)
                //{
                //    Console.WriteLine("Welcome to Vehicle Rental System");
                //    Console.WriteLine("--------------------------------");
                //    Console.WriteLine("Please select one of the following options:");
                //    Console.WriteLine("1. Login with an existing account"); -- the common arguement will already be handled
                //    Console.WriteLine("2. Register an account"); -- depends either agrument or ui which even judgement is better
                //    Console.WriteLine("3. Quit the program");

                //    string choice = Console.ReadLine();
                //    switch (choice)
                //    {
                //        case "1":
                //            loginManager();
                //            break;
                //        case "2":
                //            registerManager();
                //            //register
                //            break;
                //        case "3":
                //            Console.WriteLine("Exited the program!");
                //            return;
                //        default:
                //            Console.WriteLine("Invalid Option: Please type the single numerical number of the option you want to choose <1> <2> <3>");
                //            break;
                //    }
                //    return;
                //}
                #endregion
                switch ((args[0] ?? "").Trim())
                {

                    case "--help":
                        help();
                        break;

                    case "--quit":
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("Now quitting the program");
                        return;



                    // ADMIN LOGIN (ARGUMENTS)
                    // --admin admin <password> <cmd> [paramas..]
                    // "Admin Commands:


                    /* TEST CASE: invalid --admin usage
                        CONDITION: Stops the system from running when admin commands is incomplete or incorrect
                        METHOD: Checks thats the 3 arguments are provided --admin admin <password>
                        RESULT: shows error message and safely exists out the menu
                        */
                    case "--admin":
                        if (args.Length < 3)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error! Invalid --admin usage");
                            Console.WriteLine("Usage: --admin admin <password>");
                            Console.ResetColor();
                            help();
                            return;
                        }


                        /* TEST CASE: Incorrect admin login credentials
                           CONDITION: Makes sure that the correct admin credentials are provided and can access the commands or dashboard
                           METHOD: checks the provided details to the correct admin credentials
                           RESULT: Incorrect credentials shows an error message and exits menu
                        */

                        if (args[1] != "admin" || args[2] != "admin123") //check to see if the correct input data matches with the hard-coded data for valid admin login
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Failed Admin Login:");
                            Console.WriteLine("Usage: --admin admin <password>");
                            Console.ResetColor();
                            return;

                        }
                        //succesfful admin login
                        Console.Beep();
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Welcome Admin:");
                        Console.ResetColor();

                        if (args.Length == 3)
                        {
                            adminCommandsHelp();
                            AdminMenu.Show(customerData, carData, reservationData); // the interactive menu for admin
                            return;
                        }
                        string adminCmds = (args[3] ?? "").Trim().ToLower(); //helps to trim any sort of accidental spaces and sets it lowercase so it doesnt mess up with the code

                        if (adminCmds == "/list-cars")
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("---------------------");
                            Console.WriteLine("Heres a list of cars:");
                            Console.ResetColor();

                            foreach (var car in carData.cars)
                            {
                               /* //Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
                                //Console.WriteLine($"ID: {car.carID} | {car.make} | {car.model} | Colour: {car.colour} | {car.registrationPlate} | {car.yearOfManufacture} | Daily Rate: £{car.dailyRate} | Being Rented: {car.isVehicleRented}");*/
                                ConsoleViews.ShowCarBlock(car);

                                //26/1/2025 add this from the feedback session so admin can see the current vehicle user is currently renting
                                //goes through all the reservations and finds the first car that is currently booked today and is active.
                                var activeReservation = reservationData.reservations.FirstOrDefault(ar => ar.isActive && ar.carID == car.carID && ar.startDate <= DateTime.Today && ar.endDate >= DateTime.Today);
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write("| Current Renter: "); 
                                Console.ForegroundColor = ConsoleColor.White;

                                if (activeReservation != null) //prints out renter username or none if there isnt any
                                {
                                    Console.WriteLine(activeReservation.username);
                                }
                                else
                                {
                                    Console.WriteLine("None");
                                }
                                Console.ResetColor();


                            }
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
                            Console.ResetColor();
                            return;
                        }
                        else if (adminCmds == "/add-car")
                        //'/add-car <make> <model> <colour> <reg> <year> <tier> <dailyrate>'

                        {
                            if (args.Length != 11)
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Usage: --admin admin <password> /add-car <make> <model> <colour> <reg> <year> <tier> <rate>'");
                                Console.ResetColor();
                                return;
                            }

                            string make = args[4];
                            string model = args[5];
                            string colour = args[6];
                            string reg = args[7];
                            string yearText = args[8];
                            string tierText = args[9];
                            string rateText = args[10];


                            /* TEST CASE: Invalid car year  in /add-car
                               CONDITION: stops any invalid text being stored as the car year
                               METHOD: Uses int.TryParse on the year argument and rejects any invalid input data passsed through
                               RESULT: Shows an error message and exits out of command - stops it from creating incorrect car record
                            */

                            int year;
                            if (int.TryParse(yearText, out year) == false) //converts the string to integer and provides a return value which indicates if it was successful or not and if it returns a false then it shows error message
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Year must be a number (example: 2024)");
                                Console.ResetColor();
                                return;
                            }

                            /* TEST CASE: Invalid car daily rate  in /add-car
                               CONDITION: makes sure the daily rate is a valid decimal value
                               METHOD: Uses decimal.TryParse on the daily rate argument and rejects any invalid input data passsed through
                               RESULT: Shows an error message and exits out of command - stops it from adding car when daily rate is invalid
                            */

                            decimal rate;
                            if (decimal.TryParse(rateText, out rate) == false)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Daily rate must be a number (example: 49.99)");
                                Console.ResetColor();
                                return;
                            }

                            string requiredCarTier; //placeholder for required tier

                            requiredCarTier = tierText switch //asigns input 2 3 to silver gold and anything else to Bronze as default
                            {
                                "silver" => "Silver", //input 2 = silver
                                "gold" => "Gold", //input 3 = gold 
                                _ => "Bronze" //default option if anything admin typed was invalid
                            };

                            //adds the car in the system + carData.addVehicle() will validate details (such as duplicated registration plate and empty fields + change the inputted tier to the Tiers in the system)
                            var car = carData.addVehicle(make, model, colour, reg, year, rate, requiredCarTier);
                            if (car == null)
                            {
                                // addvehicle() will show error
                                return;
                            }
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Vehicle added");
                            Console.ResetColor();

                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("| Heres the list of Cars:");
                            Console.WriteLine("---------------------------------");
                            Console.WriteLine();

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Vehicle ID: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{car.carID}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Make: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{car.make}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Model: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{car.model}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Colour: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{car.colour}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Registration: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{car.registrationPlate}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Year: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{car.yearOfManufacture}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Required Tier: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            ConsoleViews.TierColour(car.requiredTier, line: true);

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Daily Rate: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"£{car.dailyRate:F2}");

                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("---------------------------------");
                            Console.ResetColor();
                            return;

                        }
                        else if (adminCmds == "/edit-car") //be able to edit car
                        {
                            if (args.Length != 12)
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Usage: --admin admin <password> /edit-car <carID> <make> <model> <colour> <reg> <year> <tier> <rate>'");
                                Console.WriteLine("Please run /list-cars and find the car id you want to edit");
                                Console.ResetColor();
                                return;
                            }

                            //pulls the information from the argument line
                            string carIDText = args[4];
                            string make = args[5];
                            string model = args[6];
                            string colour = args[7];
                            string reg = args[8];
                            string yearText = args[9];
                            string tierText = args[10];
                            string rateText = args[11];

                            /* TEST CASE: Invalid car id in /edit-car
                               CONDITION: Stops the system from crashing or editing the wrong car when id is not a number
                               METHOD: Uses int.TryParse on the car id and stops it if not a valid integer
                               RESULT: Shows an error message and exits out of command - stops it from editing car record when the id is invalid
                            */

                            //validates the carID
                            if (!int.TryParse(carIDText, out int carID))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Car ID must be a number (example: 5)");
                                Console.ResetColor();
                                return;
                            }


                            /* TEST CASE: Car ID Is not found in database
                               CONDITION: Stops admin from editing vehicles that doesnt exist
                               METHOD: Searches the car list for inputted ID - if not found it shows an error message
                               RESULT: Doesnt make any changes and error message is shown to the admin
                            */

                            //searches for the car in the database
                            CarInfo editCar = carData.cars.FirstOrDefault(c => c.carID == carID);
                            if (editCar == null)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("No vehicle is found with this ID: ");
                                Console.ForegroundColor = ConsoleColor.DarkRed;
                                Console.WriteLine($"({carID})");

                                //asks the admin to run /list-cars again to see the to find the car id
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Please run /list-cars again and find the car id you want to edit");
                                Console.ResetColor();
                                return;
                            }

                            //validates year
                            //convert year text to an integer
                            if (!int.TryParse(yearText, out int year))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Year must be a number (example: 2024)");
                                Console.ResetColor();
                                break;
                            }

                            if (!decimal.TryParse(rateText, out decimal rate))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Daily rate must be a number (example: 49.99)");
                                Console.ResetColor();
                                break;
                            }


                            //makes sure the inputted tier - is correct and validates it 
                            string inputTier = (tierText ?? "").Trim(); //ask admin to input tier
                            string requiredTier; //place holder

                            switch (inputTier)
                            {
                                case "Gold":
                                    requiredTier = "Gold";
                                    break;
                                case "Silver":
                                    requiredTier = "Silver";
                                    break;
                                case "Bronze":
                                    requiredTier = "Bronze";
                                    break;
                                default:
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("You must input the required tier for the car (example: 'Gold'/'Silver'/'Bronze')");
                                    Console.ResetColor();
                                    return;

                            }

                            /* TEST CASE: Duplication Registration when editing a car
                               CONDITION: Ensures that each registration is unique across all cars
                               METHOD: Check if any other car (uses different id) already have the registration
                               RESULT: Doesnt make any changes if duplicate is found and error message is shown to the admin
                            */

                            //registration check - makes sure it unique (except this car)
                            bool regInput = carData.cars.Any(c => c.carID != carID && string.Equals(c.registrationPlate, reg, StringComparison.OrdinalIgnoreCase)); // compares the string using binary and ignores this case ('current car')

                            if (regInput)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("Error: This registration plate already exists:");
                                Console.ForegroundColor = ConsoleColor.DarkRed;
                                Console.WriteLine($"({reg})");
                                Console.ResetColor();
                                return;

                            }

                            //applies the changes to the car
                            editCar.make = make;
                            editCar.model = model;
                            editCar.colour = colour;
                            editCar.registrationPlate = reg;
                            editCar.yearOfManufacture = year;
                            editCar.requiredTier = requiredTier; // updates the loyalty tier system
                            editCar.dailyRate = rate;

                            //saves the new editted car to database
                            //json
                            //carData.SaveData();

                            //removed as the try-catch main will be saving the data after close - in finally
                            //carData.SaveDataBinary(); //binary saving

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("| Vehicle updated successfully");
                            Console.ResetColor();

                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("| Heres the updated Car information:");
                            Console.WriteLine("------------------------------------");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Vehicle ID: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{editCar.carID}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Make: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{editCar.make}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Model: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{editCar.model}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Colour: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{editCar.colour}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Registration: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{editCar.registrationPlate}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Year: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{editCar.yearOfManufacture}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Required Loyalty Tier: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{editCar.requiredTier}");

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Daily Rate: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"£{editCar.dailyRate:F2}");

                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("------------------------------------");
                            Console.ResetColor();
                            return;


                        }
                        else if (adminCmds == "/list-users") //be able to list users
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine();
                            Console.WriteLine("Heres the list of Customers:");
                            foreach (var customer in customerData.customers)
                            {
                                ////should add their current cars currently renting:
                                //Console.WriteLine("-------------------------------------------------");
                                //Console.WriteLine($"{customer.firstName} {customer.lastName} ({customer.username}) | Cars Rented: {customer.vehiclesRentedCount}");

                                ConsoleViews.ShowCustomerBlock(customer);


                                //26/1/2025 add this from the feedback session so admin can see the current vehicle user is currently renting
                                var activeReservation = reservationData.reservations.FirstOrDefault(ar => ar.isActive && string.Equals(ar.username, customer.username, StringComparison.OrdinalIgnoreCase) && ar.startDate <= DateTime.Today && ar.endDate >= DateTime.Today);
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write("Currently Renting: ");

                                Console.ForegroundColor = ConsoleColor.White;

                                if (activeReservation != null)
                                {
                                    var car = carData.cars.FirstOrDefault(c => c.carID == activeReservation.carID);
                                    if (car != null)
                                    {
                                        Console.WriteLine($"{car.make} {car.model} ({car.registrationPlate})");
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Car ID: {activeReservation.carID}");

                                    }
                                }
                                else
                                {
                                    Console.WriteLine("None"); //if they are not renting any vehicles
                                }
                                Console.ResetColor();
                            }
                            Console.WriteLine("-------------------------------------------------");
                            Console.ResetColor();
                            return;
                        }
                        else if (adminCmds == "/change-password")
                        { //allows admin to change user password 

                            if (args.Length != 6)
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Usage: --admin admin <password> /change-password <username> <newPassword>'");
                                Console.ResetColor();
                                return;
                            }

                            string username = (args[4] ?? "").Trim();
                            string newPassword = (args[5] ?? "").Trim();

                            //checks to see if it null or has any white spaces
                            if (string.IsNullOrWhiteSpace(username))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Error: Username is required");
                                Console.ResetColor();
                                return;
                            }
                            if (string.IsNullOrWhiteSpace(newPassword))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Error: Password is required");
                                Console.ResetColor();
                                return;
                            }


                            /* TEST CASE: Weak new password in /change-password
                               CONDITION: Make sure that password follows the condition rules for customer account
                               METHOD: Check length >= 6, and requires at least one upper, one lower, and one digit
                               RESULT: Doesnt make any changes if password does not meet the password condition
                            */


                            //checks to see if password is longer than 6 characters and contain 1 uppercase, 1 lowercase, and one number
                            if (newPassword.Length < 6 || !newPassword.Any(char.IsUpper) || !newPassword.Any(char.IsLower) || !newPassword.Any(char.IsDigit))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Error: Password must be atleast 6 characters long and contain 1 uppercase, 1 lowercase, and one number");
                                Console.ResetColor();
                                return;
                            }



                            /* TEST CASE: Changing passwsord for customers that dont exist
                               CONDITION: Stops password changes on invalid or account that doesnt exist
                               METHOD: Searches from the customer list by username and if no customers are found it show an error.
                               RESULT: Doesnt make any changes to the data when username does not exist
                            */

                            //looks for customer inside of the customer database
                            var customer = customerData.customers.FirstOrDefault(c => string.Equals(c.username, username, StringComparison.OrdinalIgnoreCase)); //case-sensitive
                            if (customer == null)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine($"Error: No customer can be found with that username {username}!");
                                Console.ResetColor();
                                return;
                            }

                            //applys the new password change

                            customer.password = newPassword;

                            //removed as the try-catch main will be saving the data after close - in finally - from feedback
                            //customerData.SaveDataBinary();

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"Password has been changed for customer {customer.username}!");
                            Console.ResetColor();
                            return;
                        }

                        else if (adminCmds == "/performance-test")
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine();
                            Console.WriteLine("Running Performance Test on available cars cache.....");
                            Console.ResetColor();

                            carData.PerformanceTestAvailableCars();
                            reservationData.PerformanceTestReservations();
                            customerData.PerformanceTestCustomerLoyalty();
                            Console.Clear();
                            return;
                        }
                        else if (adminCmds == "/unit-test")
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine();
                            Console.WriteLine("Running Unit Test.....");
                            Console.ResetColor();

                            UnitTests.RunUnitTest(customerData,carData,reservationData);
                            return;
                        }
                        else if (adminCmds == "/list-reservations")
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("-----------------------------");
                            Console.WriteLine("Heres a list of reservations:");
                            Console.ResetColor();

                            if (reservationData.reservations.Count == 0) //checks to see if theres any reservations data
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Theres are currently no reservations inside of the system. Please try again later!");
                                Console.ResetColor();
                                return;
                            }

                            foreach (var res in reservationData.reservations)//loops through all reservations data inside of the database
                            {
                                CarInfo car = carData.cars.FirstOrDefault(c => c.carID == res.carID); //uses car id to find the linked car to the reservations

                                Console.ForegroundColor = ConsoleColor.DarkCyan;
                                Console.WriteLine("-------------------------------------------------");
                                Console.ResetColor();

                                //reservation id
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"Reservation ID: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.WriteLine($"{res.reservationID}"); // writes out the id of car 

                                //customer username
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"Username: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.WriteLine($"{res.username}");

                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"Car ID: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write(res.carID);
                                Console.WriteLine();

                                //car info
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"Car: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                if (car != null) //shows car infomation - if there is a car linked with the reservation
                                {

                                    Console.Write($"{car.make} {car.model} ");
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine($"({car.registrationPlate})");
                                    Console.ResetColor();

                                }

                                else //if car is not found
                                {
                                    Console.ForegroundColor = ConsoleColor.Cyan;
                                    Console.Write($"Car ID: ");
                                    Console.ForegroundColor = ConsoleColor.White;
                                    Console.Write(res.carID);
                                    Console.WriteLine();
                                }


                                //start date
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write("Start Date: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.WriteLine($"{res.startDate:dd:MM:yyyy}"); // writes out the date and time in the DAY/MONTH/YEAR format
                                Console.ResetColor();
                                //end date
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write("End Date: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.WriteLine($"{res.endDate:dd:MM:yyyy}"); // writes out the date and time in the DAY/MONTH/YEAR format
                                Console.ResetColor();

                                //total cost
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"Total Cost: ");
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"£{res.totalCost:F2}");
                                Console.ResetColor();


                                /* Robustness - status calculation fix:
 *                                before - the status was only calculated using start date and end date
 *                                -- this caused issues with cancelled reservations with a future start date shown as "Future"
 *                                -- also return reservations during the rental period was incorrectly shown as "Active"
 *                                
 *                                Received feedback and fixed this issue;
 *                                --the system was ignoring the isActive flag which meant that admin viewing reservation did not show the true state
 *                                
 *                                Fix:
 *                                -- updated and added the status logic to check IsActive first before it moves onto the rest of the logic
 *                                -- this meant if isActive = false - the reservation is not valid anymore and lables it as "Returned/Cancelled" regardless of the date
 *                                
 *                                This fix improves the robustness and correct the status results
*/


                                //reservation status
                                string resStatus; //placeholder
                                if (!res.isActive)
                                {
                                    resStatus = "Cancelled/Returned";
                                }
                                else if (res.startDate > DateTime.Today) // if the start date is greater than system today date - shows that it is in the future
                                {
                                    resStatus = "Future";
                                }
                                else if (res.endDate < DateTime.Today) // if the reservation end date is before the current system time - shows the reservation finished
                                {
                                    resStatus = "Finished";
                                }
                                else //currently active
                                {
                                    resStatus = "Active";

                                }


                             Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"Status: ");
                                switch (resStatus) // prints out which colour to use for the current status
                                {
                                    case "Active":
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        break;
                                    case "Future":
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        break;
                                    case "Finished":
                                        Console.ForegroundColor = ConsoleColor.DarkGray;
                                        break;
                                    default: //cancelled or returned
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        break;
                                }
                                Console.WriteLine(resStatus);
                                Console.ResetColor();
                            }
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("-------------------------------------------------");
                            Console.ResetColor();
                            return;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Incorrect admin commands");
                            Console.ResetColor();
                            return;
                        }

                    // CUSTOMER LOGIN (ARGUMENTS)
                    case "--user":
                        // --user <username> <password>


                        /* TEST CASE: Invalid --user usage
                           CONDITION: Makes sure the user login only works when correct number of arguments is passed
                           METHOD: Require exactly 3 argument: --user <username> <password>
                           RESULT: If the count is wrong shows an error displays usage help
                        */


                        if (args.Length != 3)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error! Invalid --user usage");
                            Console.ResetColor();
                            help();
                            return;
                        }
                        {
                            string username = (args[1] ?? "").Trim();
                            string password = (args[2] ?? "").Trim();

                            CustomerDetails userDetails;


                            /* TEST CASE: Incorrect username or password for --user
                               CONDITION: Stops invalid login attempts
                               METHOD: uses validateLogin() function to validate the login details passed through args
                               RESULT: On invalid details - shows error message for invalid logging and shows login help guide and stops program from continuing
                            */

                            bool validLogin = customerData.validateLogin(username, password, out userDetails); 
                            if (validLogin)
                            {
                                Console.Beep();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"Welcome {userDetails.firstName} {userDetails.username}!");
                                Console.ResetColor();

                                //after successful login - loads interactive menu for Customer
                                CustomerMenu.Show(userDetails, customerData, carData, reservationData);
                                //future user commands such as rent cars, list of available cars,etc
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid Login");
                                Console.ResetColor();
                                loginHelp();
                            }
                            return;
                        }

                    //Register Account (Arugments)
                    case "--register":
                        // --register <username> <password> <firstname> <lastname>


                        /* TEST CASE: Invalid --register usage
                           CONDITION: Validates the argument format for registrations before creating any new account
                           METHOD: Require exactly 5 argument: --register <username> <password> <firstname> <lastname>
                           RESULT: If the count is wrong shows an error displays usage help and does not register the account
                        */


                        if (args.Length != 5)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error! Invalid --register usage");
                            Console.ResetColor();
                            registerHelp();
                            return;
                        }
                        {
                            //gets data from user arg inputs
                            string username = (args[1] ?? "").Trim();
                            string password = (args[2] ?? "").Trim();
                            string firstname = (args[3] ?? "").Trim();
                            string lastname = (args[4] ?? "").Trim();

                            string error; //placeholder


                            /* TEST CASE: Invalid --register usage
                                CONDITION: Validates the argument format for registrations before creating any new account
                                METHOD: Require exactly 5 argument: --register <username> <password> <firstname> <lastname>
                                RESULT: If the count is wrong shows an error displays usage help and does not register the account
                             */

                            bool validate = customerData.validateRegistration(username, password, firstname, lastname, out error); //output the error message if the details provided was invalid
                            if (validate)
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"Account Registererd {username}!");
                                Console.ResetColor();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Account Registered Failed:" + error);
                                registerHelp();
                                Console.ResetColor();
                            }
                            return;
                        }
                    default:
                        {
                            help();

                            Console.WriteLine("For admins: --admin");
                            return;
                        }

                }
            }
            finally
            {
                //this saves the data on exit, for all data files - (tutor feedback 26/11)
                customerData.SaveDataBinary();
                carData.SaveDataBinary();   
                reservationData.SaveDataBinary();
            }
            

            #region old menu code + register code
            //void menuAdmin()
            //{
            //    while (true)
            //    {
            //        Console.WriteLine("Admin Menu");
            //        Console.WriteLine("----------");
            //        Console.WriteLine("Please select one of the following options:");
            //        Console.WriteLine("1. View all Customers");
            //        Console.WriteLine("2. View all Cars");
            //        Console.WriteLine("3. Add Vehicle");
            //        Console.WriteLine("4. Log out");

            //        string choice = Console.ReadLine();
            //        switch (choice)
            //        {
            //            case "1":
            //                foreach(var c1 in customerData.customers) //loops through each customers inside of the customer class database.
            //                {
            //                    Console.WriteLine($"{c1.username} - {c1.firstName} {c1.lastName}: Vehicles Rented = {c1.vehiclesRentedCount}");
            //                };
            //                break;
            //            case "2":
            //                break;
            //            case "3":
            //                Console.WriteLine("Exited the program!");
            //                return;
            //            default:
            //                Console.WriteLine("Invalid Option: Please type the single numerical number of the option you want to choose <1> <2> <3> <4>");
            //                break;
            //        }
            //        return;

            //    }
            //}

            //void loginManager()
            //{
            //    //gets user to input login details

            //    Console.WriteLine("Login");
            //    Console.WriteLine("-----");
            //    Console.WriteLine("Enter Username: ");
            //    string username = Console.ReadLine();
            //    Console.WriteLine("Enter Password: ");
            //    string password = Console.ReadLine();

            //    CustomerDetails userdetail; //checks inside of database to see if the user login is valid, by using the function
            //    bool validateDetail = customerData.validateLogin(username, password, out userdetail);
            //    if (validateDetail)
            //    {
            //        Console.ForegroundColor = ConsoleColor.Green;
            //        Console.WriteLine($"Welcome {userdetail.firstName} ({userdetail.username})!"); //greets customer
            //        Console.ResetColor();
            //        //

            //    }

            //    else
            //    {
            //        Console.ForegroundColor = ConsoleColor.Red;
            //        Console.WriteLine("Invalid Login");
            //        Console.ResetColor();
            //    }
            //}

            //void registerManager()
            //{

            //    // gets user to imput account details
            //    Console.WriteLine("Register");
            //    Console.WriteLine("--------");
            //    Console.WriteLine("Choose a Username: ");
            //    string username = Console.ReadLine();
            //    Console.WriteLine("Choose a Password: ");
            //    string password = Console.ReadLine();
            //    Console.WriteLine("Enter First Name: ");
            //    string firstName = Console.ReadLine();
            //    Console.WriteLine("Choose Last Name: ");
            //    string lastName = Console.ReadLine();


            //    //checks to see if the user input details is valid in order to register with the system using the function i made
            //    string error;
            //    bool validateDetail = customerData.validateRegistration(username, password, firstName, lastName, out error);
            //    if (validateDetail)
            //    {
            //        Console.ForegroundColor = ConsoleColor.Green;
            //        Console.WriteLine("Account Registered!");
            //        Console.ResetColor();
            //        //

            //    }
            //    else
            //    {
            //        Console.ForegroundColor = ConsoleColor.Red;
            //        Console.WriteLine("Failed Account Registration");
            //        Console.ResetColor();
            //    }
            #endregion

            #region help information
            static void loginHelp()
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Usage: --user <username> <password>");
                Console.ResetColor();
            }
            //VehicleRentalSystem.exe--register John212 smith12333 John Smith
            static void registerHelp()
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Usage: --register <username> <password> <firstname> <lastname>");
                Console.ResetColor();
            }
            static void help()
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Usage:");
                Console.WriteLine("To exit program: '--quit'");
                loginHelp();
                registerHelp();
                Console.ResetColor();
            }
            
            static void adminCommandsHelp()
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("To use Admin's Interactive Menu Please Type in: ");
                Console.WriteLine("VehicleRentalSystem.exe --admin admin <password>");
                Console.WriteLine("Then Press any keys to continue!");
                
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Or ");
                Console.WriteLine("Admin Commands:");
                Console.WriteLine("Exit out of the menu and open up command terminal and use of these");
                Console.WriteLine("VehicleRentalSystem.exe --admin admin <password> /add-car <make> <model> <colour> <reg> <year> <required-tier> <rate>");
                Console.WriteLine("VehicleRentalSystem.exe --admin admin <password> /edit-car <carId> <make> <model> <colour> <reg> <year> <required-tier> <rate>");
                Console.WriteLine("VehicleRentalSystem.exe --admin admin <password> /list-cars");
                Console.WriteLine("VehicleRentalSystem.exe --admin admin <password> /list-users");
                Console.WriteLine("VehicleRentalSystem.exe --admin admin <password> /list-reservations");
                Console.WriteLine("VehicleRentalSystem.exe --admin admin <password> /change-password <username> <newPassword>");
                Console.WriteLine("VehicleRentalSystem.exe --admin admin <password> /performance-test");
                Console.WriteLine("VehicleRentalSystem.exe --admin admin <password> /unit-test");
                Console.WriteLine();
                Console.ResetColor();

                ConsoleViews.Continue();
                Console.Clear();
                ConsoleViews.ShowTitleBar();
                Console.ResetColor();
            }

            #endregion
        }
    }
}
