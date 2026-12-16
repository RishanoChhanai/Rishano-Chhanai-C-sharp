using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RIshano_Chhanai_C__opdrachten
{
    internal class Enemy
    {
        private float _health;
        private float _lvl;
        
        private float _dmg;
        private string _name;

        public Enemy(float health, float dmg, string name, float lvl)
        {
            _health = health;
            _dmg = dmg;
            _name = name;
            _lvl = lvl;
        }
        public void Hit()
        {
            Console.WriteLine(_name + ": doet " + _dmg + " damage");
        }

    }
}
