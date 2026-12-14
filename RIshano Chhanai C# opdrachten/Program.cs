using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RIshano_Chhanai_C__opdrachten
{
    public class Program
    {
        static void Main(string[] args)
        {
            GameKarakter speler1 = new GameKarakter("speler1", 5, 3);
            GameKarakter speler5 = new GameKarakter("speler5", 24, 1);
            GameKarakter speler6 = new GameKarakter("speler6", 1000, 10000000);

            List<GameKarakter> statlist = new List<GameKarakter>();
            statlist.Add(speler1);
            statlist.Add(speler5);
            statlist.Add(speler6);

            foreach(GameKarakter speler in statlist)
            {
                speler.Stats();
            }
        }
    }
}
