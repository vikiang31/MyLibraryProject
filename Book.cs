using System;

namespace LibrarySystem
{
    // Това е нашият КЛАС (Шаблонът)
    public class Book
    {
        // 1. СВОЙСТВА (Properties) - Данните, които всяка книга има
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; }

        // 2. КОНСТРУКТОР - Специален метод, който се вика само когато създаваме "new Book"
        public Book(string title, string author)
        {
            // "this.Title" е свойството горе, а "title" е това, което потребителят е написал
            this.Title = title;
            this.Author = author;
            this.IsAvailable = true; // Всяка нова книга започва като налична
        }

        // 3. МЕТОД - Поведението на книгата (какво може да прави тя)
        public void PrintInfo()
        {
            string status = IsAvailable ? "[Налична]" : "[Заета]";
            Console.WriteLine($"{status} \"{Title}\" от {Author}");
        }
    }
}