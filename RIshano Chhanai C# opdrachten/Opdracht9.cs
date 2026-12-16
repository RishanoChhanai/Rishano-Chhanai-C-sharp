using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RIshano_Chhanai_C__opdrachten
{
    internal class Weapon
    {
        private string _name = "";
        private string _type = "";
            private int _damage;
        public void UpgradeItem(int DamageToAdd)
        {
            _damage += DamageToAdd;
        }
        
        public Weapon(string name, int damage, string type)
        {
            _name = name;
            _damage = damage;
            _type = type;
        }
        public void stats()
        {
            Console.WriteLine(_name + " doet " + _damage + " damage en de wapen type is " + _type);
        }
    }
    internal class Opdracht9
    {
        public void Start()
        {
            Weapon wapen1 = new Weapon("Goude prikker", 10, "Melee");
            Weapon wapen2 = new Weapon("Glock", 999, "Ranged");
            Weapon wapen3 = new Weapon("Speer", 20, "Long melee");
            Weapon wapen4 = new Weapon("Stok", 1, "Troll item");


            List <Weapon> wapenStats = new List<Weapon>();
            wapenStats.Add(wapen1);
            wapenStats.Add(wapen2);
            wapenStats.Add(wapen3);
            wapenStats.Add(wapen4);

            foreach(Weapon wapen in wapenStats)
            {
                wapen.stats();
                wapen.UpgradeItem(2000);
                wapen.stats();
                Console.WriteLine("");
            }

        }
    }
}
