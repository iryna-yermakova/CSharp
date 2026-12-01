using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Array_Aufgabe_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// Aufgabe 3
            ////Entwickeln Sie ein Programm welches folgende Struktur:
            //// array of integer / int[] = { 5,4,3,2,1,9,8,7,6,0}
            //// zunächst erzeugt und danach modifiziert!
            //// a) Die Modifikation tauscht genau dann zwei aufeinanderfolgende Zahlen miteinander aus, wenn die nachfolgende Zahl kleiner als die vorherige ist. 
            ////z.B. 5,4 soll zu 4,5 werden - jedoch 1,9 bleibt bestehen, da 1 kleiner als 9 ist!
            //// b) Lösen Sie evtl.auftretende „Phänomene“, welche durch Überschreiten der Array - Grenzen auftreten.Scheuen Sie nicht davor zurück jeden
            ///einzelnen Schritt auf einem Zettel zu notieren.Geben Sie Ihr Ergebnis auf dem Bildschirm aus
            //// c) Wenn das Programm einwandfrei läuft, lassen Sie Ihre Routine aus a) und b) genau 10 Mal hintereinander laufen(in einer Zählschleife) und
            ///betrachten Sie Ihr Ergebnis.
            ////d) Schreiben Sie Ihr Programm so um, sodaß diesmal die Zahlen getauscht werden, wenn die zweite Zahl größer als die erste ist.Also: 5,4 bleibt
            ///bestehen -jedoch 1,9 wird zu 9,1
            ////e) Lassen Sie auch diese Routine 10x durch eine Zählschleife iterieren.Wie lautet Ihr Ergebnis?
            ////f) Kommentieren Sie Ihren bislang geschriebenen Source-Code aus und entwickeln Sie, auf Basis Ihres vorangegangenen, ein Programm, welches die 
            ///Zeichenkette:”Mohrhuhn4Ever” ähnlich wie in Teilaufgabe a), b) und c) behandelt.Wie sieht Ihr Ergebnis aus ?

            int[] zahlen = { 5, 4, 3, 2, 1, 9, 8, 7, 6, 0 };
            
            //А + B + C
            for (int y = 0; y < 10; y++)
            {
                for (int i = 0; i < zahlen.Length - 1; i++)

                {

                    if (zahlen[i] > zahlen[i + 1])
                    {
                        int temp = zahlen[i];
                        zahlen[i] = zahlen[i + 1];
                        zahlen[i + 1] = temp;

                    }
                }
            }

            foreach (int zahl in zahlen)
            {
                Console.Write(zahl + " ");
            }

            Console.WriteLine();


            //А andere Methode
            int[] numbers = { 5, 4, 3, 2, 1, 9, 8, 7, 6, 0 };
            int zahler;
            do

            {
                zahler = 0;

                for (int i = 0; i < numbers.Length - 1; i++)

                {

                    if (numbers[i] > numbers[i + 1])
                    {
                        zahler++;
                        int temp = numbers[i];
                        numbers[i] = numbers[i + 1];
                        numbers[i + 1] = temp;

                    }

                }

            } while (zahler != 0);


            foreach (int number in numbers)
            {
                Console.Write(number + " ");
            }

            Console.WriteLine();

            //D
            int[] ruckkehrZahl = { 5, 4, 3, 2, 1, 9, 8, 7, 6, 0 };
            for (int y = 0; y < 10; y++)
            {
                for (int i = 0; i < ruckkehrZahl.Length - 1; i++)

                {

                    if (ruckkehrZahl[i] < ruckkehrZahl[i + 1])
                    {
                        int temp = ruckkehrZahl[i];
                        ruckkehrZahl[i] = ruckkehrZahl[i + 1];
                        ruckkehrZahl[i + 1] = temp;

                    }
                }
            }

            foreach (int zahl in ruckkehrZahl)
            {
                Console.Write(zahl + " ");
            }
            Console.WriteLine();

            //F
            string text = "Mohrhuhn4Ever";
            char[] textArray = text.ToCharArray();
            for (int y = 0; y < 13; y++)
            {
                for (int i = 0; i < textArray.Length - 1; i++)

                {

                    if (textArray[i] > textArray[i + 1])
                    {
                        char  temp = textArray[i];
                        textArray[i] = textArray[i + 1];
                        textArray[i + 1] = temp;

                    }
                }
            }
            foreach (char buchstabe in textArray)
            {
                Console.Write(buchstabe + "");
            }
        }
    }
}
