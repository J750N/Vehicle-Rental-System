using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using VehicleRentalSystem.Classes;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Diagnostics;
using VehicleRentalSystem.Menus;

namespace VehicleRentalSystem.Data
{


    /* Topics Covered in this file:
         Collection + LINQ: 
         - All customers is stored as a List<CustomerDetails> 
         - Method such as findCustomer(), validateLogin() and the performance test 
           use simple loop or LINQ (ToList, Count, etc) to find and copy data

         Binary Serialization:
         - SaveBinary() and LoadBinary() handle the writing/reading all customers to a binary .dat file in a fixed order.
         - this keeps the file size small compared to JSON and is harder to edit the file as it not text-written
         - This was added after recieving feedback from tutor, to replace using JSON to Binary - more file compact + less readable

         Robustness + Error handelling
         - Directory.CreateDirectory(): makes sure that there is a folder that exists before reading/writing
         - Try / Catch / finally block: used to wrap the File IO so it stops the system from crashing and shows the error in a message output + system creates a new customer list
         - Used ?? (null-coalescing operator): and Trim() when handelling strings (adding new customer) to stop the null + empty spaces from breaking the binary writer

         Validation:
         - validateRegistration(): enforces the rules for username and password (length, unique username, upper/lower case,digits)
         - validateLogin(); login helper to check both username and password are valid details

         Parallel + Performance Testing:
         - PerformanceTestCustomerLoyalty() - creates a large list full of dummy customers and compares:
            - normal foreach recalculation of loyalty tier vs
            - parallel.ForEach recalculation
         - The test shows that that, the normal foreach is alot faster than parallel because its a small helper - main code uses foreach
*/


    /*        //feedback

            //feedback from sir - to use binary as it more secure & file size is smaller - DONE

            //Feedback Given from 26/11  + 04/12/2025
            //- runs after loading all customers from binary file --DONE
            //- find a part of the code that is slow by using a dummy test data - then you use parellel excusion to test to see if it to see the benefit --DONE 
            //- keep comments in the code if you run out of time in presentations to explain why you have done it this way - only 7 min long the presentations -- DONE
            //- reading and writing data takes time - read all the information on the startup - the writes after application closes. -- DONE
    */
    public class CustomerData
    {


        //collection of all customers currently loaded in-memory
        public List<CustomerDetails> customers = new List<CustomerDetails>();
        string folder = "vrsData"; //is used to store data file inside of the folder,


        //old filePath - will comment it all out if not needed (but kept in to show progression)
        //string jsonFilePath = "vrsData\\customersData.json"; // file path to store the customers data in json - kept in to show in presentation for progression

        string binaryFilePath = "vrsData\\customersData.dat"; //file path to store customer data in binary;

