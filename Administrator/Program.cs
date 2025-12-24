using System;
using System.Runtime.ConstrainedExecution;

namespace Administrator
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Hotel hotel = new Hotel(10);
            hotel.Work();
        }
    }

}