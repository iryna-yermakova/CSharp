using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace Array02
{
    internal class Array02_2
    {
        static void Main(string[] args)
        {
            //        Aufgabe 2:
            //Belegen Sie ein Array der Größe 6 mit Zufallszahlen zwischen 1 und 6. 
            //    a) Ermitteln Sie die Summe der Zahlen im Array und geben Sie diese auf den Bildschirm aus
            //    b) Ermitteln Sie den Mittelwert und geben Sie diesen auf den Bildschirm aus
            //    c) Ermitteln Sie die kleinste Zahl im Array und geben Sie dies auf den Bildschirm aus
            //    d) Ermitteln Sie die größte Zahl und geben Sie dies auf den Bildschirm aus
            
            //
            int[] zahlen = new int[6];
            for (int i = 0; i < zahlen.Length; i++)
                 {
                zahlen[i] = Random.Shared.Next(1, 7);
                Thread.Sleep(500);
                  }
            foreach (int z in zahlen) Console.Write(z + " ");
            Console.WriteLine();

            //A
            int summe = 0;
            for (int i = 0; i < zahlen.Length; i++)
            {
                summe += zahlen[i];
            }
            Console.WriteLine("Summe: " + summe);

            //B
            double mittelwert = (double)summe / zahlen.Length;
            Console.WriteLine("Mittelwert: " + mittelwert);

            //C
            int kleinsteZahl = zahlen[0];
            for (int i = 0; i < zahlen.Length; i++)
            {
                
                if (zahlen[i] < kleinsteZahl)
                {
                    kleinsteZahl = zahlen[i];
                }
            }
            Console.WriteLine("Kleinste Zahl: " + kleinsteZahl);


            //D
            //C
            int grossteZahl = zahlen[0];
            for (int i = 0; i < zahlen.Length; i++)
            {
                
                if (zahlen[i] > grossteZahl)
                {
                    grossteZahl = zahlen[i];
                }
            }
            Console.WriteLine("Die grösste Zahl: " + grossteZahl);
        }
    }

}
