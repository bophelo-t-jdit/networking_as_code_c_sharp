using System;
using _01_computer.App;

namespace _01_computer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // <filename>.<classname> <variablename> = new <filename>.<classname>();
            App.App app = new App.App();
            app.Start();
        }
    }
}
