using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using VehicleRentalSystem.Classes;
using VehicleRentalSystem.Data;

namespace VehicleRentalSystem.Menus
{
    internal class CustomerMenu
    {



        /* Topics Covered in this file:
             
             Menu:
             -While loop + switch statements which handles the customer console navigation
             -keeps looping menu until they chose "save and exist"
             -Uses ConsoleViews helper methods inorder for the layout/Colour formatting stayed consistent throught the menus + seperated from the logic

             Collection + LINQ: 
             - Uses List<ReservationDetails> and List<CarInfo> to store reservations and cars
             - LINQ (Where, FirstOrDefault, Count, ToList) is used to only filter active, future and specific user reservations

             Robustness + Validation:
             - Input Validations:  Trim(), TryParse() and DateTime.TryParse() for the menu choices, IDs and dates
             This is so correct valid information is being inputted any invalid information will show an error 
             - Rules: Date checks (past dates, end before start), the owner of reservation, and stopping invalid menu options or IDs
             

             Encapsulation + Loyalty Rules:
             - Uses the LoyaltyTier system with loggedInCustomer.Tier: example MaxActiveReservations, MaxRentalLength and the rest
               so we dont have to hard code loyalty values in this menu


             Caching + Performance:
            - Uses carData.GetAvailableCarsCache() so we can reuse it instead of full scanning car collection everytime when renting

             Test Cases:
            - CTRL + F = "TEST CASE"
            to view all test cases on this file
    */


        //LOGINS;
        //JasonK Kumar2005
        //SaraVIP sara2024

        /* Important Note
         For renting; the validation for not allowing same day renting has been turned off, so you can rent same day this is just for testing and presentation showcasing 
        - I Would have it disabled outside of testing so customers cant increase their vehicle rental count when returning the vehicle as it works if the startdate is the same time as system.*/




