using System;

namespace LibrarySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Library myLibrary = new Library();
            bool running = true;

            Console.WriteLine("=== Библиотечна Система ===");

            while (running)
            {
                Console.WriteLine("\n1. Добави книга");
                Console.WriteLine("2. Списък с всички книги");
                Console.WriteLine("3. Zaemi kniga");
                Console.WriteLine("4.Vurni kniga");
                Console.WriteLine("5. Изход");
                Console.Write("Избери опция: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Заглавие: ");
                        string title = Console.ReadLine();
                        Console.Write("Автор: ");
                        string author = Console.ReadLine();
                        myLibrary.AddBook(new Book(title, author));
                        break;
                    case "2":
                        myLibrary.ShowCatalog();
                        break;
                    case "3":
                        Console.Write("Въведете заглавие за заемане: ");
                        string titleToBorrow = Console.ReadLine();
                        myLibrary.BorrowBook(titleToBorrow); // Викаме новия метод
                        break;
                    case "4":
                        Console.Write("Въведи заглавие на книгата, която връщаш: ");
                        string toReturn = Console.ReadLine();
                        myLibrary.ReturnBook(toReturn);
                        break;
                    case "5":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Грешен избор!");
                        break;
                }
            }
        }
    }
}
