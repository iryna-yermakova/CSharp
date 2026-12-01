using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Methoden_Procedure_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Aufgabe 1
            //Schreiben sie eine Prozedur, die einen Integer Array in einer Zeile ausgibt, jeder zahl eine breite
            //von 4 Ziffern gibt, sie mit Bindestrichen voneinander trennt und am Ende einen Zeilenumbruch macht.

            //Aufgabe 2
            //Schreibe eine Prozedur, die eine integer zahl übergeben bekommt und sie als binärzahl ausgibt.
            //---PrintArray(new int[] { 100, 80, 3, 4, 5 });


            //Aufgabe 3
            PrintBinary(16);


            //Aufgabe 4
            //Schreibe eine Funktion die eine integer Zahl entgegennimmt und einen Integer Array mit der länge der übergebenen Zahl
            //erstellt und ihn mir Zufallszahlen befüllt um ihn dann zurück zu geben.
            //1PrintArray(RandomArray(15));
            int[] RandZahl = RandomArray(6);
            foreach(int zahl in RandZahl)
            {
                    Console.Write($"{zahl,4}");
                }
            Console.WriteLine();

            //Aufgabe 5
            //Erweitern sie die Funktion von Aufgabe 4 so, dass die Funktion auch einen max und einen min wert entgegen nimmt und diese 
            //beiden zahlen den minimalen zufallswert und den maximal vorkommenden zufallswert darstellen
            int[] RandMassivMimMax = RandomArrayMinMax(7, 10, 20);
            foreach (int zahl in RandMassivMimMax)
            {
                            Console.Write($"{zahl,4}");
            }
        }

        public static void PrintArray(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write($"{array[i],4}");
                if (i < array.Length - 1)
                {
                    Console.Write("-");
                }
            }
            Console.WriteLine();
        }
        public static void PrintBinary(int number)
        {
            string zahlBinaer = "";
            while (number / 2 > 0)
            {
                zahlBinaer = zahlBinaer + (number % 2).ToString();
                number = number / 2;
            }
            if (number == 1)
            {
                zahlBinaer = zahlBinaer + "1";
            }

            int n = 4 - (zahlBinaer.Length % 4);
            if (n != 4)
            {
                for (int i = 0; i < n; i++)
                {
                    zahlBinaer = "0" + zahlBinaer;
                }
            }

            for (int i = zahlBinaer.Length - 1; i >= 0; i--)
            {
                if (i % 4 == 0)
                {
                    Console.WriteLine(" ");
                }
                Console.Write(zahlBinaer[i]);
            }
            Console.WriteLine();
        }

        public static string FunctionReturnBinary(int number)
        {
            string zahlBinaer = "";
            string zahlBinaerRückgabe = "";
            while (number / 2 > 0)
            {
                zahlBinaer = zahlBinaer + (number % 2).ToString();
                number = number / 2;
            }
            if (number == 1)
            {
                zahlBinaer = zahlBinaer + "1";
            }
            for (int i = zahlBinaer.Length - 1; i >= 0; i--)
            {
                zahlBinaerRückgabe = zahlBinaerRückgabe + zahlBinaer[i];
            }
            return (zahlBinaerRückgabe);
        }

        public static int[] RandomArray(int length)
        {
            int[] RandArray = new int[length];
            Random Random = new Random();
            for (int i = 0; i < RandArray.Length; i++)
            {
            RandArray[i] = Random.Next(0, 100);
            }
            return RandArray;
        }


        public static int[] RandomArrayMinMax(int length, int min, int max)
        {
            int[] RandArray = new int[length];
            Random Random = new Random();
            for (int i = 0; i < length; i++)
            {
                RandArray[i] = Random.Next(min, max);
            }
            return RandArray;
        }
    }
}

