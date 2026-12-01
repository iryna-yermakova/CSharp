using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Array_Aufgabe_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //            Entwickeln Sie ein Programm, das die Zeichen 'a' und 'A' in einem Array 'Text' zählt.
            //Natürlich müssen Sie das Array durch Tastatureingaben vorher entsprechend füllen.
            //Länge des Textes oder Arrays mit: .Length
            //Sie können auch ein String statt eines Arrays nutzen
            //(Ein String ist ein Array aus Chars)
            //Erweiterung:
            //            Lassen Sie den Nutzer entscheiden, welche Buchstaben gesucht werden sollen
            Console.WriteLine("Geben Sie den Text ein:");
            string text = Console.ReadLine();
            int lang = text.Length;
            Console.WriteLine("Geben Sie den Buchstaben ein, nach dem gesucht werden soll:");
            char gesuchterBuchstabe = Console.ReadKey().KeyChar;
            Console.WriteLine();
            int zaehler = 0;
            for (int i = 0; i < lang; i++)
            {
                if (char.ToLower(text[i]) == char.ToLower(gesuchterBuchstabe))
                {
                    zaehler++;
                }
            }
            Console.WriteLine($"Der Buchstabe '{gesuchterBuchstabe}' wurde {zaehler} Mal gefunden.");
        }
    }
}