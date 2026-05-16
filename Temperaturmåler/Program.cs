namespace Temperaturmåler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            { 
            Console.WriteLine("Indtast temperatur i celcius. Brug talværdier. Skriv stop for at slutte programmet.");
                string input = Console.ReadLine().ToLower();
                if (input == "stop") 
            {
                    Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Tak fordi du brugte temperaturmåleren."); 
                break; }
            double temperatur = Convert.ToDouble(input);
                
            if (temperatur == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Perfekt! Temperaturen er lige på frysepunktet. Ideelt men skal overvåges.\n");
                Console.ResetColor();
            }
            else
                if (temperatur < 0)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Temperaturen er god, men for lav og kan forårsage skader på udstyret\n");
                Console.ResetColor();
            }
            else
                if (temperatur > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Temperaturen er for høj og fryser ikke produkterne.\n");
                Console.ResetColor();
            }
            /* husk    "=" bruges til at tildeler(assign) feks en farve. Det er en egenskab (property). Derfor bruges = i stedet for ()
             *         Modsat bruges () som til at kalde en method. Det er en handling (actions) 
             
                        While(true) {} er uendelighedsloopen. */
        }
        }
    }
}
