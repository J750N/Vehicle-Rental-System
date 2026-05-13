using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleRentalSystem.Classes;

namespace VehicleRentalSystem.Menus
{
    public static class ConsoleViews 
    {

        // using this so i can easily format my menus to look the same - and use the same function elsewhere
        public static void ShowTitleMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
/*          old menu design  
 *          //Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
            //Console.WriteLine("                                                                                                                        ");
            //Console.WriteLine("                 _____            _____    ______         _____      _______   _____  ______   ____  ______             ");
            //Console.WriteLine("       |     |   |       |    |     |     |        |      |          |     |   |      |    |    |    |    |  |          ");
            //Console.WriteLine("       |     |   |___    |____|     |     |        |      |___       |----/    |___   |    |    |    |----|  |          ");
            //Console.WriteLine("        |   |    |       |    |     |     |        |      |          |    |    |      |    |    |    |    |  |          ");
            //Console.WriteLine("         |_|     |____   |    |   __|__   |_____   |____  |____      |     |   |____  |    |    |    |    |  |___       ");
            //Console.WriteLine("                                                                                                                        ");
            //Console.WriteLine("                                                                                                                        ");
            //Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");*/
            Console.WriteLine();



            //used chatgpt to generate this car text design purely cosmetic 
            Console.WriteLine("        _______\r\n       //  ||\\ \\ \r\n _____//___||_\\ \\___\r\n )  _          _    \\\r\n |_/ \\________/ \\___|\r\n___\\_/________\\_/_____\r\n");

            //https://www.asciiart.eu/text-to-ascii-art - used to help decorate the title page

            Console.WriteLine("██╗   ██╗███████╗██╗  ██╗██╗ ██████╗██╗     ███████╗    ██████╗ ███████╗███╗   ██╗████████╗ █████╗ ██╗     \r\n██║   ██║██╔════╝██║  ██║██║██╔════╝██║     ██╔════╝    ██╔══██╗██╔════╝████╗  ██║╚══██╔══╝██╔══██╗██║     \r\n██║   ██║█████╗  ███████║██║██║     ██║     █████╗      ██████╔╝█████╗  ██╔██╗ ██║   ██║   ███████║██║     \r\n╚██╗ ██╔╝██╔══╝  ██╔══██║██║██║     ██║     ██╔══╝      ██╔══██╗██╔══╝  ██║╚██╗██║   ██║   ██╔══██║██║     \r\n ╚████╔╝ ███████╗██║  ██║██║╚██████╗███████╗███████╗    ██║  ██║███████╗██║ ╚████║   ██║   ██║  ██║███████╗\r\n  ╚═══╝  ╚══════╝╚═╝  ╚═╝╚═╝ ╚═════╝╚══════╝╚══════╝    ╚═╝  ╚═╝╚══════╝╚═╝  ╚═══╝   ╚═╝   ╚═╝  ╚═╝╚══════╝");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine();
            Console.WriteLine("Press any key to continue!");
            Console.ResetColor();
            Console.ReadKey(true); // waits for any key press (true hides the keypress)
            Console.Clear();
        }

        public static void ShowTitleBar()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            //https://www.asciiart.eu/text-to-ascii-art - used to help decorate the title page
            Console.WriteLine("██╗   ██╗███████╗██╗  ██╗██╗ ██████╗██╗     ███████╗    ██████╗ ███████╗███╗   ██╗████████╗ █████╗ ██╗     \r\n██║   ██║██╔════╝██║  ██║██║██╔════╝██║     ██╔════╝    ██╔══██╗██╔════╝████╗  ██║╚══██╔══╝██╔══██╗██║     \r\n██║   ██║█████╗  ███████║██║██║     ██║     █████╗      ██████╔╝█████╗  ██╔██╗ ██║   ██║   ███████║██║     \r\n╚██╗ ██╔╝██╔══╝  ██╔══██║██║██║     ██║     ██╔══╝      ██╔══██╗██╔══╝  ██║╚██╗██║   ██║   ██╔══██║██║     \r\n ╚████╔╝ ███████╗██║  ██║██║╚██████╗███████╗███████╗    ██║  ██║███████╗██║ ╚████║   ██║   ██║  ██║███████╗\r\n  ╚═══╝  ╚══════╝╚═╝  ╚═╝╚═╝ ╚═════╝╚══════╝╚══════╝    ╚═╝  ╚═╝╚══════╝╚═╝  ╚═══╝   ╚═╝   ╚═╝  ╚═╝╚══════╝");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkCyan;

            Console.WriteLine("                                                                                                      by Jason Kumar    ");
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
            Console.ResetColor();
        }

        public static void ShowCarBlock(CarInfo car)
        {
            // divider colour
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine();

            // Car ID
            Console.Write("| ID: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(car.carID);

            // Make/model/year
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("| Car: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"{car.make} {car.model} {car.yearOfManufacture}");

            // Colour
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("| Colour: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(car.colour);

            // Registration
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("| Registration Plate: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(car.registrationPlate);

            // Daily rate (green text)
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("| Daily Rate: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"£{car.dailyRate:F2}");

            // Tier (gold / silver / bronze colours)
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("| Tier: ");
            TierColour(car.requiredTier);

            // Is vehicle being rented (green = true/red = false)
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("| Being Rented: ");
            RentedColour(car.isVehicleRented);

            Console.WriteLine();
            Console.ResetColor();
        }

        //shows one customer in a consistent layout
        public static void ShowCustomerBlock(CustomerDetails customer)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Customer: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{customer.firstName} {customer.lastName} ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"({customer.username})");


            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Cars Rented: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"{customer.vehiclesRentedCount}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Tier: ");
            TierColour(customer.loyaltyTier);

            Console.WriteLine();
            Console.ResetColor();
        }

        // Sets the colour for the text based of tier
        public static void TierColour(string tierName, bool line = true)
        {
            switch (tierName)
            {
                case "Gold":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case "Silver":
                    Console.ForegroundColor = ConsoleColor.Gray;
                    break;
                case "Bronze":
                default:
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
            }

            //decide whenever to write on a new line or same line - (just for better visual look)
            if (line)
            {
                Console.WriteLine(tierName);
            }
            else
            {
                Console.Write(tierName);
            }
            Console.ResetColor();
        }

        // Changes the colour of True/False to Green/Red = better ui look
        public static void RentedColour(bool isRented)
        {
            if (isRented)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }

            Console.WriteLine(isRented);
            Console.ResetColor();
        }

        public static void Continue(string message = "Press any key to continue!") //this is used to continue futher after a menu 
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine();
            Console.WriteLine(message);
            Console.ResetColor();
            Console.ReadKey(true); // waits for any key press (true hides the keypress)
        }
        
    }
}

