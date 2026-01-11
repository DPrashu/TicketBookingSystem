namespace TicketBookingSystem
{
    public static class Admin
    {
        public static void Add()
        {
            Console.Write("\nEnter the name of the Genre: ");
            string genre = Console.ReadLine();

            Console.Write("\nEnter the price for the tickets of this Genre: ");
            double price = Convert.ToDouble(Console.ReadLine());

            Console.Write("\nEnter the age limit: ");
            int ageLimit = Convert.ToInt32(Console.ReadLine());

            try
            {
                bool res = GenreCollection.AddGenre(genre, price, ageLimit);
                if (res)
                {
                    Console.WriteLine("\nGenre Added Successfully !!!");
                }
                else
                {
                    Console.WriteLine("\nGenre Already exists");
                }
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine();
                Console.WriteLine(ex.Message);
            }
        }

        public static void Remove()
        {
            Console.Write("\nEnter the name of the Genre you want to remove: ");
            string genre = Console.ReadLine();

            try
            {
                bool res = GenreCollection.RemoveGenre(genre);
                if (res)
                {
                    Console.WriteLine("\nGenre Removed Successfully !!!");
                }
                else
                {
                    Console.WriteLine("\nGenre does not exist");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine();
                Console.WriteLine(ex.Message);
            }
        }
    }
}
