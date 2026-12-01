namespace Methoden_Funktionen_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Schreiben sie eine Funktion, die Pfund in Kilo umrechnet.
            //1lbs = 0,453592kg ODER 1 kg = 2,20462lbs
            int a = 10;
            Console.WriteLine($"{a} Pfund sind {PfundKilo(a):F2} Kilo");

            //Schreiben sie eine Funktion, die Pfund Sterling in Euro umrechnet.
            //GBP = 1,19 EUR
            int b = 500;
            Console.WriteLine($"{b} GBP sind {GBPeuro(b):F2} Euro");

            //Schreiben sie eine Funktion, die Fahrenheit in Celsius umrechnet. (Fahrenheit - 32) * 5 / 9 = Celius
            //Beispiel: 100°F = 37,778°C
            int c = 0;
            Console.WriteLine($"{c} Fahrenheit sind {FahrenheicCelsius(c):F3} Celsius");

            //Schreiben sie eine Funktion die Celsius in Fahrenheit umrechnet. Celsius * 9 / 5 + 32 = Fahrenheit
            //Beispiel: 100°C = 212°F

            int d = 100;
            Console.WriteLine($"{d} Celsius sind {CelsiusFahrenheit(d)} Fahrenheit");

            //Schreiben sie eine Prozedur, die einen Wert, Wechselkurs und Name der Zielwährung entgegennimmt und diese auf der Konsole ausgibt

            Wechselgeld(100, 1.19, "Euro");

            //Schreiben sie eine Funktion, die über die Größe und das Gewicht den BMI berechnet. BMI = Gewicht(in kg) / Größe(in m) ²

            int e = 158;
            int f = 49;
            Console.WriteLine($"Für Größe {e} sm und Gewicht {f}kg BMI ist {BMImarker(e, f):F2}");

            //Schreiben sie eine Prozedur, die anhand ihres BMIs eine Gewichtskategorie ausgibt (z.B. „Untergewicht“ unter 18.5,
            //„Normalgewicht“ 18.5-24.9, „Übergewicht“ 25.0-29.9, …)

            GewichtsKategorie(BMImarker(e, f));

            //Schreiben sie eine Funktion, die einen Array von Strings entgegennimmt und einen zufälligen Wert aus dem Array ausgibt

            string[] woerte = { "Hallo", "Welt", "Wie"};
            Console.WriteLine($"Zufälliger String: {ZufallString(woerte)}"); ;
        }
        public static double PfundKilo(double pfund)
        { 
            return pfund * 0.453592;
        }

        public static decimal GBPeuro(decimal gbp)
        {
            return gbp * 1.19m;
        }

        public static double FahrenheicCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }
        public static double CelsiusFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }

        public static void Wechselgeld(int wert, double kurs, string zielwaehrung)
        {
            Console.WriteLine($"Wert sind {wert}, Kurs ist {kurs}, Zielwährung ist {zielwaehrung}");
        }

        public static double BMImarker(double groesse, double gewicht)
        {
            return gewicht /( (groesse / 100) * (groesse / 100));
        }

        public static void GewichtsKategorie(double BMImarker)
        {
            if (BMImarker < 18.5)
                Console.WriteLine("Untergewicht");
            else if (BMImarker >= 18.5 && BMImarker < 25)
                Console.WriteLine("Normalegewicht");
            else
                Console.WriteLine("Übergewicht");
        }

        public static string ZufallString(string[] StringsArray)
        {
            Random ZufallString = new Random();
            int index = ZufallString.Next(0, StringsArray.Length);
            return StringsArray[index];
        }

    }
}
