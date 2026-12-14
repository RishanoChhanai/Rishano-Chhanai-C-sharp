using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RIshano_Chhanai_C__opdrachten
{
   
        internal class GameKarakter
        {
            private string _naam = "";
            private int _level;
        private int _lives;

           public GameKarakter(string naam, int level, int lives)
            {
                _naam = naam;
                _level = level;
            _lives = lives;
           
            }

           public void Stats()
            {
               Console.WriteLine(_naam + " is level " +  _level + " en heeft " + _lives + " lives");
            }
        }
       
    }