        public static void Show(CustomerDetails loggedInCustomer, CustomerData customerData, CarData carData, ReservationData reservationData)
        {
            Console.Clear();
            ConsoleViews.ShowTitleBar();

            // login example: SaraVIP sara2024
            while (true)
            {

                //Title - Customer Menu
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("Customer Menu");
                Console.WriteLine();
                Console.WriteLine($"Logged in as: {loggedInCustomer.firstName} ({loggedInCustomer.username})");
                Console.WriteLine("----------");


                //Option 1: View all cars
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("1");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | View ALL cars"); //this show all cars regardless of loyalty tier and is rented or not

                //Option 2: View Available cars Only
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("2");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | View Available Cars Only"); //this will only show cars that they can rent


                //Option 3: Rent a vehicle
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("3");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Rent a Vehicle "); //customer rent a car

                //Option 4: Return a vehicle
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("4");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Return a Vehicle ");

                //Option 5: Cancel a future reservations
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("5");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Cancel a Future Reservation");

                //Option 6: View my profile + reservations
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("6");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | View My Profile + Reservations");

                //Option 7: Log out
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("7");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" | Save and Exit");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("Select an Option(1-7): ");
                Console.ResetColor();


                #region old menu - before we added more options and ui changes
                //Console.WriteLine();
                //Console.WriteLine("1. View ALL cars"); //this show all cars regardless of loyalty tier and is rented or not
                //Console.WriteLine("2. View Available Cars Only"); //this will only show cars that they can rent
                //Console.WriteLine("3. Rent a Vehicle (coming soon)");
                //Console.WriteLine("4. Return a Vehicle (coming soon)");
                //Console.WriteLine("5. View My Profile");
                //Console.WriteLine("6. Log Out");
                //Console.WriteLine();
                //Console.WriteLine("Select an Option(1-6): ");
                //Console.ResetColor();
                #endregion



                /*  TEST CASE: Invalid menu input
                    CONDITION: Prevent system from crashing or wrong menu navigation when user types an invalid choice
                    METHOD: Read input as a string, uses switch with a default case for anything that is not 1-7
                    RESULT: Shows an error message and returns back to the menu instead of crashing or exiting
                */

                //Reads the users input (choice) and then based of the number he put it will nagivate to that menu
                string choice = (Console.ReadLine() ?? "").Trim();
                switch (choice)
                {
                    case "1":
                        //View ALL of the cars:

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("Heres the list of ALL Cars:");
                        Console.ResetColor();

                        foreach (var car in carData.cars)
                        {
                            #region old code - moved it to consoleview so i can use function to print all this out
                            ////should add their current cars currently renting:
                            //Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
                            //Console.WriteLine(
                            //                    $"ID: {car.carID} | {car.make} {car.model} | Colour: {car.colour} | " +
                            //                    $"{car.registrationPlate} | {car.yearOfManufacture} | " +
                            //                    $"Daily Rate: £{car.dailyRate:F2} | Being Rented: {car.isVehicleRented}");
                            #endregion
                            ConsoleViews.ShowCarBlock(car); //used the function to print it out easier as i will be using this function alot
                        }
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
                        Console.ResetColor();


                        //allows you to return back to the menu
                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;

                    case "2":
                        //show cars that are not rented and in their loyalty tier.
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("Heres the list of Available Cars:");
                        Console.ResetColor();

                        bool anyAvailable = false; //checks to see if any cars is avaiable inside of the system

                        foreach (var car in carData.cars)
                        {

                            //if (car.isVehicleRented == false) //onlys shows car that arent rented
                            if (car.isVehicleRented == false && loggedInCustomer.Tier.CanAccessVehicle(car.requiredTier)) // car must not be rented + uses the current logged in user- to see if they can acess any vehicle based of the required tier.
                            {
                                anyAvailable = true; //sets the boolean to true to show that there is cars to rent.

                                #region old code before we move show car detail into a function
                                //Console.ForegroundColor = ConsoleColor.Cyan;
                                //Console.WriteLine(
                                //                  $"ID: {car.carID} | {car.make} {car.model} | Colour: {car.colour} | " +
                                //                   $"{car.registrationPlate} | {car.yearOfManufacture} | " +
                                //                   $"Daily Rate: £{car.dailyRate:F2}");
                                #endregion
                                ConsoleViews.ShowCarBlock(car); // gets the function from consoleview class system and it shows you the car information 
                            }
                        }

                        if (!anyAvailable) //if false - it shows that theres no vehicles to rent out + prints out error message
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Sorry, there is no available cars that are available to rent right now.");
                            Console.Write($"Your current loyalty tier is: ");
                            ConsoleViews.TierColour(loggedInCustomer.loyaltyTier, line: true); // gets function from consoleview class - to automatically change the colour of the text based on the logged in customer loyalty tier.
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
                            Console.ResetColor();
                        }

                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;

                    case "3":
                        //rent a vehicle
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("Rent Vehicle");
                        Console.WriteLine("------------");







                        /*  TEST CASE: Successful rental within the tier rules
                            CONDITION: Customer with Silver tier rent a car they can access for 3 days (within max days)
                            METHOD: Enter valid start/end dates, select a car id from the available list, confirm with "Y"
                            RESULT: Reservation is created with the correct total (including tier discount) and the car is marked
                                    as rented if dates include today
                                    - receipt shows the correct duration + pricing
                        */



                        /*  TEST CASE: Customer has too many active reservation
                            CONDITION: Makes sure that the loyatly tier rules are enforced (max active rentals per tier)
                            METHOD: Count active reservations for this customers and compares it with the tier limit
                            RESULT: If the limit has reached, it blocks the new booking and shows a error message instead of overbooking.
                        */



                        //checks to see if user has max active reservation based off the loyalty system
                        //added this because of feedback for adding more perks to inheritance loyalty system
                        int resActive = reservationData.CountActiveRes(loggedInCustomer.username); //assigns interger value to resActive - based on the number of reservations inside of the reservation database(using the count active function) for current logged in user.
                        int maxLimit = loggedInCustomer.Tier.MaxActiveReservations; //assign the number of max limit they can have for active reservation - based of the current logged in user - current tier.
                        if (resActive >= maxLimit)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Error: You have reached your limit for max active reservations limit. Have a look at your profile to see your reservations!");
                            Console.Write($"Your current loyalty tier only allows: ");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            ConsoleViews.TierColour($"{maxLimit} active reservation(s)");
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break; // restarts it back to menu
                        }


                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Enter the rental start and end date");
                        Console.ResetColor();




                        //get user to input the dates they want to reserve car
                        //i added this improvement as the date i had orignally had already past so i made it dynamically update with the system time instead
                        string exampleStartDate = DateTime.Today.ToString("dd/MM/yyyy");
                        string exampleEndDate = DateTime.Today.AddDays(2).ToString("dd/MM/yyyy");
                        DateTime startDate = ReadDate($"Enter START date (e.g {exampleStartDate}): ");
                        DateTime endDate = ReadDate($"Enter END date (e.g {exampleEndDate}): ");
                        #region date validation



                        /*  TEST CASE: Invalid rental date
                         *  - Start date in the past
                         *  - End date in the past
                         *  - End date before the Start date
                            CONDITION: Stops the user from making bad date inputs or inconsistent bookings
                            METHOD: Compares the inputted dates with the system todays date and each other
                            RESULT: On any invalid conditions it shows an error message and returns back to the menu
                        */