        public void LoadDataBinary()
        {
            FileStream file = null;
            BinaryReader br = null;
            try
            {
                Directory.CreateDirectory(folder);
                /*//if (!File.Exists(binaryFilePath)) //if theres no binary file it prints out error and creates a new binary list; so the system doesnt get more error.
                //{
                //    Console.WriteLine($"File does not exist:" + binaryFilePath);
                //    customers = new List<CustomerDetails>(); //starts an empty list so the program doesnt 
                //    return; // returns back to the start so it doesnt crash the program
                //}*/

                if (File.Exists(binaryFilePath))
                {

                    file = File.Open(binaryFilePath, FileMode.Open); //opens the file from binary file path
                    br = new BinaryReader(file);

                    int countData = br.ReadInt32(); // is used to count how many customer stored in the data
                    customers = new List<CustomerDetails>();

                    for (int i = 0; i < countData; i++)
                    {
                        var cust = new CustomerDetails();
                        cust.LoadBinary(br); //reads one customer from the file
                        customers.Add(cust); //adds the cust to the customers
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{binaryFilePath} was not found. Creating new File ");
                    Console.ResetColor();

                    customers = new List<CustomerDetails>();
                }
                #region old json file convert data
                //converts json old file to the dat file if no binary exists
                //if (File.Exists(jsonFilePath))
                //{
                //    Console.ForegroundColor = ConsoleColor.Yellow;
                //    Console.WriteLine($"{binaryFilePath} was not found. Importing from json file");
                //    Console.ResetColor();

                //    string json = File.ReadAllText(jsonFilePath);
                //    var loadJson = JsonSerializer.Deserialize<List<CustomerDetails>>(json); //loadjson - lets me convert into value type to json and then i can deserialize to break them down into the list of my values i have provided; 
                //    customers = loadJson ?? new List<CustomerDetails>();


                //    //runs after loading all customers from binary file

                //    Parallel.ForEach(customers, cust =>
                //    { //updates each customer loyalty tier based on vehicle rental count 
                //        cust.updateLoyaltyTier();
                //    });

                //    SaveDataBinary();

                //    Console.ForegroundColor = ConsoleColor.Green;
                //    Console.WriteLine("customers data converted to binary file.");
                //    Console.ResetColor();

                //    return;
                //}
                //Console.ForegroundColor = ConsoleColor.Red;
                //Console.WriteLine("No customers data file found. Creating an empty list");
                //Console.ResetColor();
                //customers = new List<CustomerDetails>();
                #endregion
            }
            catch (Exception ex) 
            { 
                Console.WriteLine("Error Loading Customers (binary): " + ex.Message);
                customers = new List<CustomerDetails>();
            } // debug error: catches the error and prints it. -- also creates a new list so the system can work again
            finally
            {
                if (br != null) br.Close(); // after files has been read through it closes the file reader
                if (file != null) file.Close(); 
            }



            #region After testing

            /* used parallel.foreach here - because of tutor's feedback - is used to speed up the tier recalculation on large test data
             * 
                        Parallel.ForEach(customers, cust =>
                        { //updates each customer loyalty tier based on vehicle rental count 
                            cust.updateLoyaltyTier();
                        }); 
            */


            //after testing performance -
            //The normal for each function was a lot faster to recalculate data
            //This is because of the number of customers in my data is small - so the method above is not worth adding
            //a simple normal foreach is alot faster because it is a small workload - but if i had loads of customers for example over 100k customers i would use it
            //in a real life application

            foreach (var customer in customers)
            {
                customer.updateLoyaltyTier(); 
            }
            #endregion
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
                bw.Write(customers.Count);
                foreach (var cust in customers) { cust.SaveBinary(bw); }
            }
            catch (Exception ex)
            {
                // debug error: catches the error and prints it
                Console.WriteLine("Error Saving Customers (binary): " + ex.Message);
            }
            finally
            {
                if (bw != null) bw.Close();
                if (file != null) file.Close();
            }
        }

        #region json data
            //loads data from file json
        //public void loadData() 
        //{
        //    StreamReader sr = null; //file reader - learnt it in robustness week 006 of module
        //    try
        //    {
        //        Directory.CreateDirectory(folder);


        //        if (File.Exists(jsonFilePath) == false)
        //        {
        //            Console.WriteLine($"File does not exist:" + jsonFilePath); // error messaging telling user the file does not exist.
        //            customers = new List<CustomerDetails>(); //starts an empty list so the program doesnt 
        //            return; // returns back to the start so it doesnt crash the program
        //        }
        //        sr = new StreamReader(jsonFilePath); // opens up the file from the file path
        //        string json = sr.ReadToEnd(); // reads all the characters from the start to the end
        //        if (string.IsNullOrEmpty(json))
        //        {
        //            customers = new List<CustomerDetails>(); //starts an empty list so the program doesnt 
        //            return; // returns back to the start so it doesnt crash the program
        //        }

        //        var loadJson = JsonSerializer.Deserialize<List<CustomerDetails>>(json); //loadjson - lets me convert into value type to json and then i can deserialize to break them down into the list of my values i have provided; 
        //        if (loadJson != null) 
        //        {
        //            customers = loadJson; //if not null loads the customer from the data already existing
        //        }
        //        else 
        //        {
        //            customers = new List<CustomerDetails>(); //creates a new list if no data is found

        //        }       
                
