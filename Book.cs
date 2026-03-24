using System;

namespace BookApp2
{
    public class Book
    {
        // Поля класса
        public string title;
        public string author;
        public int year;

        // Конструктор с начальным значением для title
        public Book()
        {
            title = "Неизвестно";
            author = "";
            year = 0;
        }

        // Метод для вывода информации о книге
        public void DisplayInfo()
        {
            Console.WriteLine($"Название: {title}, Автор: {author}, Год: {year}");
        }
    }
}
