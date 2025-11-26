using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bike_Rental_Management
{
    using System;

    // Interface (Abstraction)
    interface IBike
    {

        void GetDetails();
        void CalculateRent();
        void DisplayBill();
    }

    // Base Class
    class Bike : IBike
    {
        public string customerName;
        public string bikeNumber;
        public int hours;
        public double rentPerHour;
        public double totalRent;

        public Bike(string bikeNumber, double rentPerHour)
        {
            this.bikeNumber = bikeNumber;
            this.rentPerHour = rentPerHour;
            this.totalRent = 0;
        }

        public virtual void GetDetails()
        {
            Console.Write("Enter Customer Name: ");
            customerName = Console.ReadLine();

            Console.Write("Enter Hours Rented: ");
            hours = Convert.ToInt32(Console.ReadLine());
        }

        public virtual void CalculateRent()
        {
            totalRent = hours * rentPerHour;
        }

        public virtual void DisplayBill()

        {
            Console.WriteLine("\n------ Rental Bill ------");
            Console.WriteLine($"Customer Name: {customerName}");
            Console.WriteLine($"Bike Number: {bikeNumber}");
            Console.WriteLine($"Hours Used: {hours}");
            Console.WriteLine($"Rent Per Hour: Rs. {rentPerHour}");
            Console.WriteLine($"Total Rent: Rs. {totalRent}");
            Console.WriteLine("--------------------------");
        }
    }

    // Derived Class 1 - Normal Bike
    class NormalBike : Bike
    {
        public NormalBike(string bikeNumber) : base(bikeNumber, 50) { }

        public override void CalculateRent()
        {
            totalRent = hours * rentPerHour;
            if (hours > 10)
                totalRent -= totalRent * 0.10; // 10% discount for long ride
        }

        public override void DisplayBill()
        {
            Console.WriteLine("\n--- Normal Bike Bill ---");
            base.DisplayBill();
        }
    }

    // Derived Class 2 - Sports Bike
    class SportsBike : Bike
    {
        public SportsBike(string bikeNumber) : base(bikeNumber, 150) { }

        public override void CalculateRent()
        {
            totalRent = hours * rentPerHour;
            if (hours > 5)
                totalRent += 500; // extra charge for high-speed usage
        }

        public override void DisplayBill()
        {
            Console.WriteLine("\n--- Sports Bike Bill ---");
            base.DisplayBill();
        }
    }

    // Derived Class 3 - Electric Bike
    class ElectricBike : Bike
    {
        public ElectricBike(string bikeNumber) : base(bikeNumber, 100) { }

        public override void CalculateRent()
        {
            totalRent = hours * rentPerHour;
            if (hours <= 2)
                totalRent -= 50; // discount for short rides
        }

        public override void DisplayBill()
        {
            Console.WriteLine("\n--- Electric Bike Bill ---");
            base.DisplayBill();
        }
    }

    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Bike Rental Management System!\n");
            Console.WriteLine("Select Bike Type:");
            Console.WriteLine("1. Normal Bike");
            Console.WriteLine("2. Sports Bike");
            Console.WriteLine("3. Electric Bike");
            Console.Write("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Bike bike;

            if (choice == 1)
                bike = new NormalBike("MH-12-SB-8393");
            else if (choice == 2)
                bike = new SportsBike("MH-12-YT-2913");
            else
                bike = new ElectricBike("MH-12-ST-7721");

            bike.GetDetails();
            bike.CalculateRent();
            bike.DisplayBill();

            Console.WriteLine("\nThank you for using the Bike Rental Management System!");
            Console.ReadLine();
        }
    }
}

