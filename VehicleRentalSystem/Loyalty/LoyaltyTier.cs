using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace VehicleRentalSystem.Loyalty
{

    /* Topics Covered in this file:
     Inheritance + Polymorphism: 
     - LoyaltyTier = abstract base class
     - BronzeTier + SilverTier + GoldTier inherit from LoyaltyTier and override:
        - TierName
        - DiscountMultiplier
        - Rank
        - Perk Limits (reservation limits, cancellation rules, etc.)
     - Shared behaviour ( CanAccessVehicle, calcTotalCost, calcCancellationFee) is in the base clase but their values can be changed in the child classes

     Abstract + Virtual Members:
     - Abstraction properties ( TierName, DiscountMultiplier, Rank) force each tier to provide its own values
     - Virtual properties/methods:
        - ( MaxActiveReservations, MaxRentalLengthDays, FreeCancellationDays, CancellationFee,
            CanAccessVehicle, calcDiscountedDailyRate, calcTotalCost, hasFreeCancellation, calcCancellationFee)
            give default rules which silver/gold can override 
     
     Encapsulation + Rules:
     - All loyalty rules (discounts, reservation limit, cancellation rule) are all stored in one place so that the rest of the system can access these methods on LoyaltyTier
       instead of hard-coding numbers everywhere

     Date Validation / Access Control:
     - CanAccessVehicle(string requiredTier) compares the rank value in order to decide if the customer can rent this vehicle based on their loyalty tier
       (gold can access all vehicle, bronze can only rent bronze tier cars)
*/



    /*  //feedback
      //add more polymorphic behaviours as all the classes 'return data' - if i want more highs add more to do it (its good but simple)


  */
    //base class = this shared for all tier
    public abstract class LoyaltyTier
    {

        
        // These abstract classes are used for templete for child classes -
        // they are overrided by the child classes inorder to add data to them -
        // they are just for the structure for the loyalty tiers
        
        public abstract string TierName { get; } // show the user the tier name - 'Bronze' 
        public abstract decimal DiscountMultiplier { get; } // used to help calculate rental prices - 1.00m = (100% - no discount) 0.90m = (10% discount off)
        public abstract int Rank { get; } // used to compare tiers / tier 1 = bronze / tier 2 = silver / tier 3 = gold



        //added these based off feedback given from lecturer - saying i needed to add more stuff/perks for the inheritance feature

        //sets the limit for how many active reservations they can have
        public virtual int MaxActiveReservations => 1; //default value for bronze

        //sets the limit for how long they can rent it out for
        public virtual int MaxRentalLengthDays => 7; //default value for bronze

        //sets the limit for how days they have to cancel for free before they start renting it out
        public virtual int FreeCancellationDays => 0; //default value for bronze
        public virtual decimal CancellationFee => 0.25m; //default value for bronze - 25% fee


        //this is used to check if the customer's tier is high enough to rent the car
        public virtual bool CanAccessVehicle(string requiredTier) //function is used to check if customer can rent the car - requiredTier is retrieved from the car data (bronze/silver/gold)
        {
            int requiredRank = requiredTier switch
            {
                "Gold" => 3,// rank is assigned to the tier
                "Silver" => 2,
                _ => 1 // default to bronze
            };

            //true = customer tier is high enough 
            return Rank >= requiredRank;

        }

        //feedback from sir to add more polymorphic behaviour 
        //removed my calucations from customer-menu and added it here

        public virtual decimal calcDiscountedDailyRate(decimal baseDailyRate) //calculates the daily rate after being discounted by the loyalty tier 
        {
            return baseDailyRate * DiscountMultiplier;
        }

        public virtual decimal calcTotalCost(decimal baseDailyRate, int rentalsDays) //calculates the total rental cost for numbers of days renting, and after the discount mulitpler.
        {
            decimal discountedDaily = calcDiscountedDailyRate(baseDailyRate);
            return discountedDaily * rentalsDays;
        }

        public virtual bool hasFreeCancellation(DateTime today, DateTime startDate)
        {
            if (FreeCancellationDays <= 0) return false; //bronze tier doesnt have any free cancellation so it will always be false
            int daysToStart = (startDate.Date - today.Date).Days;
            return daysToStart >= FreeCancellationDays;
        }

        public virtual decimal calcCancellationFee(decimal totalCost, DateTime today, DateTime startDate) //calculates the cancellation fee to 2 decimal places
        {
            if (hasFreeCancellation(today, startDate))
            {
                return 0m;
            }
            return Math.Round(totalCost * CancellationFee,2);
        }

    }






    //these classes inherits the base class (LoyaltyTier) - and provides the value for each tier
    //bronze class (child class)

    public class BronzeTier : LoyaltyTier
    {
        public override string TierName
        {
            get { return "Bronze"; } // overrides the tier name from the base class
        }

        public override decimal DiscountMultiplier
        {
            get { return 1.00m; } //no discount just the full 100%
        }
        public override int Rank
        {
            get { return 1; } // 1 = bronze
        }
    }






    // silver class (child class)
    public class SilverTier : LoyaltyTier
    {
        public override string TierName
        {
            get { return "Silver"; } // overrides the tier name from the base class
        }

        public override decimal DiscountMultiplier
        {
            get { return 0.90m; } //10% off
        }
        public override int Rank
        {
            get { return 2; } // 2 = Silver
        }

        //Perks
        public override int MaxActiveReservations => 2; //sets the limit for Silver Tier Users; on how many max active reservations they can have
        public override int MaxRentalLengthDays => 14; //sets the limit for Silver Tier Users; on how many days they can rent with the vehicle
        public override int FreeCancellationDays => 1;//sets the days for Silver Tier Users; on how many days they can have for free cancellation before they start renting it out
        public override decimal CancellationFee => 0.15m; //set the fee percentage for Silver - 25% 

    }





    //gold tier (child class)
    public class GoldTier : LoyaltyTier
    {
        public override string TierName
        {
            get { return "Gold"; } // overrides the tier name from the base class
        }

        public override decimal DiscountMultiplier
        {
            get { return 0.75m; } //25% off (m = floating number)
        }
        public override int Rank
        {
            get { return 3; } // 3 = gold
        }

        //Perks
        public override int MaxActiveReservations => 3; //sets the limit for Gold Tier Users; on how many max active reservations they can have
        public override int MaxRentalLengthDays => 30; //sets the limit for Gold Tier Users; on how many days they can rent with the vehicle
        public override int FreeCancellationDays => 3;//sets the days for Gold Tier Users; on how many days they can have for free cancellation before they start renting it out
        public override decimal CancellationFee => 0.05m; //set the fee percentage for Gold - 5% 
    }
}
