namespace TicketBookingSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int choice = 0;
            do
            {
                Console.WriteLine("\nEnter 1 for Admin access , 2 for customer access and 3 to exit\n");

                string input = Console.ReadLine();
                bool flag = int.TryParse(input, out choice);

                if (!flag)
                {
                    continue;
                }

                if(choice == 1)
                {
                    Console.WriteLine("\n1. Add the new Genre");
                    Console.WriteLine("2. Remove the existing Genre");

                    do
                    {
                        Console.Write("Enter the corresponding number : ");
                        string str = Console.ReadLine();
                        int parsed;

                        bool res = int.TryParse(str, out parsed);

                        if (res)
                        {
                            if((parsed >= 0) && (parsed <= 2))
                            {
                                if(parsed == 1)
                                {
                                    Admin.Add();
                                }
                                else
                                {
                                    Admin.Remove();
                                }

                                break;
                            }
                        }

                    } while (true);
                }
                else if(choice == 2)
                {
                    Customer.GetDetails();
                }
                else if(choice == 3)
                {
                    Console.WriteLine("\n\n------------Thank You-------------\n\n");
                }

            } while (choice != 3);
        }
    }
}
