using System;
using System.Collections.Generic;
using System.Text;

namespace project01
{
    public  class Booking
    {
        private static int nextBookingID;
        private int bookingID;
        private Guest guest;
        private Room room;
        public int BookingID { get; }
        public Guest Guest { get; }
        public Room Room { get; }
        public Booking(Guest guest, Room room)
        {

        }
        public void DisplayInfo()
        {
            Console.WriteLine("");
        }
    }
}
