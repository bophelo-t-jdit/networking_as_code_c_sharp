using System;
using System.Collections.Generic;
using System.Text;

namespace _01_computer.App
{
    public class App
    {
        // Simulate pinging and sending packets between computer devices
        static void Ping(string fromIPAddress, string toIPAddress)
        {
            Console.WriteLine($"Pinging {toIPAddress}...");
            // Simulate pinging the IP address
            Random random = new Random();
            int minTimes = 0;
            int maxTimes = 10;
            bool isReachable = random.Next(0, 2) == 1; // Randomly determine if reachable
            int packetCount = 0;

            while (minTimes < maxTimes)
            {
                if (isReachable)
                {
                    Console.WriteLine($"Reply from {toIPAddress}: bytes=32 time=10ms TTL=64");
                    packetCount++;
                }
                else
                {
                    Console.WriteLine($"Request timed out for {toIPAddress}.");
                }
                minTimes++;
            }
            
            Console.WriteLine($"Pinging {toIPAddress} completed. Packets sent: {packetCount}");
        }

        static void EstablishConnection(Computer sender, Computer receiver, List<string> computerHosts, List<string> computerIPs, List<string> computerMACs)
        {
            string fromHost = sender.Hostname;
            string fromIP = sender.IPAddress;
            string toHost = receiver.Hostname;
            string toIP = receiver.IPAddress;
            string fromMAC = sender.MACAddress;
            string toMAC = receiver.MACAddress;

            Console.WriteLine($"\nConnecting from {fromHost} ({fromIP}) to {toHost} ({toIP})...");

            if (sender == null || receiver == null)
            {
                Console.WriteLine($"Connection failed!");
            }
            else if (fromHost == null || toHost == null)
            {
                Console.WriteLine($"\nConnection failed!");
            }
            else if (fromIP == null || toIP == null)
            {
                Console.WriteLine($"\nConnection failed!");
            }
            else if (fromMAC == null || toMAC == null)
            {
                Console.WriteLine($"\nConnection failed!");
            }
            else
            {
                // Ensure all computers are in the same network and all properties match
                if ((computerHosts.Contains(fromHost) && computerHosts.Contains(toHost)) && 
                    (computerIPs.Contains(fromIP) && computerIPs.Contains(toIP)) &&
                    (computerMACs.Contains(fromMAC) && computerMACs.Contains(toMAC)))
                {
                    Console.WriteLine($"\nConnection established successfully!");
                   Ping(fromIP, toIP);
                }
            }
        }

        public void Start()
        {
            Computer computer = new Computer("PC0", "workstation");
            Computer computer1 = new Computer("Server0", "server");

            // Used to put all objects information and ensure that all computers are in the same network and validate all properties
            List<string> computerHosts = new List<string> { computer.Hostname, computer1.Hostname };
            List<string> computerIPs = new List<string> { computer.IPAddress, computer1.IPAddress };
            List<string> computerMACs = new List<string> { computer.MACAddress, computer1.MACAddress };

            while (true) {
                Console.WriteLine($"\nHostname: {computer.Hostname}");
                Console.WriteLine($"\nIP Address: {computer.IPAddress}");
                Console.WriteLine($"\nMAC Address: {computer.MACAddress}");

                Console.WriteLine($"\nHostname: {computer1.Hostname}");
                Console.WriteLine($"\nIP Address: {computer1.IPAddress}");
                Console.WriteLine($"\nMAC Address: {computer1.MACAddress}");

                Console.WriteLine("\n1. Connect\n0. Exit");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1) {
                    EstablishConnection(computer, computer1, computerHosts, computerIPs, computerMACs);
                } else if (choice == 0) {
                    break;
                } else
                {
                    Console.WriteLine("\nInvalid choice. Please try again.");
                }
            }
        }
    }
}
