using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using VehicleRentalSystem.Classes;
using VehicleRentalSystem.Data;
using VehicleRentalSystem.Loyalty;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VehicleRentalSystem.Menus
{




    /* Topics Covered in this file:
     *
         Collection + LINQ: 
          - using customerData.customers, carData.cars, reservationData.reservations with foreach
          - FirstOrDefault, Any, String.Equals(......., StringComparison.OrdinalIgnoreCase); joining reservations with cars and customers

         Robustness + Validation:
          - string.IsNullOrWhiteSpace(..) - check if it null or has any accidentally spaces
          - int.TryParse, Decimal.TryParse - check if their valid numerical number
          - validatePassword() - password helper which compares with password rules conditions

         Encapsulation:
         - editCar.*****  only shows the public methods for manipulating the data, hides private field so it cant be directly edited
            the actual storage fields and file I/O are hidden inside of data classes (CarInfo, CustomerDetails/ ReservationDetails)

         Command-Line Argument Handling:
         - Menu option 7 - displays all admin command which are used in program.cs

         Performance / Caching:
        - Menu Option 8 - performance test menu - check performance speed for each tool inside of the performance menu
    */


    // we make it static as we want to call it not create an object - AdminMenu.Show(......)
    public static class AdminMenu
    {

        //loads up at start up
        public static void Show(CustomerData customerData, CarData carData, ReservationData reservationData)
        {
            Console.Clear();
            ConsoleViews.ShowTitleBar();

            //admin interactive menu with options to navigate 
            //keeps looping admin menu until they chose "save and exit"
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("Admin Menu");
                Console.WriteLine("----------");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("1");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | View all Customers");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("2");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | View all Cars");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("3");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Add Vehicle");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("4");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Edit Vehicle"); 

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("5");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Edit Customer Password");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("6");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | View all Reservations");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("7");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Admin Commands (arguments) "); 
                
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("8");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Performance Testing"); 

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("9");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Run Unit Test");
                
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("10");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("| Save And Exit");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("Select an Option(1-10): ");
                Console.ResetColor();

                string choice = (Console.ReadLine() ?? "").Trim();
                switch (choice)
                {
                    //Collection + foreach (customers)
                    //goes over the in-memory List<CustomerDetails> that is loaded from the binary file
                    case "1":
                        //view all customers
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine();
                        Console.WriteLine("Heres the list of Customers:");
                        foreach (var customer in customerData.customers) // searches through the entire list of customers in the loop
                        {

/*                            //old code to show current cars
                            //should add their current cars currently renting:
                            Console.WriteLine("-------------------------------------------------");
                            Console.WriteLine();
                            Console.WriteLine($"Customer: {customer.firstName} {customer.lastName} ({customer.username}");
                            Console.WriteLine($"Cars Rented: {customer.vehiclesRentedCount}");
                            Console.WriteLine($"Tier: {customer.loyaltyTier}");*/

                            //prints out all the customer details - 
                            ConsoleViews.ShowCustomerBlock(customer); // easier function to call so i can call it whenever


                            //LINQ + Robustness
                            //For each customers it looks for a single active reservation for the system Today date
                            //uses .FirstOrDefault with StringComparison.OrdinalIgnoreCase so when searching for Username its not case sensitive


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
                                    //if car has been removed it shows the ID instead
                                    Console.WriteLine($"Car ID: {activeReservation.carID}");

                                }
                            }
                            else
                            {
                                Console.WriteLine("None"); //if they are not renting any vehicles
                            }
                            Console.ResetColor();


                        }
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("-------------------------------------------------");
                        Console.ResetColor();

                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();

                        break;

                    case "2":
                        //Collection + LINQ (cars)
                        //admin view all cars - reuses ConsoleViews to keep the layout consistentA
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("---------------------");
                        Console.WriteLine("Heres a list of cars:");
                        Console.ResetColor();

                        foreach (var car in carData.cars)
                        {
                            #region old code
                            //could have a filter feature but interactive that displays cheaper to higher priced or vehicle make.
                            //    Console.ForegroundColor = ConsoleColor.Cyan;
                            //    Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
                            //    Console.WriteLine();
                            //    Console.Write($"| ID: ");

                            //    Console.ForegroundColor = ConsoleColor.White;
                            //    Console.WriteLine($"{car.carID}");

                            //    Console.ForegroundColor = ConsoleColor.Cyan;
                            //    Console.Write($"| Car: ");
                            //    Console.ForegroundColor = ConsoleColor.White;
                            //    Console.WriteLine($"{car.make} {car.model} {car.yearOfManufacture}");

                            //    Console.ForegroundColor = ConsoleColor.Cyan;
                            //    Console.Write($"| Colour: ");

                            //    Console.ForegroundColor = ConsoleColor.White;
                            //    Console.WriteLine($"{car.colour}");

                            //    Console.ForegroundColor = ConsoleColor.Cyan;
                            //    Console.Write($"| Registration Plate: ");

                            //    Console.ForegroundColor = ConsoleColor.White;
                            //    Console.WriteLine($"{car.registrationPlate}");
                            //    Console.ResetColor();

                            //    Console.ForegroundColor = ConsoleColor.Cyan;
                            //    Console.Write($"| Daily Rate: ");
                            //    Console.ForegroundColor = ConsoleColor.Green;
                            //    Console.WriteLine($"£{car.dailyRate:F2}");

                            //    Console.ForegroundColor = ConsoleColor.Cyan;
                            //    Console.Write($"| Tier: ");

                            //    switch (car.requiredTier)
                            //    {
                            //        case "Gold":
                            //            Console.ForegroundColor = ConsoleColor.Yellow;
                            //            break;
                            //        case "Silver":
                            //            Console.ForegroundColor = ConsoleColor.Gray;
                            //            break;

                            //        case "Bronze":
                            //        default:
                            //            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            //            break;
                            //    }
                            //    Console.WriteLine(car.requiredTier);

                            //    Console.ForegroundColor = ConsoleColor.Cyan;
                            //    Console.Write($"| Being Rented: ");
                            //    switch(car.isVehicleRented)
                            //    {
                            //        case false:
                            //            Console.ForegroundColor = ConsoleColor.Red;
                            //            break;
                            //        case true:
                            //        default:
                            //            {
                            //                Console.ForegroundColor = ConsoleColor.Green;
                            //                break;
                            //            }
                            //    }
                            //    Console.WriteLine(car.isVehicleRented);

                            //    Console.WriteLine();
                            //    Console.ResetColor();
                            #endregion //this is code before but i moved it into a function insidde of consoleviews
                            //Encapsulated display logic inside of this function
                            ConsoleViews.ShowCarBlock(car); //easier function to print out all cars


                            //26/1/2025 add this from the feedback session so admin can see the current vehicle user is currently renting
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


                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar(); break;
                    case "3":
                        #region add vehicle 

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("Add Vehicles");
                        Console.WriteLine("-------------");
                        Console.WriteLine();
                        Console.ResetColor();

                        //Robustness + Input;
                        //all reads uses (Console.ReadLine() ?? "").Trim() as a safety to avoid any null or accidental spaces which can break validations
                        //ask admin for information about vehicle
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Enter Make: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        string make = (Console.ReadLine() ?? "").Trim();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Enter Model: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        string model = (Console.ReadLine() ?? "").Trim();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Enter Colour:");
                        Console.ForegroundColor = ConsoleColor.White;
                        string colour = (Console.ReadLine() ?? "").Trim();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Enter Registration Plate: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        string reg = (Console.ReadLine() ?? "").Trim();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Enter Year of Manufacture: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        string yearText = (Console.ReadLine() ?? "").Trim();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Enter Daily Rate (example 49.99): ");
                        Console.ForegroundColor = ConsoleColor.White;
                        string rateText = (Console.ReadLine() ?? "").Trim();


                        //Robustness - Basic Validations
                        //makes sure all the required fields has data input inside of them
                        if (string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(colour) || string.IsNullOrWhiteSpace(reg) || string.IsNullOrWhiteSpace(yearText) || string.IsNullOrWhiteSpace(rateText)) //validate that if user enters any empty field - it prints an error
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Error: Please fill out all the fields!");
                            Console.ResetColor();
                            break; //goes back to the menu
                        }


                        //Robustness - uses TryParse so it avoids system from crashing when admin input invalid numbers
                        //convert year text to an integer 
                        if (int.TryParse(yearText, out int year) == false) //converts the string to integer and provides a return value which indicates if it was successful or not and if it returns a false then it shows error message
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Year must be an number (example: 2024)");
                            Console.ResetColor();
                            break;
                        }
                        if (decimal.TryParse(rateText, out decimal rate) == false)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Daily rate must be an number (example: 49.99)");
                            Console.ResetColor();
                            break;
                        }


                        //Loyalty Feature
                        //sets the which tier can rent this vehicle out
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("Select the required Loyalty Tier to rent this car");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("1 | ");
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.Write("Bronze ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("(All Customers)");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("2 | ");
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("Silver ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("(Silver & Gold Customers Only)");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("3 | ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("Gold ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("(Gold Customers Only)");

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.Write("Enter Option: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("(1-3)");
                        Console.ResetColor();

                        string tierInput = (Console.ReadLine() ?? "").Trim();
                        string requiredCarTier; //placeholder for required tier


                        //Switch Expression
                        //to map "choice" to tier string
                        requiredCarTier = tierInput switch //asigns input 2 3 to silver gold and anything else to Bronze as default
                        {
                            "2" => "Silver", //input 2 = silver
                            "3" => "Gold", //input 3 = gold 
                            _ => "Bronze" //default option if anything admin typed was invalid
                        };



                        //addVehicle() handles the generated ID and unique registration check and will return null + output error message if anything fails
                        //adds the car using exising data class which handles most of the validations
                        var newCar = carData.addVehicle(make, model, colour, reg, year, rate, requiredCarTier);
                        if (newCar == null)
                        {
                            //addvehicle() will already print out the error code
                            break;
                        }

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine();
                        Console.WriteLine("Vehicle added: ");
                        Console.ResetColor();

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("Heres the Infomation:");
                        Console.WriteLine("-------------------------------");
                        Console.WriteLine();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Vehicle ID: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{newCar.carID}");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Make: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{newCar.make}");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Model: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{newCar.model}");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Colour: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{newCar.colour}");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Registration: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{newCar.registrationPlate}");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Year: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{newCar.yearOfManufacture}");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Required Tier: ");
                        ConsoleViews.TierColour(newCar.requiredTier, line: true);

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Daily Rate: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"£{newCar.dailyRate:F2}");

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("-------------------------------");
                        Console.ResetColor();

                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;
                    #endregion

                    case "4": //edit edit vehicle

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("Edit Vehicle");
                        Console.WriteLine("-------------");
                        Console.WriteLine();
                        Console.ResetColor();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Enter the Vehicle ID you want to edit: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.ResetColor();
                        string carIDText = (Console.ReadLine() ?? "").Trim(); // removes any nessecary empty spaces


                        //validates the carID - using TryParse to validate the numeric id (Robustness)
                        if (!int.TryParse(carIDText, out int editCarID))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Car ID must be an number (example: 5)");
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }

                        //Using FirstOrDefault + LINQ
                        //searches for the car by the ID
                        CarInfo editCar = carData.cars.FirstOrDefault(c => c.carID == editCarID); //returns the first car that matches the ID
                        if (editCar == null) 
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("No vehicle is found with this ID: ");
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine($"({editCarID})");


                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine($"Current Vehicle Information");
                        Console.WriteLine($"----------------------------");
                        Console.ResetColor();
                        ConsoleViews.ShowCarBlock(editCar);


                        //shows cases the current vehicle information

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("You can now input the new detail (or press Enter to skip)");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine();
                        Console.ResetColor();



                        //"Press Enter To Skip" - if input is blank allows you to skip to keep existing value
                        //ask admin for information about vehicle
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Enter the new Make: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"Current: {editCar.make}");
                        string newMake = (Console.ReadLine() ?? "").Trim();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Enter the new Model: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"Current: {editCar.model}");
                        string newModel = (Console.ReadLine() ?? "").Trim();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Enter the new Colour:");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"Current: {editCar.colour}");
                        string newColour = (Console.ReadLine() ?? "").Trim();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Enter the new Registration Plate: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"Current: {editCar.registrationPlate}");
                        string newReg = (Console.ReadLine() ?? "").Trim();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Enter the new Year of Manufacture: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"Current: {editCar.yearOfManufacture}");
                        string newYearText = (Console.ReadLine() ?? "").Trim();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Enter the new Daily Rate (example 49.99): ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"Current: {editCar.dailyRate}");
                        string newRateText = (Console.ReadLine() ?? "").Trim();

                        //Required the tier for the vehicle
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.Write("Current Loyalty Tier: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{editCar.requiredTier}");
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"Select a new tier (or press Enter to skip)");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("1 | ");
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.Write("Bronze ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("(All Customers)");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("2 | ");
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("Silver ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("(Silver & Gold Customers Only)");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("3 | ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("Gold ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("(Gold Customers Only)");

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.Write("Enter Option: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("(1-3)");
                        Console.ResetColor();
                        string editTierInput = (Console.ReadLine() ?? "").Trim();

                        //puts all the new inputed data or skipped data together to create the editted car detail
                        string editMake = string.IsNullOrWhiteSpace(newMake) ? editCar.make : newMake;
                        string editModel = string.IsNullOrWhiteSpace(newModel) ? editCar.model : newModel;
                        string editColour = string.IsNullOrWhiteSpace(newColour) ? editCar.colour : newColour;
                        string editReg = string.IsNullOrWhiteSpace(newReg) ? editCar.registrationPlate : newReg;


                        //validates the year
                        int editYear = editCar.yearOfManufacture;
                        if (!string.IsNullOrWhiteSpace(newYearText))
                        {
                            if (!int.TryParse(newYearText, out editYear)) //converts the string to integer and provides a return value which indicates if it was successful or not
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Year must be an number");
                                Console.ResetColor();
                                Console.ForegroundColor = ConsoleColor.Red;


                                ConsoleViews.Continue();
                                Console.Clear();
                                ConsoleViews.ShowTitleBar();
                                break;
                            }
                        }


                        //validates the rate
                        decimal editRate = editCar.dailyRate;
                        if (!string.IsNullOrWhiteSpace(newRateText))
                        {
                            if (!decimal.TryParse(newRateText, out editRate)) //converts the string to integer and provides a return value which indicates if it was successful or not
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Daily must be an number (example: 49.99)");
                                Console.ResetColor();
                                Console.ForegroundColor = ConsoleColor.Red;


                                ConsoleViews.Continue();
                                Console.Clear();
                                ConsoleViews.ShowTitleBar();
                                break;
                            }
                        }

                        //validates the tier
                        string editTier = editCar.requiredTier;
                        if (!string.IsNullOrWhiteSpace(editTierInput))
                        {
                            editTier = editTierInput switch
                            {
                                "2" => "Silver",
                                "3" => "Gold",
                                _ => "Bronze"
                            };
                        }

                        //validate reg is unique


                        //LINQ + Robustness
                        //enforces the new registration plate are unique
                        //uses "Any" to check if any registration matches the "edit reg" for all other cars
                        bool regUnique = carData.cars.Any(c => c.carID != editCar.carID && string.Equals(c.registrationPlate, editReg, StringComparison.OrdinalIgnoreCase)); // compares the string using binary and ignores this case ('current car')
                        if (regUnique)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("Error: This registration plate already exists:");
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine($"({editReg})");
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }

                        //Encapsulation - the properties update the private fields)
                        //apply the changes

                        editCar.make = editMake;
                        editCar.model = editModel;
                        editCar.colour = editColour;
                        editCar.registrationPlate = editReg;
                        editCar.yearOfManufacture = editYear;
                        editCar.requiredTier = editTier;
                        editCar.dailyRate = editRate;





                        
/*                        //remove because of 26/11/2025 feedback - letting it all save after closing - data saves after closing
                        carData.SaveDataBinary(); //saves it to binary database*/

                        //saves data on exit - due to feedback
                        //to avoid a bunch of disk writes
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("| Vehicle updated sucessfully");
                        Console.ResetColor();

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("| Heres the updated Car information:");
                        Console.WriteLine("------------------------------------");
                        Console.ResetColor();

                        ConsoleViews.ShowCarBlock(editCar);
                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;
                    case "5": //edit customer password (NOT usernaame)

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("Edit Customer Password");
                        Console.WriteLine("-----------------------");
                        Console.WriteLine();
                        Console.ResetColor();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Enter the username of the customer you want to edit: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.ResetColor();
                        string editUsername = (Console.ReadLine() ?? "").Trim(); // removes any nessecary empty spaces


                        
                        if (string.IsNullOrWhiteSpace(editUsername))//checks to see if user inputted any data
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error: Username is required");
                            Console.ResetColor();


                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }


                        //LINQ
                        //FirstOrDefault + case-insesitive comparison for usernames.
                        //searches through each customer in the list- returns the first match and compares the two string and ignores the upper and lower case
                        var editCustomer = customerData.customers.FirstOrDefault(c => string.Equals(c.username, editUsername, StringComparison.OrdinalIgnoreCase));
                        if (editCustomer == null) //if no user found
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("No Customer is found with this username: ");
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine($"({editUsername})");


                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine($"Current Customer Information");
                        Console.WriteLine($"----------------------------");
                        Console.ResetColor();
                        ConsoleViews.ShowCustomerBlock(editCustomer);


                        //shows cases the current vehicle information

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Enter the new password: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine();
                        Console.ResetColor();

                        //username is shown but cant be edited - this is because it will break other parts of the code as the username is linked to certain stuff (reseveration)
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Username: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{editCustomer.username}");
                        Console.ResetColor();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Enter the new password: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        string newPasswordInput = (Console.ReadLine() ?? "").Trim();

                        string passwordValidate; //placeholdder
                        
                        //robustness
                        //validates the password
                        if (!validatePassword(newPasswordInput, out passwordValidate))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error: Password Change failed: " + passwordValidate);
                            Console.ResetColor();
                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }

                        editCustomer.password = newPasswordInput.Trim(); //trims off any extra spaces
