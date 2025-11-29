
using System;

namespace Book_Store_System
{
    internal class Book
    {
        public int Id { get; set; }          
        public string Title { get; set; }  
        public string Author { get; set; }  
        public string Genre { get; set; }    
        public decimal Price { get; set; }   
    }
    internal class Books
    {
        private int _nextId = 1;
        private List<Book> _books = new List<Book>();
        
        public void AddNewBook()
        {
            Console.WriteLine("--- Yeni kitab əlavə et ---");
            Book book = new Book();
            Console.Write("Kitabın adı: ");
            book.Title = Console.ReadLine();

            Console.Write("Müəllif: ");
            book.Author = Console.ReadLine();

            Console.Write("Janr: ");
            book.Genre = Console.ReadLine();

            Console.Write("Qiymət: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                book.Price = price;
            }
            else
            {
                Console.WriteLine("Yanlış qiymət daxil etdiniz. 0 olaraq qeyd olunur.");
                book.Price = 0;
            }
            _books.Add(book);
            book.Id = _nextId++;
            Console.WriteLine("Kitab uğurla əlavə olundu!");
            Console.WriteLine("Davam etmək üçün Enter-ə basın.");
            Console.ReadLine();

        }
        public void ViewBooks()
        {
            Console.WriteLine("--- Kitab Siyahısı ---");

            if (_books.Count == 0)
            {
                Console.WriteLine("Hələ heç bir kitab yoxdur.");
            }
            else
            {
                foreach (var book in _books)
                {
                    Console.WriteLine($"ID: {book.Id}");
                    Console.WriteLine($"Adı: {book.Title}");
                    Console.WriteLine($"Müəllif: {book.Author}");
                    Console.WriteLine($"Janr: {book.Genre}");
                    Console.WriteLine($"Qiymət: {book.Price} AZN");
                    Console.WriteLine(new string('-', 30));
                }
            }
            Console.WriteLine("Davam etmək üçün Enter-ə basın.");
            Console.ReadLine();
        }
        public void SearchBook()
        {
            Console.WriteLine("--- Kitab Axtarışı ---");
            if (_books.Count == 0)
            {
                Console.WriteLine("Hələ heç bir kitab yoxdur.");
            }
            else
            {
                Console.WriteLine("Kitabın ID-ni daxil edin:");
                int searchTitle = int.Parse(Console.ReadLine());
                foreach (var book in _books)
                {
                    if (book.Id == searchTitle )
                    {
                        Console.WriteLine($"Tapıldı: {book.Title} - {book.Author}");
                        return;
                    }
                }
            }
            
        }
        public void EditBook()
        {
            Console.WriteLine("--- Kitabı Redaktə Et ---");
            Console.WriteLine("Redaktə etmək istədiyiniz kitabın ID-sini daxil edin:");
            int change=int.Parse(Console.ReadLine());
            Console.WriteLine("Redaktə etmək istədiyiniz sahəni seçin:");
            Console.WriteLine("1-Title\n2-Price");
            int k=int.Parse(Console.ReadLine());
            if (k == 1)
            {

            }
            else if (k == 2)
            {

            }
            else
            {
                Console.WriteLine("Invalid Choise");
            }
            Console.WriteLine("Davam etmək üçün Enter-ə basın.");
            Console.ReadLine();

        }

        public void DeleteBook()
        {
        }
        public void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("1. Kitablar");
                Console.WriteLine("1.1 Yeni Kitab Əlavə Et");
                Console.WriteLine("1.2 Kitab Siyahısı");
                Console.WriteLine("1.3 Kitab Axtar");
                Console.WriteLine("1.4 Kitabı Redaktə Et");
                Console.WriteLine("1.5 Kitabı Sil");
                Console.WriteLine("0. Geri");
                Console.Write("Seçim: ");

                string choice = Console.ReadLine();

                if (choice == "1.1")
                    AddNewBook();
                else if (choice == "1.2")
                    ViewBooks();
                else if (choice == "1.3")
                    SearchBook();
                else if (choice == "1.4")
                    EditBook();
                else if (choice == "1.5")
                    DeleteBook();
                else if (choice == "0")
                    break;
                else
                    Console.WriteLine("Yanlış seçim!");
            }
            Console.WriteLine("Davam etmək üçün Enter-ə basın.");
            Console.ReadLine();
        }
    }
    internal class Authors
    {
        public void AddNewAuthor()
        {
        }
        public void ViewAllAuthors()
        {
        }
        public void ViewAuthorBooks()
        {
        }
        public void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("2.1 Yeni Müəllif Əlavə Et");
                Console.WriteLine("2.2 Bütün Müəllifləri Göstər");
                Console.WriteLine("2.3 Müəllifin Kitablarını Göstər");
                Console.WriteLine("0. Geri");
                Console.Write("Seçim: ");

                string choice = Console.ReadLine();

                if (choice == "2.1")
                    AddNewAuthor();
                else if (choice == "2.2")
                    ViewAllAuthors();
                else if (choice == "2.3")
                    ViewAuthorBooks();
                else if (choice == "0")
                    break;
                else
                    Console.WriteLine("Yanlış seçim!");
            }
            Console.WriteLine("Davam etmək üçün Enter-ə basın.");
            Console.ReadLine();
        }
    }
    internal class Genres
    {
        public void AddNewGenre()
        {
        }
        public void ViewGenres()
        {
        }
        public void BooksByGenre()
        {
        }
        public void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("3.1 Yeni Janr Əlavə Et");
                Console.WriteLine("3.2 Janrları Göstər");
                Console.WriteLine("3.3 Janra Görə Kitablar");
                Console.WriteLine("0. Geri");
                Console.Write("Seçim: ");
                string choice = Console.ReadLine();
                if (choice == "3.1")
                    AddNewGenre();
                else if (choice == "3.2")
                    ViewGenres();
                else if (choice == "3.3")
                    BooksByGenre();
                else if (choice == "0")
                    break;
                else
                    Console.WriteLine("Yanlış seçim!");
            }
            Console.WriteLine("Davam etmək üçün Enter-ə basın.");
            Console.ReadLine();
        }
    }
    internal class ClientsAndOrders
    {
        public void RegisterClient()
        {
        }
        public void NewOrder()
        {
        }
        public void ViewOrders()
        {
        }
        public void OrderDetails()
        {
        }
        public void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("4.1 Yeni Müştəri Qeydiyyatı");
                Console.WriteLine("4.2 Yeni Sifariş");
                Console.WriteLine("4.3 Sifarişləri Göstər");
                Console.WriteLine("4.4 Sifariş Detalları");
                Console.WriteLine("0. Geri");
                Console.Write("Seçim: ");
                string choice = Console.ReadLine();
                if (choice == "4.1")
                    RegisterClient();
                else if (choice == "4.2")
                    NewOrder();
                else if (choice == "4.3")
                    ViewOrders();
                else if (choice == "4.4")
                    OrderDetails();
                else if (choice == "0")
                    break;
                else
                    Console.WriteLine("Yanlış seçim!");
            }
            Console.WriteLine("Davam etmək üçün Enter-ə basın.");
            Console.ReadLine();
        }
    }
}
        

