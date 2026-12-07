namespace OOP_Papier
{
    internal class Papier
    {
        double laenge;
        double breit;
        public Papier(double laenge, double breit)
        {
            this.laenge = laenge;
            this.breit = breit;
        }
        //public void FlaescheDerPapier()
        //{
        //    double flaesche = laenge * breit;
        //    Console.WriteLine($"Das Papier mit der Länge {laenge:F2} cm und Breite {breit:F2} cm hat eine Fläche von {flaesche:F2} Quadratmeter.");
        //}
        public double FlaescheDerPapier()
        {
            return laenge * breit/10000;
        }
        public void FlaescheAusgabe()
        {
            Console.WriteLine($"Das Papier mit der Länge {laenge:F2} cm und Breite {breit:F2} cm hat eine Fläche von {FlaescheDerPapier():F2} Quadratmeter.");
        }


        static void Main(string[] args)
        {
            
            Papier papier1 = new Papier (10, 50);
            papier1.FlaescheAusgabe();
            Papier papier2 = new Papier(41.5, 24.6);
            papier2.FlaescheAusgabe();
        }
    }
}

