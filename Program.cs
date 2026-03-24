using System;
using System.Windows.Forms;

namespace BookApp2
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // 1. Создаем объект класса Book
            Book myBook = new Book();

            // 2. Присваиваем значения полям
            myBook.title = "Мастер и Маргарита";
            myBook.author = "Михаил Булгаков";
            myBook.year = 1967;

            // 3. Вызываем метод DisplayInfo()
            Console.WriteLine("Информация о книге:");
            myBook.DisplayInfo();

            // 4. Выводим каждое поле отдельно
            Console.WriteLine("\nПоля по отдельности:");
            Console.WriteLine($"Название: {myBook.title}");
            Console.WriteLine($"Автор: {myBook.author}");
            Console.WriteLine($"Год: {myBook.year}");

            Console.WriteLine("\nНажмите любую клавишу для открытия окна...");
            Console.Read();

            // Запускаем форму
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}