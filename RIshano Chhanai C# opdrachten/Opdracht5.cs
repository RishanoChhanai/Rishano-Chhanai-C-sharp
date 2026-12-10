using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RIshano_Chhanai_C__opdrachten
{
    internal class Opdracht5
    {
        public void Start()
        {
            Console.WriteLine("Voer de eerste nummer in");
            int[] invoer = new int[2];
            invoer[0] = int.Parse(Console.ReadLine());

            Console.WriteLine("voer in tweede nummer");
            invoer[1] = int.Parse(Console.ReadLine());

            int tafel = invoer[0];
            int totEnMet = invoer[1];

            for (int i = 1; i <= totEnMet; i++)
            {
                Console.WriteLine(tafel + "x" + i + "=" + (tafel * i));
            }
        }
    }
}
