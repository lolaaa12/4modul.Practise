using System;

namespace DocumentFactoryApp
{
    public class Letter : Document
    {
        public void Open()
        {
            Console.WriteLine("Открывается письмо...");
        }
    }
}