        //        foreach (var cust in customers)
        //        {
        //            cust.updateLoyaltyTier();// after loading the json file - it goes through each of customer and gets their loyalty tier.
        //        }
        //    }
        //    catch (Exception ex) { Console.WriteLine("Error Loading Customers: " + ex.Message); } // debug error: catches the error and prints it.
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
        //        string json = JsonSerializer.Serialize(customers, enableJsonOptions);

        //        sw = new StreamWriter(jsonFilePath, false); //opens the file up -- false makes it overwrite data
        //        sw.Write(json); // uses steamwriter to right the json text into the file

        //        //Console.WriteLine("Customers Data Saved" + filepath); //debug
        //    }
        //    catch (Exception ex) 
        //    { 
        //        // debug error: catches the error and prints it
        //        Console.WriteLine("Error Saving Customers: " + ex.Message); 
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
        public void addCustomer(CustomerDetails c1)
        {
            customers.Add(c1);
            //saveData(); //old code to save to json
            
            
            //from feedback - we used save every change to customer data - but now we dont because we will save them once the application is closed - to reduce the amount time the we write data.
            //binary will be saved in program.cs
            //SaveDataBinary();
        }
        public CustomerDetails findCustomer(string username)
        {
            foreach (CustomerDetails c1 in customers) //loops through customer database
            {
                if (c1.username == username) //checks to if username exist in database
                {
                    return c1; //returns detabase
                }
            }
            return null;
        }


        public bool validateLogin(string username, string password, out CustomerDetails userDetails)
        {
            string checkUser = (username ?? "").Trim();
            string checkPassword = (password ?? "").Trim(); //it has been trimmed so accidental spaces dont break the code
            userDetails = findCustomer(checkUser);
            if (userDetails == null)
            {
                return false; //username dont match
            }
            if (userDetails.password != checkPassword)
            {
                return false;  //password dont match
            }
            return true; //login valid
        }
        public bool validateRegistration(string username, string password, string firstName, string lastName, out string validate)
        {

            validate = ""; //placeholder
            #region username validation
            if (string.IsNullOrWhiteSpace(username))
            {
                validate = "Username is required";
                return false;
            }
            if (findCustomer(username) != null) // searches the database to see if the username exists
            {
                validate = "Username already exists, please try a different one!";
                return false;
            }

            if (username.Length < 6 || username.Length > 12)
            {
                validate = "Username must be between 6 - 12 characers long";
                return false;
            }

            #endregion
            #region password validation
            //checks to see if it null or has any white spaces
            if (string.IsNullOrWhiteSpace(password))
            {
                validate = "Password is required";
                return false;
            }
            //checks to see if password is longer than 6 characters and contain 1 uppercase, 1 lowercase, and one number
            if (password.Length < 6 || !password.Any(char.IsUpper) || !password.Any(char.IsLower) || !password.Any(char.IsDigit))
            {
                validate = "Password must be atleast 6 characters long and contain 1 uppercase, 1 lowercase, and one number";
                return false;

            }

            #endregion
            if (string.IsNullOrWhiteSpace(firstName))
            {
                validate = "First name is required";
                return false;
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                validate = "Last name is required";
                return false;
            }

            CustomerDetails c1 = new CustomerDetails();
            c1.username = username.Trim();// username with no extra spaces (.Trim)
            c1.password = password.Trim();// password with no extra spaces (.Trim)
            c1.firstName = firstName.Trim();// firstName with no extra spaces (.Trim)
            c1.lastName = lastName.Trim(); // lastName with no extra spaces (.Trim)
            c1.vehiclesRentedCount = 0; // sets the vehicleRentedCount to 0 for new customer account
            c1.updateLoyaltyTier(); // add the bronze loyalty tier to new customers.

            addCustomer(c1);
            return true;
        }

        #region test performance (parallel foreach - vs foreach)
        //Used to test performance of application: -- feedback from tutor during his 2/12/2025 online lecture

