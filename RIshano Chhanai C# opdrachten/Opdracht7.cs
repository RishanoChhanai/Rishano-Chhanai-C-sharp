using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RIshano_Chhanai_C__opdrachten
{
    internal class Opdracht7
    {
        public void Start()
        {
            int[] plekken = new int[6];
            int index = 0;
            int hoogste = 0;
            Random rnd = new Random();
            Console.WriteLine("typ in (worp) om de dobbelsteen te werpen");
            string worp = Console.ReadLine();
            if(worp == "worp")
            {
                for (int i = 0; i < 100; i++)
                {
                    int dobbelsteen = rnd.Next(1, 7);
                    plekken[dobbelsteen - 1]++;
                }
                for(int i = 0; i < plekken.Length; i++)
                {
                    if (plekken[i] > hoogste)
                    {
                        index = i + 1;
                        hoogste = plekken[i];
                    }
                    double percentage = (plekken[i] / (double)100) * 100;
                    Console.WriteLine(i + 1 + ": " + plekken[i] + " keer (" + percentage + "%)");
                }
                Console.WriteLine($"{hoogste} Nummer: {index}");
                   
            }
        }
    }
}
