using System;

internal class Opdracht4
{
    public void Start()
    {
        Console.WriteLine("Wat is jouw geboortejaar?");
        int jaar = int.Parse(Console.ReadLine());
        Console.WriteLine("je bent geboren in " + jaar);

        int leeftijd = BerekenLeeftijd(jaar);
        Console.WriteLine("je bent " + leeftijd + " jaar oud.");

        GeefLeeftijdsBoodschap(leeftijd);
    }

   
    private int BerekenLeeftijd(int geboortejaar)
    {
        int currentjaar = 2026;
        return currentjaar - geboortejaar;
    }

 
    private bool IsAdult(int leeftijd)
    {
        return leeftijd >= 18;
    }

    private void GeefLeeftijdsBoodschap(int leeftijd)
    {
        if (!IsAdult(leeftijd))
        {
            Console.WriteLine("je mag niet stemmen");
            return;
        }

        Console.WriteLine("je mag stemmen");

        if (leeftijd >= 18 && leeftijd < 21)
        {
            Console.WriteLine("je mag nog niet legaal alcohol drinken in Amerika, bijna wel!");
        }
        else if (leeftijd >= 21 && leeftijd < 40)
        {
            Console.WriteLine("je mag legaal alcohol drinken in Amerika.");
        }
        else
        {
            Console.WriteLine("In Amerika kom je op je 40ste/na je 40ste in aanmerking voor bescherming tegen leeftijdsdiscriminatie.");
        }
    }
}