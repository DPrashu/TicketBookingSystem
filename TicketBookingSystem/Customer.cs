namespace TicketBookingSystem
{
    public static class Customer
    {
        public static void GetDetails()
        {
            List<Genre> list = GenreCollection.GetGenreList();
            if(list.Count == 0)
            {
                Console.WriteLine("\nSorry !! No Tickets available right now !!");
                return;
            }

            Console.WriteLine("\nFollowing are the Genres available : ");
            for(int i = 0; i<list.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {list[i].Name.ToUpper()}");
            }

            Console.Write("\nEnter the corresponding number for selecting the Genre : ");

            int choice;
            while(!int.TryParse(Console.ReadLine(),out choice))
            {
                Console.Write("\nEnter the correct input value : ");
            }

            Genre selectedGenre = list[choice - 1];

            Console.WriteLine("\nEnter the number of tickets you want : ");
            int ticketsDemanded = Convert.ToInt32(Console.ReadLine());

            int ticketsGranted = ticketsDemanded;

            for(int i = 0; i<ticketsDemanded; i++)
            {
                Console.Write($"\nEnter the age of audience member {i + 1}: ");
                int age = Convert.ToInt32(Console.ReadLine());
                if(age < selectedGenre.AgeLimit)
                {
                    ticketsGranted--;
                }
            }

            // Generate Summary 
            Console.WriteLine("------------------------------------");
            Console.WriteLine($"\nGenre selected : {selectedGenre.Name}");
            Console.WriteLine($"Total Tickets demanded : {ticketsDemanded}");
            Console.WriteLine($"Total Price : {ticketsDemanded * selectedGenre.Price}");
            Console.WriteLine($"Members eligible to watch movie : {ticketsGranted}");
            Console.WriteLine($"Final Price to pay : {ticketsGranted * selectedGenre.Price}");
        }
    }
}
