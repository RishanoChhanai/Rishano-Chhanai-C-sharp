using System;
using System.Linq;

internal class Opdracht3
{

    public void Start()
    {
        bool gamerunt = true;
        while (gamerunt == true)
        {
            Console.WriteLine("wat voor weer is het? \nzonnig. \nbewolkt. \nregen");
            string antwoord = Console.ReadLine();
            if (antwoord.Any(char.IsDigit))
            {
                Console.WriteLine("Ongeldige invoer: er mogen geen cijfers in het weertype zitten.");
                return;
            }

            if (antwoord != "zonnig" && antwoord != "bewolkt" && antwoord != "regen")
            {
                Console.WriteLine("Ongeldige invoer: kies uit zonnig, bewolkt of regen.");
                return;
            }
            Console.WriteLine("Wat voor temperatuur is het?");
            string tempInvoer = Console.ReadLine();

            if (tempInvoer.Any(char.IsLetter))
            {
                Console.WriteLine("Ongeldige invoer: temperatuur mag geen letters bevatten.");
                return;
            }
            if (!int.TryParse(tempInvoer, out int temp))
            {
                Console.WriteLine("Ongeldige invoer: voer een geldig getal in.");
                return;
            }
            //zonnig optie
            if (temp > 20 && antwoord == "zonnig")
            {
                Console.WriteLine("Het is warm, je hoeft geen jas aan. Drink genoeg water!");
               
                
                //bewolkt o
            }
            else if (temp > 20 && antwoord == "bewolkt")
            {
                //bewolkt optie
                Console.WriteLine("Doe een dunne jas aan want het kan mogelijk regenen");
               
            }
            //regen optie
            else if (temp > 20 && antwoord == "regen")
            {
                Console.WriteLine("Doe nogsteeds een jas aan want het regent en anders een paraplu.");
                
            }
            else
            {
                Console.WriteLine("Doe een jas aan want het is best koud");
               
                
            }
        }
    }
}