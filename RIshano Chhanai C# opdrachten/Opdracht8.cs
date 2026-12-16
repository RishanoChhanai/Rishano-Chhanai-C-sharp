using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RIshano_Chhanai_C__opdrachten
{
    internal class Player
    {
        private string _name = "";
        private int _level;
        private int _lives;

        public Player(string name, int level, int lives)
        {
            _name = name;
            _level = level;
            _lives = lives;
        }
        public void Stats()
        {
            Console.WriteLine(_name + " is level " + " en heeft " + _lives + " lives");
        }

    }
    internal class Opdracht8
    {
        public void Start()
        {
            Player speler1 = new Player("speler1", 5, 3);
            Player speler5 = new Player("speler5", 10, 20);
            Player speler9 = new Player("speler9", 5235, 10000);
            List<Player> statlist = new List<Player>();
            statlist.Add(speler1);
            statlist.Add(speler5);
            statlist.Add(speler9);

            foreach(Player speler in statlist)
            {
                speler.Stats();
            }
        }
        }
    }
