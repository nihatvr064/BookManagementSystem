namespace Book_Store_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("*** BOOKSTORE SYSTEM ***");
                Console.WriteLine("1. Manage Books");
                Console.WriteLine("2. Manage Authors");
                Console.WriteLine("3. Manage Genres");
                Console.WriteLine("4. Manage Clients and Orders");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                Console.WriteLine(choice);
                if (choice == "1")
                {
                    Books books = new Books();
                    books.ShowMenu();

                }
                else if (choice == "2")
                {
                    Authors authors = new Authors();
                    authors.ShowMenu();

                }
                else if (choice == "3")
                {
                    Genres genres = new Genres();
                    genres.ShowMenu();

                }
                else if (choice == "4")
                {
                    ClientsAndOrders clientsAndOrders = new ClientsAndOrders();
                    clientsAndOrders.ShowMenu();

                }
                else if (choice == "0")
                {
                    Console.WriteLine("Exiting....");
                    break;
                }
            }
        }
    }
}