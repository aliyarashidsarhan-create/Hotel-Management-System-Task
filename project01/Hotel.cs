using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace project01
{
    public class Hotel
    {
        private List<Guest> guests;
        private List<Room> rooms;
        private List<Booking> bookings;
        public HotelName{ get; }
        public Hotel(string name)
        {

        }
        public void AddGuest(string name, string id)
        {

        }
        public Guest FindGuest(string nationalID)
        {

        }
        public void AddRoom(int number, string type)
        {
        }
        public void DisplayAvailableRooms() { }
        public void DisplayBookedRooms()
        {
            foreach (var room in rooms)
            {
                if (room.IsBooked)
                {
                    room.DisplayInfo();
                }

            }


        }
        public void BookRoom(string nationalID, int roomNumber)
        {
            foreach (var room in rooms) {
                if (room.IsBooked)
                {
                }
            }
        }
        public void CancelBooking(int bookingID)
        { 
        }
        public void SearchGuestBookings(string nationalID) { }

        public void DisplayStatistics() { }
    } }