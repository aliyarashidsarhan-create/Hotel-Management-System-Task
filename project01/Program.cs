
public class program
{
    public static void Main(string[] args)
    {
        Hotel hotel = new Hotel("Grand Azure Hotel ");
        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("===== Grand Azure Hotel System =====");
            Console.WriteLine("1. Add Guest");
            Console.WriteLine("2. Add Room");
            Console.WriteLine("3. Book a Room");
            Console.WriteLine("4. Cancel Booking");
            Console.WriteLine("5. Display Available Rooms");
            Console.WriteLine("6. Display Booked Rooms");
            Console.WriteLine("7. Search Guest by National ID");
            Console.WriteLine("8. Show Hotel Statistics");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    // Code to add guest
                    break;
                case "2":
                    // Code to add room
                    break;
                case "3":
                    // Code to book a room
                    break;
                case "4":
                    // Code to cancel booking
                    break;
                case "5":
                    hotel.DisplayAvailableRooms();
                    break;
                case "6":
                    hotel.DisplayBookedRooms();
                    break;
                case "7":
                    // Code to search guest by national ID
                    break;
                case "8":
                    hotel.DisplayStatistics();
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    break;
            }
        }
    }
}