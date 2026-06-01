using System;
using System.Collections.Generic;
using System.Text;

namespace project01
{
    public class Guest
    {
        private static int totalGuestsCreated = 0;
        private string nationalID;
        private string fullName;
        public string NationalID { get; }
        public string FullName { get; set; }
        public Guest(string name, string id)
        {
        }
        public static int GetTotalGuestsCreated()
        {
            return totalGuestsCreated;
        }
        public void DisplayInfo()
        {
            Console.WriteLine("");
        }
    }
}