                        if (startDate < DateTime.Today) // this is a validation so startDate cant be in the past (real-world time)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Error: Start Date cannot be in the past. Please try again!");
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break; // restarts it back to menu
                        }


                        if (endDate < DateTime.Today) // this is a validation so endDate cant be in the past (real-world time)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Error: End Date cannot be in the past. Please try again!");
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break; // restarts it back to menu
                        }

                        //this is enable for presentation purposes ( so i can show the renting system working and other features) - but i would have it disabled so you cannot book the same date
                        //if (startDate == DateTime.Today) // we can only set rentals for the future - not same day booking
                        //{
                        //    Console.ForegroundColor = ConsoleColor.Red;
                        //    Console.WriteLine();
                        //    Console.WriteLine("Error: You cannot book on the same day. Please pick a future date");
                        //    Console.ResetColor();

                        //    ConsoleViews.Continue();
                        //    Console.Clear();
                        //    ConsoleViews.ShowTitleBar();
                        //    break; // restarts it back to menu
                        //}

                        if (endDate < startDate) //make sures not to allow the user to set the enddate before the startdate.
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Error: end date cannot be before the start date. Please try again!");
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break; // restarts it back to menu

                        }

                        #endregion


                        /*  TEST CASE: Rental days exceeds the tier's rental days rule
                            CONDITION: Enforces the max rental length per loyalty tier rule
                            METHOD: Calculate total days and compare against tier's MaxRentalLengthDays
                            RESULT: If it goes over the limit it stops it from getting booked and shows an error message with the loyatly tier max rental days limit
                        */


                        int daysRental = (int)(endDate - startDate).TotalDays + 1;

                        int maxDaysLimit = loggedInCustomer.Tier.MaxRentalLengthDays;

                        if (daysRental > maxDaysLimit)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Error: You have exceeded your maximum rental length.");
                            Console.Write($"Your current loyalty tier only allows rental up to: ");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            ConsoleViews.TierColour($"{maxDaysLimit} days(s)");
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break; // restarts it back to menu
                        }




                        /*  TEST CASE: Overlapping reservations / double booking
                            CONDITION: Prevents the same car from being booked twice for same dates
                            METHOD: Filters the car by not currently rented, tier access and no overlapping reservations
                            RESULT: If another booking exists for those dates, the car is not shown as available
                        */


                        //filters  - using loyatly rule - the logged in customer loyalty tier allows them to access certain vehicle - and if the vehicle rental is not currently rented or has no overlapping reservation 
                        //adds it to list

                        var cacheCarsAvailable = carData.GetAvailableCarsCache(); //uses the cache base list of available cars - instead of having to scan the full cars list every time 
                        //this way it quicker if there loads of car data
                        List<CarInfo> carsAvailable = cacheCarsAvailable.AsParallel().Where(car => loggedInCustomer.Tier.CanAccessVehicle(car.requiredTier) && !car.isVehicleRented && !reservationData.alreadyReserved(car.carID, startDate, endDate)).ToList();


                        if (carsAvailable.Count == 0) //checks to see if customer can rent any cars
                        {

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Sorry, there is no available cars that are available to rent right now.");
                            Console.Write($"Your current loyalty tier is: ");
                            ConsoleViews.TierColour(loggedInCustomer.loyaltyTier, line: true);
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }


                        //shows availabe cars
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("Heres the list of Available Cars for your dates:");
                        Console.ResetColor();
                        foreach (var car in carsAvailable)
                        {
                            ConsoleViews.ShowCarBlock(car);
                        }
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
                        Console.ResetColor();


                        //gets the car id from user input
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("Enter the Car ID you want to rent out: ");
                        Console.ResetColor();



                        /*  TEST CASE: Invalid + non-numeric CarID
                            CONDITION: Prevent system from crashing when users types an invalid car ID or types a letter
                            METHOD: Uses int.TryParse and checks the ID exists in carsAvailable
                            RESULT: On invlid input it shows an error message and returns back to the menu instead of crashing or exiting
                        */



                        string inputID = (Console.ReadLine() ?? "").Trim();
                        if (!int.TryParse(inputID, out int selectedCarID))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Invalid ID. You must type in the correct numerical car ID number shown in the list");
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }


                        /*  TEST CASE: Car ID is not in the available list
                            CONDITION: Prevent users from renting cars that aren't available or doesn't exist
                            METHOD: Uses the ID to search inside of carsAvalilable
                            RESULT: If car not found it shows an error message and returns back to menu
                        */

                        CarInfo selectedCar = carsAvailable.FirstOrDefault(c => c.carID == selectedCarID); //returns the first element that meets the condition
                        if (selectedCar == null) // this checks to see if the car id is in the list if not it returns an error message
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Invalid ID. This car ID does not exist in your list");
                            Console.ResetColor();


                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }

                        //calculates rental price with loyalty discount

                        decimal orignalDailyRate = selectedCar.dailyRate; // original rate
                        decimal discountMultipler = loggedInCustomer.Tier.DiscountMultiplier; // assigns the discount multipler based of the current user loyalty tier - that is logged in - (1.00 - 0.90 - 0.75)
                        decimal discountedDailyRate = loggedInCustomer.Tier.calcDiscountedDailyRate(orignalDailyRate);                                                                                       //
                        decimal totalCost = loggedInCustomer.Tier.calcTotalCost(orignalDailyRate, daysRental); // calculates the total cost by the days they are renting it out for

                        //Receipt
                        #region Receipt

                        //User/Car/Tier
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine();
                        Console.WriteLine("Receipt: Reservation Summary");
                        Console.WriteLine("----------------------------");
                        Console.ResetColor();
                        //
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Customer: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write($"{loggedInCustomer.firstName} {loggedInCustomer.lastName} ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"({loggedInCustomer.username})");
                        Console.ResetColor();
                        //
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Car: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write($"{selectedCar.make} {selectedCar.model} ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"({selectedCar.registrationPlate})");
                        Console.ResetColor();
                        //
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Tier: ");
                        ConsoleViews.TierColour(loggedInCustomer.loyaltyTier);


                        //Rental Date
                        //start date
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Start Date: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{startDate:dd:MM:yyyy}"); // writes out the date and time in the DAY/MONTH/YEAR format
                        Console.ResetColor();
                        //end date
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("End Date: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{endDate:dd:MM:yyyy}"); // writes out the date and time in the DAY/MONTH/YEAR format
                        Console.ResetColor();
                        //duration 
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("Rental Duration: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{daysRental} day(s)");
                        Console.ResetColor();

                        //Invoice
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Daily Rate (base): ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"£{orignalDailyRate:F2}"); // prints it out in the decimial format (eg (£)49.99)
                        Console.ResetColor();
                        //
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Loyalty Discount Rate: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"x {discountMultipler:F2}");
                        Console.ResetColor();
                        //
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Daily Rate (after Tier Discount): ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"£{discountedDailyRate:F2}");
                        Console.ResetColor();
                        //total cost
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"Total Cost: ");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"£{totalCost:F2}");
                        Console.ResetColor();

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Confirm Rental Booking (Y/N): ");
                        Console.ResetColor();

                        #endregion

                        string confirmRental = (Console.ReadLine() ?? "").Trim().ToUpperInvariant(); // gets the user choice 
                        if (confirmRental != "Y")
                        {
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.WriteLine();
                            Console.WriteLine("Rental Reservation Cancelled");
                            Console.ResetColor();


                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }


                        //this will save the reservation
                        var reservation = reservationData.addReservation(selectedCar.carID, loggedInCustomer.username, startDate, endDate, orignalDailyRate, totalCost);

                        //marks the car as rented only if the booking covers todays date (system date)

                        if (startDate <= DateTime.Today && endDate >= DateTime.Today)
                        {
                            selectedCar.isVehicleRented = true; //future bookins stays false //same day booking becomes true#

                            carData.refreshAvailableCarCache(); //clears the cache - after status has been changed

                        }
                        //json
                        //carData.SaveData();


                        //Removed cuz of 26/11 feedback
                        //carData.SaveDataBinary();

                        //DONE - going to add it so when the the rental is completed it auto increment customers vehicleRentalCount - so loyalty tiers are based on completed rentals not booked:


                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine();
                        Console.WriteLine("Rentals Reservation Booked!");
                        Console.WriteLine($"Your reservations ID is: {reservation.reservationID}");
                        Console.ResetColor();

                        //finished with the menu
                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;

                    case "4":
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("Return Vehicle");
                        Console.WriteLine("--------------");
                        Console.ResetColor();




                        /*  TEST CASE: Successful vehicle return
                            CONDITION: Customer has an active reservations that has already started
                            METHOD: Selects the reservation ID and confirms with "y"
                            RESULT: Reservation is ended (isActive = false)
                                    - car.IsVehicleRented = false
                                    - vehicleRentedCount increments if the rental had started
                                    - receipt is shown
                        */


                        //gets all the active reservation for current user - that only started

                        List<ReservationDetails> myReservation = reservationData.getCustomerReservation(loggedInCustomer.username).Where(r => r.startDate <= DateTime.Today).ToList(); // this goes through the reservation list based of username and assigns it myReservation - only gets the vehicle that aint future reservations

                        if (myReservation.Count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("You currently don't have any active reservation that has started: No car to return");
                            Console.ResetColor();


                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;

                        }

                        //display active reservations with the car
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine();
                        Console.WriteLine("| Your Active Reservations:");
                        Console.WriteLine("-------------------------");
                        Console.ResetColor();

                        //foreach to loop through car data to get car that linked with this reservation

                        foreach (var res in myReservation)
                        {
                            //goes through user current reservations

                            CarInfo car = carData.cars.FirstOrDefault(c => c.carID == res.carID); //uses car id to find the linked car to the reservations

                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("-------------------------------------------------");
                            Console.ResetColor();

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Reservation ID: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{res.reservationID}"); // writes out the id of car 

                            if (car != null) //if it does not equal to null (empty) then its found the car and then prints out the details of vehicle
                            {
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"| Car: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write($"{car.make} {car.model} ");
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine($"({car.registrationPlate})");
                            }
                            else // if car isnt found it prints out the car id - just a back up option
                            {
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"| Car ID: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write(res.carID);
                            }

                            //Rental Date
                            //start date
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write("| Start Date: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{res.startDate:dd:MM:yyyy}"); // writes out the date and time in the DAY/MONTH/YEAR format
                            Console.ResetColor();
                            //end date
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write("| End Date: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{res.endDate:dd:MM:yyyy}"); // writes out the date and time in the DAY/MONTH/YEAR format
                            Console.ResetColor();

                            //total cost
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Total Cost: ");
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"£{res.totalCost:F2}");
                            Console.ResetColor();
                        }


                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("-------------------------------------------------");
                        Console.ResetColor();

                        //asks the user which reservation they would like to return


                        Console.ForegroundColor = ConsoleColor.Cyan; 
                        Console.WriteLine();
                        Console.Write("Enter the ID of the reservation you would like to return: "); // asking the user to input the id 
                        Console.ResetColor();

                        /*  TEST CASE: Invalid Reservation ID when returning
                         CONDITION: Validates user input for reservation selection
                         METHOD: Tryparse to interger and rejects invalid value with an error message
                         RESULT: On bad input doesnt return the vehicle and sends the user back to menu
                     */

                        string input = (Console.ReadLine() ?? "").Trim(); //trims off any accidental spaces
                        if (!int.TryParse(input, out int resID)) //it passes the string input through and returns out with a interger value. 
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Invalid ID. You must type in the correct numerical reservation ID number shown in the list"); //prints error if the user does not enter a  numerical value
                            Console.ResetColor();


                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }


                        /*  TEST CASE: Reservation ID is not found in the User's active reservation
                             CONDITION: Makes sure that the customer can only return their own active reservations
                             METHOD: Searches for reservation inside of myReservations for the user
                             RESULT: If the id is not found it shows an error message and does not save any changes or modify data
                            */

                        ReservationDetails resSelected = myReservation.FirstOrDefault(r => r.reservationID == resID); //returns the first element that meets the condition
                        if (resSelected == null) // if user does not select a correct id - then it prints out error code
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Invalid ID. This res ID does not exist in your list");
                            Console.ResetColor();

                            //finished with the menu
                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;

                        }

                        //confirms the user decision 


                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Are you sure you want to RETURN this vehicle? (Y/N): ");
                        Console.ResetColor();

                        string confirmReturn = (Console.ReadLine() ?? "").Trim().ToUpperInvariant(); // gets the user confirm choice
                        if (confirmReturn != "Y")  //if user does not input 'y' (yes to return) it cancels the return
                        {
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.WriteLine();
                            Console.WriteLine("Return Cancelled"); //prints out cancel return
                            Console.ResetColor();


                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }

                        //marks the reseveration as ended

                        bool resEnded = reservationData.endReservation(resSelected.reservationID); // uses the function that was created and ends the selected reservation - and assigns it to the boolean
                        if (!resEnded) //if user cannot end the reserations prints out error message (just a backup) 
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Error: Could not end this reservation. Please try again later!");
                            Console.ResetColor();

                            //finished with the menu
                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }


                        //marks the car as no longer rented 
                        // car details
                        CarInfo carReturned = carData.cars.FirstOrDefault(c => c.carID == resSelected.carID);
                        if (carReturned != null)
                        {
                            carReturned.isVehicleRented = false; // changes it from 'True' (is vehicle is rented) to 'false' (not currently rented/or has been returned)
                            /*                            // carData.SaveData(); //saves it back to the database for car data json
                                                        //Removed cuz of 26/11 feedback
                                                        //carData.SaveDataBinary();*/

                            carData.refreshAvailableCarCache(); //clears the cache - after status has been changed

                        }


                        if (resSelected.startDate <= DateTime.Today) //saves it to the database
                        {

                            //increases the customers vehicle rental count and update loyalty tier after completed rentals
                            loggedInCustomer.vehiclesRentedCount++; //adds one to count - for loggedd in customer

                            //old json file saving
                            //customerData.saveData(); //saves data to the database

/*                            //Removed cuz of 26/11 feedback
                            //feedback (binary saving)
                            //customerData.SaveDataBinary();*/
                        }


                        #region receipt
                        //Receipt 
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine();
                        Console.WriteLine("| Receipt: Reservation Summary");
                        Console.WriteLine("------------------------------");
                        Console.ResetColor();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"| Reservation ID: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{resSelected.reservationID}"); // writes out the id of car 



                        if (carReturned != null)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Car: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write($"{carReturned.make} {carReturned.model} ");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"({carReturned.registrationPlate})");
                            Console.ResetColor();

                        }

                        //start date
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("| Start Date: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{resSelected.startDate:dd:MM:yyyy}"); // writes out the date and time in the DAY/MONTH/YEAR format
                        Console.ResetColor();
                        //end date
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("| End Date: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{resSelected.endDate:dd:MM:yyyy}"); // writes out the date and time in the DAY/MONTH/YEAR format
                        Console.ResetColor();

                        //total cost
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"| Total Paid: ");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"£{resSelected.totalCost:F2}");
                        Console.ResetColor();

                        #endregion

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine();
                        Console.WriteLine("Vehicle has been returned successfully!");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"| Reservation: ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write($"{resSelected.reservationID} ");
                        Console.Write($"Is now closed. ");
                        Console.ResetColor();

                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();

                        break;
                    case "5":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine();
                        Console.WriteLine("| Cancel Future Reservations:");
                        Console.WriteLine("-----------------------------");
                        Console.ResetColor();




                        /*  TEST CASE: Successful future reservation cancellation
                            CONDITION:
                                      - Customer has at least one future reservations that hasnt started (startDate > Today) 
                                      - Cancellation happens before the reservation starts
                            METHOD: 
                                    1 - Displays future reservations for logged-in customers
                                    2 - Customers enter a valid reservation ID from the list
                                    3 - Customer confirms cancellation with "Y"
                            RESULT: 
                                    - System checks loyalty tier rules:
                                        - if within the free cancellation window = £0 fee shown
                                        - if outside = cancellation fee is calculated by tier rules
                                    - Reservation is ended (isActive = False)
                                    - car.IsVehicleRented is updated to false
                                    - updated future reservations list on next view
                                    - shows cancellation receipt summary
                        */




                        var futureRes = reservationData.getCustomerReservation(loggedInCustomer.username).Where(f => f.startDate > DateTime.Today).ToList(); //this gets future reservation from logged in customer - and puts it to list

                        if (futureRes.Count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("You have no future reservations to cancel!");
                            Console.ResetColor();

                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine();
                        Console.WriteLine("| Your Future Reservations:");
                        Console.WriteLine("--------------------------");
                        Console.ResetColor();

                        foreach (var res in futureRes)
                        {
                            CarInfo car = carData.cars.FirstOrDefault(c => c.carID == res.carID);

                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine("-------------------------------------------------");
                            Console.ResetColor();

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Reservation ID: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{res.reservationID}"); // writes out the id of car 

                            if (car != null)
                            {
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"| Car: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write($"{car.make} {car.model} ");
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine($"({car.registrationPlate})");
                                Console.ResetColor();
                            }

                            else //if car is not found
                            {
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"| Car ID: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write(res.carID);
                            }

                            //start date
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write("| Start Date: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{res.startDate:dd:MM:yyyy}"); // writes out the date and time in the DAY/MONTH/YEAR format
                            Console.ResetColor();
                            //end date
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write("| End Date: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{res.endDate:dd:MM:yyyy}"); // writes out the date and time in the DAY/MONTH/YEAR format
                            Console.ResetColor();

                            //total cost
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"| Total Cost: ");
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"£{res.totalCost:F2}");
                            Console.ResetColor();
                        }

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("-------------------------------------------------");
                        Console.ResetColor();



                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine();
                        Console.Write("Enter the ID of the reservation you would like to cancel: "); // asking the user to input the id 
                        Console.ResetColor();


                        /*  TEST CASE: Invalid Reservation ID when cancelling
                             CONDITION: Validates user input for cancellation selection
                             METHOD: Tryparse to interger and rejects invalid value with an error message
                             RESULT: Does not cancel reservation unless a valid numeric id is provided
                            */

                        string cancelInput = (Console.ReadLine() ?? "").Trim();
                        if (!int.TryParse(cancelInput, out int cancelFResID))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Invalid ID. You must type in the correct numerical reservation ID number shown in the list");
                            Console.ResetColor();


                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }

                        /*  TEST CASE: Reservation ID not found in future list
                             CONDITION: Make sures customer can only cancel their own future bookings
                             METHOD: searches inside of futureRes for the inputted id
                             RESULT: If ID is not found shows an error message and keeps all the reservation unchaanged
                            */

                        var cancelFRes = futureRes.FirstOrDefault(r => r.reservationID == cancelFResID); 
                        if (cancelFRes == null)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Invalid ID. This reservation does not exist in your list");
                            Console.ResetColor();

                            //finished with the menu
                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;

                        }

                        //confirms the user decision 


                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Are you sure you want to CANCEL this vehicle? (Y/N): ");
                        Console.ResetColor();

                        string confirmCancel = (Console.ReadLine() ?? "").Trim().ToUpperInvariant(); // gets the user choice 
                        if (confirmCancel != "Y")
                        {
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.WriteLine();
                            Console.WriteLine("Stopped cancelling");
                            Console.ResetColor();


                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;
                        }

                        //uses the loyalty free cancel perk

                        bool freeCancel = loggedInCustomer.Tier.hasFreeCancellation(DateTime.Today, cancelFRes.startDate); // checks to see if it within the time frame for the free cancellation - greater than 0 means bronze cant get free cancellation


                        if (freeCancel)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write($"This cancellations is FREE because of your loyalty tier!");
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            Console.Write($"Loyalty Tier: ");
                            ConsoleViews.TierColour(loggedInCustomer.loyaltyTier, line: true);
                            Console.ResetColor();
                        }

                        else //if car is not found
                        {
                            decimal percentFee = loggedInCustomer.Tier.CancellationFee; //gets the fee percantage from loyalty tier system - (bronze/silver/gold)
                            decimal cancelFee  = loggedInCustomer.Tier.calcCancellationFee(cancelFRes.totalCost, DateTime.Today, cancelFRes.startDate); // uses the math object class to be able to round it 2 decimal places. - get total cost then times it by fee percent
                            
                            
                            //only applies this message to gold and silver as bronze dont have free cancellation fee
                            if (loggedInCustomer.loyaltyTier == "Gold" || loggedInCustomer.loyaltyTier == "Silver")
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("You are outside your free cancellation window");
                                Console.ResetColor();
                            }

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"Cancellation fee rate: ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{percentFee * 100:F0}% of the total rental cost");
                            Console.ResetColor();

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write($"Estimated Cancellation fee: ");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"£{cancelFee:F2}");
                            Console.ResetColor();

                        }

                        //marks the reseveration as ended (cancelled):
                        bool cancelled = reservationData.endReservation(cancelFRes.reservationID); // uses the function that was created and ends the selected reservation - and assigns it to the boolean
                        if (!cancelled)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine("Error: Could not cancel this reservation. Please try again later!");
                            Console.ResetColor();

                            //finished with the menu
                            ConsoleViews.Continue();
                            Console.Clear();
                            ConsoleViews.ShowTitleBar();
                            break;

                        }

                        //marks the car as no longer rented 
                        // car details
                        CarInfo carCancelled = carData.cars.FirstOrDefault(c => c.carID == cancelFRes.carID);
                        if (carCancelled != null)
                        {
                            carCancelled.isVehicleRented = false; // changes it from 'True' (is vehicle is rented) to 'false' (not currently rented/or has been returned)
                            /*                            //removed cause of 26/11 feedback
                                                        //carData.SaveData(); //saves it back to the database for car data
                                                        //carData.SaveDataBinary();*/

                            carData.refreshAvailableCarCache(); //clears the cache - after status has been changed

                        }

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine();
                        Console.WriteLine("Future reservations has been cancelled sucessfully!");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"Reservation: ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write($"{cancelFRes.reservationID} ");
                        Console.Write($"Has been cancelled. ");
                        Console.ResetColor();

                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();


                        break;

                    case "6"://view profile
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine();
                        Console.WriteLine("| My Profile");
                        Console.WriteLine("------------");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"| Name: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{loggedInCustomer.firstName} {loggedInCustomer.lastName}");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"| Username: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{loggedInCustomer.username}");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"| Password: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{loggedInCustomer.password}");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"| Cars rented (lifetime): ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"{loggedInCustomer.vehiclesRentedCount}");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"| Loyalty Tier: ");
                        ConsoleViews.TierColour(loggedInCustomer.loyaltyTier, line: true);
                        Console.ResetColor();


                        var myActiveRes = reservationData.getCustomerReservation(loggedInCustomer.username);

                        if (myActiveRes.Count > 0)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine();
                            Console.WriteLine($"| Reservation Status: "); // writes out the date and time in the DAY/MONTH/YEAR format
                            Console.ResetColor();

                            foreach (var res in myActiveRes)
                            {
                                CarInfo car = carData.cars.FirstOrDefault(c => c.carID == res.carID); //gets the car data
                                Console.ForegroundColor = ConsoleColor.DarkCyan;
                                Console.WriteLine ("-------------------------------------------------");
                                Console.ResetColor();

                                //shows reservation ID
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write("| Reservation ID: ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.WriteLine($"{res.reservationID}");

                                //show car info

                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write("| Car: ");
                                Console.ForegroundColor = ConsoleColor.White;

                                if (car != null)
                                {
                                    Console.Write($"{car.make} {car.model} ");
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine($"({car.registrationPlate})");
                                    Console.ResetColor();
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Cyan;
                                    Console.Write("| Car ID: ");
                                    Console.ForegroundColor = ConsoleColor.White;
                                    Console.WriteLine($"{res.carID}");
                                }
                                Console.ResetColor();
                                //shows the start date - end date for reservastions
                                if (res.startDate > DateTime.Today)
                                {
                                    int dayTimer = (res.startDate - DateTime.Today).Days;
                                    Console.ForegroundColor = ConsoleColor.Cyan;
                                    Console.Write("| Future Reservations ");
                                    Console.ForegroundColor = ConsoleColor.White;
                                    Console.Write("-- Starts in: ");
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine($"{dayTimer} day(s)");
                                }
                                else if (res.endDate >= DateTime.Today)
                                {
                                    int dayTimer = (res.endDate - DateTime.Today).Days;
                                    if (dayTimer == 0) //if i didnt add this if statement inside of else if (the daytimer == 0, when it eventually hits 0 days left remaining ( it would display as 'Ends in 0 days',)
                                    {
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        Console.ForegroundColor = ConsoleColor.Cyan;
                                        Console.Write("| Currently Renting: ");
                                        Console.ForegroundColor = ConsoleColor.White;
                                        Console.WriteLine("Ends Today!"); // this is just better visual - instead of having it says 'ends in 0 days'
                                        Console.ResetColor();
                                    }
                                    else
                                    {
                                        Console.ForegroundColor = ConsoleColor.Cyan;
                                        Console.Write("| Currently Renting ");
                                        Console.ForegroundColor = ConsoleColor.White;
                                        Console.Write("- Ends in: ");
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        Console.WriteLine($"{dayTimer} day(s)");
                                    }
                                }

                                Console.ResetColor();
                            }
                        }

                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("-------------------------------------------------");
                        Console.ResetColor();

                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();

                        break;
                    case "7":
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine();
                        Console.WriteLine("Saving & Exiting out of Customer Menu.....");
                        Console.ResetColor();
                        return; //leaves the show() method goes back to program.cs

                    default: // the default selected option if user didnt pick any 
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine();
                        Console.WriteLine("Invalid Option: Please type the Single Numerical Number of the option you want to choose <1> <2> <3> <4> <5> <6> <7>");
                        Console.ResetColor();

                        ConsoleViews.Continue();
                        Console.Clear();
                        ConsoleViews.ShowTitleBar();
                        break;


                }

            }
        }


        private static DateTime ReadDate(string prompt)
        {
            /* TEST CASE: Invalid Date format + bad date input
               CONDITION: Makes the user enters a valid + parseable date
               METHOD: Loops until DateTime.TryParse - shows the inputted invalid value back to the user
               RESULT: Bad input (eg Letters + wrong format) shows an error message and asks user to input a valid date again
            */

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(prompt);
                Console.ResetColor();

                string dateInput = (Console.ReadLine() ?? "").Trim();
                if (DateTime.TryParse(dateInput, out DateTime date))
                {
                    return date.Date;


                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Invalid date '{dateInput}': Please try again (e.g. {DateTime.Today.ToString("dd/MM/yyyy")})");
                Console.ResetColor();
            }
        }
    }
}