/*
                        //remove because of 26/11/2025 feedback - letting it all save after closing - data saves after closing
                        customerData.SaveDataBinary(); //saves password change to the database*/

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Password has been changed for: {editCustomer.username}!");
                        Console.ResetColor();
                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;
                    case "6":
                        //copied from program cs // changed it to fit in here - as i forgotten to add it here

                        //Collection (reservations)
                        //LINQ - join with car data
                        //admin views all reservation in the system
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("-----------------------------");
                        Console.WriteLine("Heres a list of reservations:");
                        Console.ResetColor();

                        if (reservationData.reservations.Count == 0) //checks to see if theres any reservations data
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Theres is currently no reservations inside of the system. Please try again later!");
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;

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

                            //car info (if found)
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
*                                Recieved feedback and fixed this issue;
*                                --the system was ignoring the isActive flag which meant that admin viewing reservation did not show the true state
*                                
*                                Fix:
*                                -- updated and added the status logic to check IsActive first before it moves onto the rest of the logic
*                                -- this meant if isActive = false - the reservation is not valid anymore, this makes it labled as "Returned/Cancelled" regardless of the date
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
                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;

                    case "7":

                        //Command-Line Arguments:
                        //Shows a list of admin commands 
                        //used in program.cs
                        //admin can use command quickly without nagivating throught the menu (exammple /add-car)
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

                        break;
                    case "8":
                        //Performance Feature
                        //a dedicated menu to run performance tests
                        ShowPerformanceTestingMenu(carData, customerData, reservationData);

                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;
                    case "9":
                        //unit testing
                        //10-12-2025 - added this after tutor feedback
                        //lets admin run automatic tests check for login, reservations overlaps, loyalty discount and free cancellation rules

                        UnitTests.RunUnitTest(customerData, carData, reservationData);

                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        Console.ResetColor();

                        break;
                    case "10":
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine();
                        Console.WriteLine("Saving & Exiting out of Admin Menu.....");
                        Console.ResetColor();


                        //Data saving is handled in program.cs when user exits out the whole system
                        //only writes to binary file once - instead of after every change 
                        ConsoleViews.Continue("Press any key to go back to the main screen....");
                        return; //leaves the show() method goes back to program.cs

                    default: // the default selected option if user didnt pick any 
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine();
                        Console.WriteLine("Invalid Option: Please type the Single Numerical Number of the option you want to choose: \n <1> <2> <3> <4> <5> <6> <7> <8> <9> <10>");
                        Console.ResetColor();

                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;
                }

            }
        }
        private static bool validatePassword(string password, out string errorMessage)
        {
            //robustness
            //password rule helper for admin change
            //also user registration share the same validation logic
            errorMessage = "";
            //checks to see if it null or has any white spaces
            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Password is required";
                return false;
            }
            //checks to see if password is longer than 6 characters and contain 1 uppercase, 1 lowercase, and one number
            if (password.Length < 6 || !password.Any(char.IsUpper) || !password.Any(char.IsLower) || !password.Any(char.IsDigit))
            {
                errorMessage = "Password must be atleast 6 characters long and contain 1 uppercase, 1 lowercase, and one number";
                return false;

            }
            return true; //if password is valid
        }

        #region performance testing menu

        private static void ShowPerformanceTestingMenu(CarData carData, CustomerData customerData, ReservationData reservationData)
        {
            //Dedicated Performance Menu
            //calls all 3 performance test methods that have been inplemented inside of each data classes
            // - carData.PerformanceTestAvailableCars (caching)
            // - customerData.PerformanceTestCustomerLoyalty (search)
            // - reservationData.PerformanceTestReservations (parallel vs foreach)
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine();
                Console.WriteLine("Performance Testing Tool");
                Console.WriteLine("------------------------");
                Console.ResetColor();


                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("1");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Test Available Car Performance");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("2");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Test Customer Loyalty Performance");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("3");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Test Reservation Search Performance");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("4");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Back to Admin Menu");


                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("Select an Option(1-4): ");
                Console.ResetColor();

                string choice = (Console.ReadLine() ?? "").Trim();
                switch (choice)
                {
                    case "1": //test available car data
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine();
                        Console.WriteLine("Running Performance Test on available cars cache.....");
                        Console.ResetColor();

                        carData.PerformanceTestAvailableCars();
                        break;

                    case "2":
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine();
                        Console.WriteLine("Running Customer Loyalty Test .....");
                        Console.ResetColor();

                        customerData.PerformanceTestCustomerLoyalty();
                        break;

                    case "3":
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine();
                        Console.WriteLine("Running Reservation Search Test .....");
                        Console.ResetColor();

                        reservationData.PerformanceTestReservations();
                        break;
                    case "4":
                        //returns back to menu
                        return;
                    default: // the default selected option if user didnt pick any 
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine();
                        Console.WriteLine("Invalid Option: Please type the Single Numerical Number of the option you want to choose: \n <1> <2> <3> <4>");
                        Console.ResetColor();

                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;
                }
            }
        }


        #endregion
    }
}
