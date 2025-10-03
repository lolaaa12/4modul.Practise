using System;

namespace DocumentFactoryApp
{
    public class Report : Document
    {
        public void Open()
        {
            Console.WriteLine("Открывается отчет...");
        }
    }
}
