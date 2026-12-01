using System.Net.NetworkInformation;

namespace enumName
{
        
    enum Monat
    {
        Januar, Februar, März, April, Mai, Juni, Juli, August, September, Oktober, November, Dezember
    }
    //Aufgabe2
    enum Farbe
    {
        Rot, Blau, Grün, Gelb, Cyan
    }
    enum WochenTag
    {
        Montag, Dienstag, Mittwoch, Donnerstag, Freitag, Samstag, Sonntag
    }

    enum Schwierigkeitsgrade
    {
        Leicht, Mittel, Schwer, Experte
    }

    enum StatusDodumente
    {
        Erstellt, In_Bearbeitung, Überprüft, Veröffentlicht, Archiviert 
    }

    enum Himmelsrichtungen
    {
        Nord, Ost, Süd, West
    }
    struct Datum
    {
        public int Tag;

        public WochenTag WochenTag;
        public Monat Monat;
        public int Jahr;
    }
    internal class Program
    {

        //Aufgabe2
        //Farben-Enum
        //Erstelle eine Enum, die die Grundfarben Rot, Blau, Grün sowie deren Mischformen wie Gelb, Magenta und Cyan enthält.
        //Nutze diese Enum in einer Methode, die die Farbe auf der Konsole ausgibt.

        static void FarbeAusgeben()
        {
            Console.WriteLine(Farbe.Gelb);
            Console.WriteLine((Farbe)0);
            Console.WriteLine((Farbe) Random.Shared.Next(4));
        }

        //Aufgabe 3.
        //Schwierigkeitsgrade in einem Spiel
        //Erstelle eine Enum, die verschiedenen Schwierigkeitsgrade eines Spiels abbildet: Leicht, Mittel, Schwer, Experte.
        //Verwende diese Enum, um beispielsweise die ausgewählte Schwierigkeit anzuzeigen.

        static void SpielLevel()
        {
            Console.WriteLine((Schwierigkeitsgrade)Random.Shared.Next(4));
        }


        //Aufgabe 4
        //Status eines Dokumentes
        //Definiere eine Enum, die den Status eines Dokumentes beschreibt: Erstellt, In Bearbeitung, Überprüft, Veröffentlicht,
        //Archiviert. Zeige, wie man den aktuellen Status eines Dokumentes speichern und abfragen kann.



        static void Main(string[] args)
        {

            //Aufgabe1
            Datum date = new Datum();
            date.Tag = 15;
            //date.WochenTag;
            date.Monat = Monat.Januar;
            date.Jahr = 1788;
            Console.WriteLine($"{date.Tag} {date.WochenTag} {date.Monat} {date.Jahr}");


            //Aufgabe2
            FarbeAusgeben();

            //Aufgabe3
            SpielLevel();

            //Aufgabe4
            StatusDodumente meinUnterlage = StatusDodumente.In_Bearbeitung;
            Console.WriteLine($"Meine Unterlagen sind {meinUnterlage}");
            meinUnterlage = StatusDodumente.Veröffentlicht;
            Console.WriteLine($"Meine Unterlagen sind {meinUnterlage}");

            //Aufgabe5
            Himmelsrichtungen AktuelleBewegingsRichtung = (Himmelsrichtungen)Random.Shared.Next(4);
            Console.WriteLine($"Charackter soll nach {AktuelleBewegingsRichtung} gehen");
        }
    }
}

