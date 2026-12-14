using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RIshano_Chhanai_C__opdrachten
{
    internal class Opdracht6
    {
        public void Start()
        {
            int attemps = 0;
            Console.WriteLine("Het maximum getal is 20!!!");
            Random rnd = new Random();
            int randomnummer = rnd.Next(1, 21);
            bool running = true;

            while (running)
            {
                Console.WriteLine("Typ in een nummer");

                if (int.TryParse(Console.ReadLine(), out int nummer))
                {
                    attemps++;

                    if (nummer == randomnummer)
                    {
                        Console.WriteLine("klopt je wint! " + attemps + " attempt/attempts");
                        break;
                    }
                    if(nummer > randomnummer)
                    {
                        Console.Clear();
                        Console.WriteLine("je bent te hoog! " + attemps + " attempt/attempts");
                    }
                    if (nummer < randomnummer)
                    {
                        Console.Clear();
                        Console.WriteLine("je bent te laag " + attemps + " attempt/attempts");
                    }
                   
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("dat is geen geldig nummer");
                }
            }
        }
    }
}
