using System;
using System.Collections.Generic;
using System.Globalization;

namespace RIshano_Chhanai_C__opdrachten
{
    internal class Opdracht2_2
    {
        private string verhaal = "";

        public void Start()
        {
            bool Slaapkamer = true;
            while (true)
            {
                if (Slaapkamer)
                {
                    Console.WriteLine("Je bent in je slaapkamer en wilt naar de winkel.\n wat ga je doen?\n 1. voordeur\n 2. badkamer.\n 3. bed.");
                    string Keuze = Console.ReadLine()?.ToLower();

                    if (Keuze == "voordeur")
                    {
                        Slaapkamer = false;
                        Console.Clear();
                        verhaal = "Je gaat naar de voor deur. Je zit nog in je pyjama.\n 1. toch buiten. \n 2. aankleden en buiten gaan. \n 3. ontbijten. \n 4. typ in terug om terug te gaan.";
                        Console.WriteLine(verhaal);
                        Keuze = Console.ReadLine()?.ToLower();

                        if (Keuze == "toch buiten")
                        {
                            GameOver("Je bent buiten in je pyjama. Alleen mensen lachen je uit en je krijgt een hartaanval.");
                            Slaapkamer = true;
                            continue;
                        }
                        if (Keuze == "Aankleden")
                        {
                            Console.Clear();
                            verhaal = "Je hebt je aangekleed en je gaat naar de supermarkt. je hebt gewonnen!!!";
                            Console.WriteLine(verhaal);
                        }
                        else if (Keuze == "terug")
                        {
                            Slaapkamer = true;
                            Console.Clear();
                            verhaal = "Je gaat terug naar de slaapkamer";
                            Console.WriteLine(verhaal);
                            continue;
                        }
                    }
                    else if (Keuze == "badkamer")
                    {
                        Console.Clear();
                        verhaal = "Je zit in de badkamer. Wil je terug? (typ terug)";
                        Console.WriteLine(verhaal);

                        string badkamerKeuze = Console.ReadLine()?.ToLower();
                        if (badkamerKeuze == "terug")
                        {
                            Slaapkamer = true;
                            Console.Clear();
                        }
                        continue;
                    }
                    else if (Keuze == "bed")
                    {
                        Slaapkamer = false;
                        Console.Clear();
                        verhaal = "Je gaat terug in bed liggen alleen je kan niet slapen.\n 1. forceer jezelf te slapen. \n 2. doomscrollen.\n 3. raam. \n 4. typ in (terug) om terug te gaan.";
                        Console.WriteLine(verhaal);

                        string bedKeuze = Console.ReadLine()?.ToLower();
                        if (bedKeuze == "terug")
                        {
                            Slaapkamer = true;
                            Console.Clear();
                            continue;
                        }

                        if(bedKeuze == "Doomscrollen")
                        {
                            GameOver("Je bent TE lang gaan doomscrollen en kreeg honger. alleen je bent niet dood gegaan door honger maar door een hele auto in je raam. alleen het raakte je net niet en je kreeg gewoon een hartaanval.");
                            Slaapkamer = true;
                            continue;
                        }
                        if (bedKeuze == "raam")
                        {
                            GameOver("Je ging uit het raam springen en helaas viel je op iets hard en brak je jouw nek.");
                            Slaapkamer = true;
                            continue;
                        }
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Dat is geen keuze.");
                        continue;
                    }
                }
            }
        }

        private void GameOver(string bericht)
        {
            Console.Clear();
            verhaal = bericht;
            Console.WriteLine(verhaal + " typ in (opnieuw)");

            string keuze = Console.ReadLine()?.ToLower();
            while (keuze != "opnieuw")
            {
                Console.WriteLine("typ in opnieuw om opnieuw te beginnen");
                keuze = Console.ReadLine()?.ToLower();
            }
            Console.Clear();
        } 
    }
}