        //this runs a Performance test for recalculating the loyalty tiers  - feedback from tutor during his 02/12/2025 online lecture
        //ONLY FOR TESTING 
        public void PerformanceTestCustomerLoyalty()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine();
            Console.WriteLine("Admin Performance Test - Customer Loyalty Recalculation");
            Console.WriteLine("-------------------------------------------------------");
            Console.ResetColor();

            //back up of the real customers list - so nothing breaks in the system
            List<CustomerDetails> realCustomers = customers.ToList(); //this makes a copy of the current customer list
            int realCustomersCount = realCustomers.Count;
            //creates a dummy data for testing purposes

            //gets/adds the real customers first so it uses the real customers as part of the Performance testing
            //creates dummy list for testing
            List<CustomerDetails> dummyCustomers = new List<CustomerDetails>();
            dummyCustomers.AddRange(realCustomers);


            int totalTargetCustomers = 1000000; //testing with 1000000 customers 
            int nextID = realCustomers.Count > 0 ? realCustomers.Count + 1 : 1;

            for (int i = dummyCustomers.Count; i < totalTargetCustomers; ++i)
            {
                //dummy test - dummy customer details just for performance testing

                var cust = new CustomerDetails
                {

                    username = $"DummyUser{nextID}",
                    password = $"DummyPassword123",
                    firstName = $"Dummy",
                    lastName = $"Customer{nextID}",
                    vehiclesRentedCount = i % 50 // different counts to get different loyalty tiers.
                };

                cust.updateLoyaltyTier(); //refreshes to make sure tier matches vehicleRentedCount
                dummyCustomers.Add(cust);
                nextID++;
            }


            int totalCustomers = dummyCustomers.Count();
            int dummyCustomersAdded = totalCustomers - realCustomersCount; //this gets the number of added dummy cars added


            //swaps the original list with our dummy list for testing purposes
            customers = dummyCustomers;


            //this will run the same query multiple times to see the difference
            int run = 100;

            //does the test with no parrarel
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < run; i++)
            {
                foreach (var cust in customers)
                {
                    cust.updateLoyaltyTier();
                }
            }

            sw.Stop();
            double noParallelMS = sw.Elapsed.TotalMilliseconds;

            //testin with Parellel Foreach
            sw.Restart(); //restarts the stop watch

            for (int i = 0; i < run; i++)
            {
                //used parallel.foreach here - because of tutor's feedback - is used to speed up the tier recalculation on large test data
                Parallel.ForEach(customers, cust =>
                { //updates each customer loyalty tier based on vehicle rental count 
                    cust.updateLoyaltyTier();
                });
            }
            sw.Stop();

            double parallelMS = sw.Elapsed.TotalMilliseconds;

            customers = realCustomers; //gets the real customers list so the system works back to normal
            Parallel.ForEach(customers, cust =>
            {  
                cust.updateLoyaltyTier();
            });


            StringBuilder sb = new StringBuilder(); // is used to build up string instead of doing loads of seperate strings

            sb.AppendLine();
            sb.AppendLine("Performance Test Result (Customer Loyalty Parallel)");
            sb.AppendLine("---------------------------------------------");
            sb.AppendLine();
            sb.AppendLine($"Total customers loaded from the customer data list: {realCustomersCount}");
            sb.AppendLine($"Total DUMMY customers added in the test: {dummyCustomersAdded}");
            sb.AppendLine($"Total customers used in the test: {totalCustomers}");
            sb.AppendLine($"Iterations per test: {run}");
            sb.AppendLine();
            sb.AppendLine($"Without Parallel Execution (foreach): {noParallelMS:F3} ms");
            sb.AppendLine($"With Parallel (uses Parallel.ForEach): {parallelMS:F3} ms");
            sb.AppendLine();
            sb.AppendLine(" - Only used dummy data: this data is not being saved inside of the system");


            //i tested the normal for each and parallel for each
            //the normal for each was alot faster to recalculate than the parallel as it a small tiny helper
            //so i swapped it out back to normal for each for better performance


            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(sb.ToString()); //prints the full report 
            Console.ResetColor();

            ConsoleViews.Continue();
            #endregion
        }
    }
}
