using System;
using System.Collections.Generic;

namespace RIshano_Chhanai_C__opdrachten
{
    public class Opdracht2_5
    {
        string locatie = "slaapkamer";
        List<string> geschiedenis = new List<string>(); // onthoudt de hele route
        string GameOver = "GameOver Typ in (opnieuw)";
        bool dood = false;
        public void Start()
        {
            string[] locaties = { "slaapkamer", "beneden", "balkon", "keuken", "woonkamer", "raam" };
            bool game = true;
            string keuze;
            while (game)

            {
                Console.Clear();
                switch (locatie)
                {
                    //begin opties
                    case "slaapkamer":
                        dood = false;
                        Console.WriteLine("je bent in je slaapkamer je doel is om ontbijt te eten. wat ga je doen? \n1 naar beneden (beneden). \n2 naar de badkamer(badkamer). \n3. naar de balkon (balkon)");
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;

                    //badkamer opties
                    case "badkamer":
                        dood = false;
                        Console.WriteLine("je bent in de badkamer. alleen je hebt hier niks te zoeken. \n1. ga douchen (douchen). \n2. terug (terug) ");
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;

                    //eerste verkeerde weg
                    case "douchen":
                        dood = true;
                        Console.WriteLine("je doet de douch aan en gaat de douch in. Alleen je hebt je kleding nog aan en gaat dood door hart pijn. " + GameOver);
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;

                    //balkon
                    case "balkon":
                        dood = false;
                        Console.WriteLine("je bent op het balkon. je kan hier helemaal niks. \n1 spring eraf (spring). \n2. terug (terug)");
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;
                    //springen van de balkon 
                    case "spring":
                        dood = true;
                        Console.WriteLine("je spring van de balkon af.Je beland veiliog op de grond.Alleen iemand komt en slaat je neer. " + GameOver);
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;
                    //Beneden keuze.
                    case "beneden":
                        dood = false;
                        Console.WriteLine("je bent naar beneden gegaan. je kan \n1 naar de keuken (keuken). \n2 naar de woonkamer (woonkamer). \n3 raam (raam) \n4 terug (terug)");
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;

                    //woonkamer
                    case "woonkamer":
                        dood = false;
                        Console.WriteLine("je zit in de woonkamer.\n1. kijk tv (tv). \n2 terug (terug)");
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;

                    //tv optie
                    case "tv":
                        dood = true;
                        Console.WriteLine("Je doet de tv aan alleen je vergat je doel en bent dood gestorven. " + GameOver);
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;
                    //raam keuze
                    case "raam":
                        dood = true;
                        Console.WriteLine("Je springt uit de raam en je bent  veilig alleen iemand heeft haat aan jou en slaat je dood. je bent dod. " + GameOver);
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;

                    //keuken
                    case "keuken":
                        dood = false;
                        Console.WriteLine("je gaat de goede kant op. Je kan 3 dingen kiezen op te eten.\n1 pannekoek maken. (pannekoek) \n2 cornflakes (cornflakes) \n3 frikandelbroodje met energy (frikandelbroodje)");
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;

                    //pannekoek
                    case "pannekoek":
                        dood = true;
                        Console.WriteLine("je weet niet hoe je moet koken en gaat in de vik. " + GameOver);
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;

                    //cornflakes
                    case "cornflakes":
                        Console.WriteLine("je pakt melk en cornflakes. Alleen je melk is te oud. niet erg. MAAR JE CORNFLAKES IS OP! Dus je gaat dood door hartpijn. " + GameOver);
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;

                    case "frikandelbroodje":
                        Console.WriteLine("je doet de klassieke middelbare scholier ontbijt en eet een frikandelbroodje met een energydrank. Je voelt je goed voor de dag. JE WINT!!!");
                        keuze = Console.ReadLine();
                        Keuze(keuze);
                        break;



                }
            }
        }


        private void Keuze(string keuze)
        {
            if (keuze == "terug" && dood == false)
            {
                if (geschiedenis.Count > 0)
                {
                    locatie = geschiedenis[geschiedenis.Count - 1]; // laatste bezochte locatie pakken
                    geschiedenis.RemoveAt(geschiedenis.Count - 1);  // en uit de lijst verwijderen
                }
                return;
            }
            if (keuze == "opnieuw" && dood == true)
            {
                locatie = "slaapkamer";
                geschiedenis.Clear(); // geschiedenis resetten bij een nieuw spel
                return;
            }

            if (!IsGeldig(locatie, keuze))
            {
                Console.WriteLine("\nDaar kan je niet naartoe vanuit hier.");
                Console.ReadKey();
                return;
            }

            geschiedenis.Add(locatie); // huidige locatie opslaan vóór je verder gaat

            switch (keuze)
            {
                //slaapkamer opties
                case "beneden":  //dit is om naar beneden te gaan
                    locatie = "beneden";
                    break;
                case "balkon":
                    locatie = "balkon";
                    break;
                case "badkamer":
                    locatie = "badkamer";
                    break;
                //beneden opties
                case "keuken":
                    locatie = "keuken";
                    break;
                case "woonkamer":
                    locatie = "woonkamer";
                    break;
                case "raam":
                    locatie = "raam";
                    break;
                case "spring":
                    locatie = "spring";
                    break;

                //badkamer optie
                case "douchen":
                    locatie = "douchen";
                    break;
                //woonkamer optie
                case "tv":
                    locatie = "tv";
                    break;

                //alle keuken opties
                case "pannekoek":
                    locatie = "pannekoek";
                    break;
                case "cornflakes":
                    locatie = "cornflakes";
                    break;
                case "frikandelbroodje":
                    locatie = "frikandelbroodje";
                    break;

                // check voor fout spelling
                default:
                    geschiedenis.RemoveAt(geschiedenis.Count - 1); // ongeldige keuze: niet als bezoek tellen
                    Console.WriteLine("\nDaar kan je niet naartoe of je mist een hoofdletter/spelling fout. Of ik heb de spelling fout gemaakt in de code.");
                    Console.ReadKey();
                    break;

            }

        }

    
        private bool IsGeldig(string vanuit, string keuze)
        {
            switch (vanuit)
            {
                case "slaapkamer":
                    return keuze == "beneden" || keuze == "badkamer" || keuze == "balkon";
                case "badkamer":
                    return keuze == "douchen";
                case "balkon":
                    return keuze == "spring";
                case "beneden":
                    return keuze == "keuken" || keuze == "woonkamer" || keuze == "raam";
                case "woonkamer":
                    return keuze == "tv";
                case "keuken":
                    return keuze == "pannekoek" || keuze == "cornflakes" || keuze == "frikandelbroodje";
                default:
                    return false;
            }
        }
    }
}