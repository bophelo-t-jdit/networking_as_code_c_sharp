using System;
using System.Collections.Generic;
using System.Text;

namespace _01_computer.App
{
    public class App
    {
        static void EstablishConnection()
        {
            Console.WriteLine("\nEnter the PC IP Address you want to connect to: ");
            string pcName = Console.ReadLine();
        }
        public void Start()
        {
            Computer computer = new Computer("PC0");
            Computer computer1 = new Computer("PC1");

            while (true) {
                Console.WriteLine($"\nHostname: {computer.hostname}");
                Console.WriteLine($"\nIP Address: {computer.ipAddress("workstation")}");
                Console.WriteLine($"\nMAC Address: {computer.macAddress()}");

                Console.WriteLine($"\nHostname: {computer1.hostname}");
                Console.WriteLine($"\nIP Address: {computer1.ipAddress("workstation")}");
                Console.WriteLine($"\nMAC Address: {computer1.macAddress()}");

                Console.WriteLine("1. Connect\n0. Exit");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1) {
                    EstablishConnection();
                } else if (choice == 0) {
                    break;
                } else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
        }
    }
}
