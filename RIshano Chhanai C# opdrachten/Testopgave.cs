using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RIshano_Chhanai_C__opdrachten
{
    internal class Testopgave
    {
        private List<string> woorden = new List<string>() { "Hallo als je dit ziet werkt het" };
        private List<bool> Boolean = new List<bool>() { true, false };
        private List<int> nummertjes = new List<int>(){10, 20, 30};
        public void Start()
        {
            woorden.Add("Dag");
            Boolean.RemoveAt(1);
            nummertjes.Add(40);


            foreach (int i in nummertjes)
            {
                Console.WriteLine(i);
                
            }
            foreach(bool j in Boolean)
            {
                Console.WriteLine(j);

            }
            foreach (string k in woorden) 
            {
                Console.WriteLine(k);
            }
        }
    }
}
