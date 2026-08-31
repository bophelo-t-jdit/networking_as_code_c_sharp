using System;
using System.Collections.Generic;
using System.Text;

namespace _01_computer.App
{
    public class Computer
    {
        public Computer(string hostname)
        {
            this.hostname = hostname;
        }

        public String hostname { get; set; }

        public String getComputerType(string type)
        {
            if (type == "server")
            {
                return "server";
            }
            else if (type == "workstation")
            {
                return "workstation";
            }
            else
            {
                return "unknown";
            }
        }

        public String ipAddress(string type) {
            // Library to generate the last number of the IP address
            Random random = new Random();
            int finalNumber = 0;
            string compType = getComputerType(type);

            switch (compType)
            {
                case "server":
                    finalNumber = random.Next(100, 255);
                    return $"192.168.0.{finalNumber}";
                case "workstation":
                    finalNumber = random.Next(1, 99);
                    return $"192.168.1.{finalNumber}";
                default:
                    return "Invalid computer type";
            }
        }

        public String macAddress()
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
