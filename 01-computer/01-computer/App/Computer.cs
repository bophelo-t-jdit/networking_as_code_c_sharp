using System;
using System.Collections.Generic;
using System.Text;

namespace _01_computer.App
{
    public class Computer
    {
        // Static lists to keep track of globally assigned numbers across ALL computer objects
        private static HashSet<int> assignedServerNumbers = new HashSet<int>();
        private static HashSet<int> assignedWorkstationNumbers = new HashSet<int>();

        // A single, shared Random object to prevent identical random patterns
        private static Random random = new Random();

        public string Hostname { get; set; }
        public string ComputerType { get; private set; }
        public string IPAddress { get; private set; }
        public string MACAddress { get; private set; }

        public Computer(string hostname, string type)
        {
            this.Hostname = hostname;
            this.ComputerType = ValidComputerType(type);
            this.IPAddress = GenerateUniqueIPAddress(this.ComputerType);
            this.MACAddress = GenerateMacAddress();
        }

        private string ValidComputerType(string type)
        {
            string lowerType = type.ToLower();

            if (lowerType == "server" || lowerType == "workstation")
            {
                return lowerType;
            }

            return "unknown";
        }

       private string GenerateUniqueIPAddress(string type)
        {
            int finalNumber = 0;

            if (type == "unknown")
            {
                return "0.0.0.0";
            }

            // Loop runs until a unique final number is generated for the IP address
            while (true) 
            {
                if (type == "server") 
                {
                    // random.Next(100, 255) generates 100 up to 254.
                    // It will NEVER pick 255, meaning your boundary check is safely built-in!
                    finalNumber = random.Next(100, 255);

                    // Check if this number has already been taken by another server
                    if (!assignedServerNumbers.Contains(finalNumber))
                    {
                        assignedServerNumbers.Add(finalNumber); // Lock the number down
                        break;
                    }
                }
                else if (type == "workstation")
                {
                    // Generates 1 to 99. Safe from 0.
                    finalNumber = random.Next(1, 100);

                    // Check if this number has already been taken by another workstation
                    if (!assignedWorkstationNumbers.Contains(finalNumber))
                    {
                        assignedWorkstationNumbers.Add(finalNumber); // Lock the number down
                        break;
                    }
                }
            }

            // Both types now live on the 192.168.0.x subnet so they can ping each other!
            return $"192.168.0.{finalNumber}";
        }

        private string GenerateMacAddress()
        {
            Random random = new Random();
            // Array to hold the MAC address bytes
            byte[] macBytes = new byte[6];

            // Generate random bytes for the MAC address
            random.NextBytes(macBytes);

            // Return the MAC address in the standard format (e.g., "XX:XX:XX:XX:XX:XX")
            return BitConverter.ToString(macBytes).Replace("-", ":");
        }
    }
}
