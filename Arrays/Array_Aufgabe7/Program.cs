using System.Collections;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Array_Aufgabe7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //            Erstellen Sie ein Programm „Hang - Man“: Ein Wort wird in einem Array gespeichert,
            //welches der Computer zufällig generiert.Hier können sie ein Array aus Beispielwörtern
            //erstellen, woraus der Computer eine zufällige Wahl trifft.Der Nutzer gibt nun einen
            //Buchstaben ein. Nach jeder Eingabe wird der Rateerfolg angezeigt.
            //Beispiel:
            //Eingabe: a - a--
            //Eingabe: u - au -
            //Eingabe: s - aus
            //Eingabe: m maus
            string[] woerter =
                    {
                        "maus",
                        "hund",
                        "katze",
                        "haus",
                        "computer",
                        "programm",
                        "schule",
                        "fenster",
                        "banana",
                        "koffer"
                    };

            Random random = new Random();
            int index = random.Next(woerter.Length);
            string gesuchtesWort = woerter[index];

            char[] buchstaben = new char[gesuchtesWort.Length];

            for (int i = 0; i < buchstaben.Length; i++)
            {
                buchstaben[i] = '-';
            }

            Console.WriteLine($"Das gesuchte Wort besteht aus {gesuchtesWort.Length} Buchstaben.");
            Console.WriteLine("Aktueller Stand: " + new string(buchstaben));

            while (new string(buchstaben) != gesuchtesWort)
            {
                Console.WriteLine("Wort raten oder Buchstaben eingeben? (w/b)");
                string auswahl = Console.ReadLine();

                if (auswahl == "w")
                {
                    Console.WriteLine("Bitte geben Sie das Wort ein:");
                    string wortEingabe = Console.ReadLine();

                    if (wortEingabe == gesuchtesWort)
                    {
                        Console.WriteLine("Herzlichen Glückwunsch!");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Leider falsch.");
                    }
                }
                else if (auswahl == "b")
                {
                    Console.WriteLine("Bitte geben Sie einen Buchstaben ein:");

                    char buchstabe = Char.ToLower(Console.ReadKey().KeyChar);
                    Console.WriteLine();

                    bool treffer = false;

                    for (int i = 0; i < gesuchtesWort.Length; i++)
                    {
                        if (gesuchtesWort[i] == buchstabe)
                        {
                            buchstaben[i] = buchstabe;
                            treffer = true;
                        }
                    }

                    if (!treffer)
                    {
                        Console.WriteLine("Dieser Buchstabe kommt nicht vor.");
                    }

                    Console.WriteLine("Aktueller Stand: " + new string(buchstaben));
                }
                else
                {
                    Console.WriteLine("Bitte nur w oder b eingeben.");
                }
            }

            if (new string(buchstaben) == gesuchtesWort)
            {
                Console.WriteLine("Herzlichen Glückwunsch! Sie haben das Wort erraten!");
            }
        }
    }
}
