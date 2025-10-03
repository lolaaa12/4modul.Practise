using System;
using DocumentFactoryApp;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nВыберите тип документа:");
            Console.WriteLine("1 - Отчет");
            Console.WriteLine("2 - Резюме");
            Console.WriteLine("3 - Письмо");
            Console.WriteLine("4 - Счет-фактура");
            Console.WriteLine("0 - Выход");

            string choice = Console.ReadLine();
            DocumentCreator creator = null;

            switch (choice)
            {
                case "1":
                    creator = new ReportCreator();
                    break;
                case "2":
                    creator = new ResumeCreator();
                    break;
                case "3":
                    creator = new LetterCreator();
                    break;
                case "4":
                    creator = new InvoiceCreator();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    continue;
            }

            Document doc = creator.CreateDocument();
            doc.Open();
        }
    }
}
