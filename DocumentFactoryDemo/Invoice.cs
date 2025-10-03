using System;

namespace DocumentFactoryApp
{
    public class Invoice : Document
    {
        public void Open()
        {
            Console.WriteLine("Открывается счет-фактура...");
        }
    }
}
