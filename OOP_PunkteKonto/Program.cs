namespace OOP_PunkteKonto
{
    class PunkteKonto
    {
        int[] _punkteStand = new int[10];
        int zaehler;
        public void LeihterVerstoss()
        {
            if (zaehler < 10)
            {
                _punkteStand[zaehler] = 1;
                Console.WriteLine("Der Punktestand um 1 erhöht");
                zaehler++;
                if (zaehler == 10)
                {
                    KontoVoll();
                }
            }
            else return;
        }

        public void KontoVoll()
        {
            Console.WriteLine($"Gesamte Punktestand = {_punkteStand.Sum()}");
            if (_punkteStand.Sum()<12)
                    Console.WriteLine("Der Führerschein soll  für 1 Monat abgeben geworden.");
                    else if (_punkteStand.Sum() < 15)
                        Console.WriteLine("Der Führerschein soll  für 3 Monate abgeben geworden.");
                    else if (_punkteStand.Sum() < 18)
                        Console.WriteLine("Der Führerschein soll  für 6 Monate abgeben geworden.");
                    else 
                        Console.WriteLine("Der Führerschein soll  für 1 Jahr abgeben geworden.");
        }

        public void SchweresDelikt()
        {
            if (zaehler < 10)
            {
                _punkteStand[zaehler] = 2;
                Console.WriteLine("Der Punktestand um 2 erhöht");
                zaehler++;
                if (zaehler == 10)
                {
                    KontoVoll();
                }
            }
            else return;
        }
        public void Punktestand()
        {
            for (int i = 0; i < 10; i++)
            {
                if (_punkteStand[0] == 0)
                {
                    Console.WriteLine("Es gibt keine punkte");
                    break;
                }
                else if (_punkteStand[i] == 1)
                {
                    Console.WriteLine($"Delikt {i + 1}: Leichter Verstoß - 1 Punkt");
                }
                else if (_punkteStand[i] == 2)
                {
                    Console.WriteLine($"Delikt {i + 1}: Schweres Delikt - 2 Punkt");
                }
                else
                {
                    break;
                }
            }
            Console.WriteLine($"Gesamte Punktestand = {_punkteStand.Sum()}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //PunkteKonto konto1 = new PunkteKonto();
            //konto1.Punktestand();
            //int zahler = 0;
            //while (zahler < 10)
            //{
            //    if (Random.Shared.Next(2) == 0)
            //    {
            //        konto1.LeihterVerstoss();

            //    }
            //    else
            //        konto1.SchweresDelikt();
            //    zahler++;

            //}
            //konto1.Punktestand();
            PunkteKonto[] mehrereKonto = new PunkteKonto[3];
            for (int j =0; j < mehrereKonto.Length; j++)
            {
                mehrereKonto[j] = new PunkteKonto();
                //mehrereKonto[j].Punktestand();
                int zahler = 0;
                while (zahler < 10)
                {
                    if (Random.Shared.Next(2) == 0)
                    {
                        mehrereKonto[j].LeihterVerstoss();

                    }
                    else
                        mehrereKonto[j].SchweresDelikt();
                    zahler++;

                }
               // mehrereKonto[j].Punktestand();
            }


        }
    }
}
