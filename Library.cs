using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public class Library
    {
        // Списък, който съхранява обекти от тип Book
        private List<Book> books = new List<Book>();

        // Метод за добавяне на обект в списъка
        public void AddBook(Book newBook)
        {
            books.Add(newBook);
            Console.WriteLine("Книгата е добавена успешно!");
        }

        // Метод за показване на всички книги
        public void ShowCatalog()
        {
            Console.WriteLine("\n--- КАТАЛОГ НА БИБЛИОТЕКАТА ---");
            if (books.Count == 0)
            {
                Console.WriteLine("Библиотеката е празна.");
            }
            else
            {
                foreach (var book in books)
                {
                    book.PrintInfo();
                }
            }
        }

        public void BorrowBook(string title)
        {
            // Използваме LINQ метод .Find, за да открием книгата.
            // b => b.Title.ToLower() сравнява заглавията без значение от главни/малки букви.
            Book foundBook = books.Find(b => b.Title.ToLower() == title.ToLower());

            if (foundBook != null)
            {
                if (foundBook.IsAvailable)
                {
                    foundBook.IsAvailable = false; // ПРОМЯНА НА СЪСТОЯНИЕТО
                    Console.WriteLine($"Успешно заехте: \"{foundBook.Title}\"");
                }
                else
                {
                    Console.WriteLine("Съжаляваме, тази книга вече е заета.");
                }
            }
            else
            {
                Console.WriteLine("Грешка: Книгата не е намерена в каталога ни.");
            }
        }
        public void ReturnBook(string title)
{
            Book foundBook = books.Find(b => b.Title.ToLower() == title.ToLower());

             if (foundBook != null)
                {
                 foundBook.IsAvailable = true; // Правим я отново налична
                 Console.WriteLine($"Благодарим! Върнахте: \"{foundBook.Title}\"");
                 }
              else
                 {
                   Console.WriteLine("Тази книга не принадлежи на нашата библиотека.");
                 }
            }
    }
}