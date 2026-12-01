using System.Threading.Channels;

namespace Array_Aufgabe_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            array01
                        Entwickeln Sie ein Programm, um die Namen aller Teilnehmer Ihrer Klasse über die
            Tastatur zu erfassen und in einem Array abzulegen.Anschließend sollen die Werte der
            Liste am Monitor angezeigt werden.
            Console.Write("Geben Sie die Anzahl der Teilnehmer ein: ");
            int anzahl = int.Parse(Console.ReadLine());
            string[] teilnehmer = new string[anzahl];

            for (int i = 0; i < anzahl; i++)
            {
                Console.WriteLine($"Geben Sie die Namen der {i + 1}.Teilnehmer ein:");
                teilnehmer[i] = Console.ReadLine();

            }
            Console.WriteLine("Die eingegebenen Namen sind:");
            for (int i = 0; i < anzahl; i++)
            {
                Console.Write(teilnehmer[i] + " ");
            }


            //Methode 2
            List<string> unsereTeilnehmer = new List<string>();
            Console.WriteLine("Geben Sie die Namen der 1.Teilnehmer ein:");
            unsereTeilnehmer.Add(Console.ReadLine());
            Console.WriteLine("Teilnehmer gespeichert");
            Console.WriteLine("Möchten Sie weitere Teilnehmer hinzufügen? (j/n)");
           do { 
                
                string antwort = Console.ReadLine();
                if (antwort.ToLower() == "j")
                     {
                        Console.WriteLine("Geben Sie die Namen der nächsten Teilnehmer ein:");
                        unsereTeilnehmer.Add(Console.ReadLine());
                
                      }
                 else if (antwort.ToLower() == "n")
                    {
                        break;
                    }
                else
                    {
                        Console.WriteLine("Ungültige Eingabe. Bitte geben Sie 'j' oder 'n' ein.");
                    }
            } while (true) ;
            Console.WriteLine("Die eingegebenen Namen sind:");
            foreach (string name in unsereTeilnehmer)
            {
                Console.Write(name + " ");
            }
        } 
        }
    }
}
