using System.ComponentModel.Design;


enum Spieler
{
    X,
    O
}
class Program
{

    static void SpielfeldZeichnen(string[] spielfeld)
    {
        for (int i = 0; i < 9; i++)
        { if (i % 3 != 2)
            { Console.Write(spielfeld[i]);
                Console.Write("|");
            }
            else
            {
                Console.WriteLine(spielfeld[i]);
                Console.WriteLine("--------");

            }
        }
    }

    static int ZugEingeben(string aktuellerSpieller, string[] spielfeld)
    {
        
        while (true)
        { 
        Console.WriteLine("Spieler " + aktuellerSpieller + " waehle ein Freies feld (0-8): ");
        int Zahl = Convert.ToInt32(Console.ReadLine());
        if (Zahl >= 9 || Zahl < 0)
        {
            Console.WriteLine("Ungueltige Eingabe! Bitte waehlen Sie ein freies Feld (0-8): ");
                continue;
        }
        else if (spielfeld[Zahl] != " ")
        {
            Console.WriteLine("Dieses Feld ist schon besetzt!");
                continue;  
            } 
    else
        return Zahl;
           
           
    }
    }

    static bool PrüfeSieg(string[] spielfeld, string aktuellerSpieler)
    {
        // Horizontale Gewinnbedingungen
        for (int i = 0; i < 9; i += 3)
        {
            if (spielfeld[i] == aktuellerSpieler && spielfeld[i + 1] == aktuellerSpieler && spielfeld[i + 2] == aktuellerSpieler)
            {
                return true;
            }
        }
        // Vertikale Gewinnbedingungen
        for (int i = 0; i < 3; i++)
        {
            if (spielfeld[i] == aktuellerSpieler && spielfeld[i + 3] == aktuellerSpieler && spielfeld[i + 6] == aktuellerSpieler)
            {
                return true;
            }
        }
        // Diagonale Gewinnbedingungen
        if ((spielfeld[0] == aktuellerSpieler && spielfeld[4] == aktuellerSpieler && spielfeld[8] == aktuellerSpieler) ||
            (spielfeld[2] == aktuellerSpieler && spielfeld[4] == aktuellerSpieler && spielfeld[6] == aktuellerSpieler))
        {
            return true;
        }
        return false;
    }
    static Spieler SpielerWechseln(Spieler aktuellerSpieler)
        {
            if (aktuellerSpieler == Spieler.X)
            {
                return Spieler.O;
            }
            else
            {
                return Spieler.X;
            }
        }   
    
    static void Main(string[] args)
    {
        bool spielAktiv = true;
        int zugZaehler = 0;
        string[] spielfeld = {
            " ", " ", " ",
            " ", " ", " ",
            " ", " ", " "
                };
        Spieler aktuellerSpieler = Spieler.X;
        while (spielAktiv == true)
        {
            SpielfeldZeichnen(spielfeld);
            
        
        int gewaehlerterIndex = ZugEingeben(aktuellerSpieler.ToString(), spielfeld);
        spielfeld[gewaehlerterIndex] = aktuellerSpieler.ToString();
        zugZaehler++;
        if (PrüfeSieg(spielfeld, aktuellerSpieler.ToString()) == true)
        {
            Console.WriteLine("Spieler " + aktuellerSpieler + " hat gewonnen!");
            spielAktiv = false;
        }
        else if (zugZaehler == 9)
        {
            Console.WriteLine("Unentschieden!");
            spielAktiv = false;
        }
        else
        {
            aktuellerSpieler = SpielerWechseln(aktuellerSpieler);
        }



        }
    }
}