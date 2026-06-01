using System;
using System.Collections.Generic;
using System.Text;

namespace project01
{
    public  class Room
    {
        private int roomNumber;
        private string roomType;
        private bool isBooked;
        public int RoomNumber { get; }
        public string RoomType { get; }
        public bool IsBooked { get;  }
        public Room(int number, string type)
        {
            roomNumber = number;

        }
        public bool Book()
            { return isBooked; }

        public void CancelBooking()
        {
            isBooked = false;
        }
        public void DisplayInfo()
        {
            Console.WriteLine("");
        }
    }
}
