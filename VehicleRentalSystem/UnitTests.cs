using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleRentalSystem.Loyalty;
using VehicleRentalSystem.Classes;
using VehicleRentalSystem.Data;

namespace VehicleRentalSystem
{
    internal static class UnitTests
    {

        /*UNIT TESTING
         
        Admin can run a Unit Test to check if the core features are working:
        - Login Validation
        - Reservation overlap detection
        - Loyalty discount cost calculation
        - Free cancellation rules based on tier

        - Admin can run these test by

        using argument
        - VehicleRentalSystem.exe --admin admin <password> /Unit-Test
        
        or

        using admin interactive menu
        - VehicleRentalSystem.exe --admin admin <password>
        - Menu 9
         */


        //ADDED Unit Testing (after tutor feedback - 10/12/2025 - after i done my presentation)


        public static void RunUnitTest(CustomerData customerData,CarData carData, ReservationData reservationData)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine();
            Console.WriteLine("Unit Test Starting");
            Console.WriteLine("------------------");
            Console.ResetColor();
            Console.WriteLine();


            //used to check if all the Unit Test has passed

            bool allUnitTestPassed = true;

            //1 - Login Test
            Console.ForegroundColor = ConsoleColor.White;
            bool isLoginValid = TestLoginSuccess(customerData);
            ShowResult("Login success (correct Username and Password)", isLoginValid);
            if (!isLoginValid)
            {
                allUnitTestPassed = false;
            }

            Console.ForegroundColor = ConsoleColor.White;
            bool isLoginInvalid = TestLoginFailed(customerData);
            ShowResult("Login wrong password should fail", isLoginInvalid);
            if (!isLoginInvalid)
            {
                allUnitTestPassed = false;
            }

            //2 - Reservation Overlap Test
            Console.ForegroundColor = ConsoleColor.White;
            bool isOverlapTrue = TestOverlapTrue(reservationData);
            ShowResult("Overlap reservation found (should find overlap)", isOverlapTrue);
            if (!isOverlapTrue)
            {
                allUnitTestPassed = false;
            }

            Console.ForegroundColor = ConsoleColor.White;
            bool isOverlapFalse = TestOverlapFalse(reservationData);
            ShowResult("Overlap reservation is not found (should not find overlap)", isOverlapFalse);
            if (!isOverlapFalse)
            {
                allUnitTestPassed = false;
            }

            //3 - Loyalty discount cost test
            Console.ForegroundColor = ConsoleColor.White;
            bool isDiscountCorrect = TestLoyaltyCost();
            ShowResult("Loyalty discount total cost (Bronze/Silver/Gold)", isDiscountCorrect);
            if (!isDiscountCorrect)
            {
                allUnitTestPassed = false;
            }

            //4 - Free cancellation rule test
            Console.ForegroundColor = ConsoleColor.White;
            bool isCancellationCorrect = TestFreeCancellation();
            ShowResult("Free cancellation rules + fees", isCancellationCorrect);
            if (!isCancellationCorrect)
            {
                allUnitTestPassed = false;
            }
            Console.ResetColor();


            //Result 
            Console.WriteLine();
            Console.ForegroundColor = allUnitTestPassed ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(allUnitTestPassed ? "All Unit Test PASSED" : "Some Unit Test FAILED - listed above");
            Console.ResetColor();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("----------------");
            Console.WriteLine("Unit Test Ending");
            Console.ResetColor();
            Console.WriteLine();

        }


        //output the result for each test in the same format
        private static void ShowResult(string UnitTestName, bool hasPassed)
        {
            Console.WriteLine();
            Console.Write("| " + UnitTestName + ": ");
            if (hasPassed)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("PASSED");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("FAILED");
            }
            Console.ResetColor();
        }


        #region Login Test
        private static bool TestLoginSuccess(CustomerData customerData)
        {
            //Creates a dummy customer for testing
            var testCust = new CustomerDetails
            {

                username = $"UnitTestUser",
                password = $"UnitTestPassword123",
                firstName = $"Unit",
                lastName = $"Test",
                vehiclesRentedCount = 0
            };
            testCust.updateLoyaltyTier(); // updates dummy loyalty tier
            customerData.customers.Add(testCust); //adds it to the object list

            try
            {
                CustomerDetails loggedInUser;
                //validate the test login details
                bool result = customerData.validateLogin("UnitTestUser", "UnitTestPassword123", out loggedInUser);
                
                //validate that test account login was successful
                if (!result) return false;
                if (loggedInUser == null) return false;
                if (loggedInUser.username != "UnitTestUser") return false;

                return true;
            }
            finally
            {
                customerData.customers.Remove(testCust); //removes the test customer from the object list so it doesnt save to the database
            }
        }


        private static bool TestLoginFailed(CustomerData customerData)
        {
            //Creates a dummy customer for testing
            var testCust = new CustomerDetails
            {

                username = $"UnitTestUser2",
                password = $"UnitTestPassword1234",
                firstName = $"Unit",
                lastName = $"Test2",
                vehiclesRentedCount = 0
            };
            testCust.updateLoyaltyTier(); // updates dummy loyalty tier
            customerData.customers.Add(testCust); //adds it to the object list

            try
            {
                CustomerDetails loggedInUser;
                //validate the test login details
                bool result = customerData.validateLogin("UnitTestUser2", "INCORRECTPASSWORD", out loggedInUser);
                return result == false; //wrong password should always retrn false

            }
            finally
            {
                customerData.customers.Remove(testCust); //removes the test customer from the object list so it doesnt save to the database
            }
        }

        #endregion

        #region Reservation Overlap Test

        //checks that overlapping dates are correctly detected
        private static bool TestOverlapTrue(ReservationData reservationData)
        {
            //creates a backup of the current reservations data
            //so it doesnt mess with the program
            List<ReservationDetails> originalList = reservationData.reservations;
            reservationData.reservations = new List<ReservationDetails>();


            try
            {
                int carId = 99;

                //Existing reservations for testing overlap: 1 December to 5 December

                DateTime existingStartDate = new DateTime(2025, 12, 1);
                DateTime existingEndDate = new DateTime(2025, 12, 5);
                decimal dailyRate = 50m;
                int rentalDays = (existingEndDate - existingStartDate).Days;
                decimal totalCost = dailyRate * rentalDays;

                //adds dummy reservation data
                reservationData.addReservation(
                    carId,
                    "TestOverlapUser",
                    existingStartDate,
                    existingEndDate,
                    dailyRate,
                    totalCost
                    );



                //new reservation that Overlaps: 3 December to 7 December
                DateTime newStartDate = new DateTime(2025, 12, 3);
                DateTime newEndDate = new DateTime(2025, 12, 7);

                bool checkOverlapping = reservationData.alreadyReserved(carId, newStartDate, newEndDate);

                //expected result = if there is an overlap = true
                return checkOverlapping == true;
            }
            finally
            {
                reservationData.reservations = originalList; //reverts back to old original list after test is finally done 
                //so the reservation can work properly 
            }
        }



        //checks that non-overlapping dates are not detected as overlapping
        private static bool TestOverlapFalse(ReservationData reservationData)
        {
            //creates a backup of the current reservations data
            //so it doesnt mess with the program
            List<ReservationDetails> originalList = reservationData.reservations;
            reservationData.reservations = new List<ReservationDetails>();


            try
            {
                int carId = 100;

                //Existing reservations for testing overlap: 1 December to 5 December

                DateTime existingStartDate = new DateTime(2025, 12, 1);
                DateTime existingEndDate = new DateTime(2025, 12, 5);
                decimal dailyRate = 50m;
                int rentalDays = (existingEndDate - existingStartDate).Days;
                decimal totalCost = dailyRate * rentalDays;

                //adds dummy reservation data
                reservationData.addReservation(
                    carId,
                    "TestNoOverlapUser",
                    existingStartDate,
                    existingEndDate,
                    dailyRate,
                    totalCost
                    );



                //new reservation that does not Overlaps: 6 December to 10 December
                DateTime newStartDate = new DateTime(2025, 12, 6);
                DateTime newEndDate = new DateTime(2025, 12, 10);

                bool checkOverlapping = reservationData.alreadyReserved(carId, newStartDate, newEndDate);

                //expected result = if there is not an overlap = false
                return checkOverlapping == false;
            }
            finally
            {
                reservationData.reservations = originalList; //reverts back to old original list after test is finally done 
                //so the reservation can work properly 
            }
        }

        #endregion

        #region LoyaltyCost check 
        
        private static bool TestLoyaltyCost()
        {
            decimal dailyRate = 50m;
            int days = 4;

            var bronze = new BronzeTier();
            var silver = new SilverTier();
            var gold = new GoldTier();

            bool isBronzeValid = bronze.calcTotalCost(dailyRate, days) == 200m; //50 * 4 (days) * 1.00 (100% original price)
            bool isSilverValid = silver.calcTotalCost(dailyRate, days) == 180m; //50 * 4 (days) * 0.90 (90% original price)
            bool isGoldValid = gold.calcTotalCost(dailyRate, days) == 150m; //50 * 4 (days) * 0.75 (75% original price)

            return isBronzeValid && isSilverValid && isGoldValid; 
        }

        #endregion

        #region free cancellation test
        //This test is used to check that each loyalty tier follows the correct free-cancellation window rule and cancellation fee percentage
        private static bool TestFreeCancellation()
        {
            var bronze = new BronzeTier();
            var silver = new SilverTier();
            var gold = new GoldTier();

            //the day that the customer tries to cancel
            DateTime dateOfCancel = new DateTime(2025, 12, 1);

            //rental was booked to start 5 days later
            DateTime dateOfRentalStart = new DateTime(2025, 12, 6);

            //total booking cost - is used to test the cancellation fee
            decimal totalCost = 200m;

            //Bronze
            bool checkBronzeFreeCancel = bronze.hasFreeCancellation(dateOfCancel, dateOfRentalStart);
            decimal bronzeCalcFee = bronze.calcCancellationFee(totalCost, dateOfCancel, dateOfRentalStart);
            //Bronze - always pay cancel fee (FreeCancellationDays = 0 (FROM loyaltyTier.cs)
            bool checkBronzeCorrect = (checkBronzeFreeCancel == false) && (bronzeCalcFee > 0m);



            //Silver
            bool checkSilverFreeCancel = silver.hasFreeCancellation(dateOfCancel, dateOfRentalStart);
            decimal silverCalcFee = silver.calcCancellationFee(totalCost, dateOfCancel, dateOfRentalStart);
            //Silver - FreeCancellationDays = 1 (FROM loyaltyTier.cs) - 5 days before start = free, fee = 0
            bool checkSilverCorrect = (checkSilverFreeCancel == true) && (silverCalcFee == 0m);




            //Gold
            bool checkGoldFreeCancel = gold.hasFreeCancellation(dateOfCancel, dateOfRentalStart);
            decimal goldCalcFee = gold.calcCancellationFee(totalCost, dateOfCancel, dateOfRentalStart);
            //Gold - FreeCancellationDays = 3 (FROM loyaltyTier.cs) - 5 days before start = free, fee = 0
            bool checkGoldCorrect = (checkGoldFreeCancel == true) && (goldCalcFee == 0m);

            //if all three tiers match the rule - it passes
            return checkBronzeCorrect && checkSilverCorrect && checkGoldCorrect;
        }

        #endregion
    }
}
