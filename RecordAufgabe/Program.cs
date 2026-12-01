namespace RecordAufgabe
{
    enum Monat { Jan, Feb, Mar, Apr, Mai, Jun, Jul, Aug, Sep, Okt, Nov, Dez }
    enum Tag { Tag1=1, Tag2, Tag3, Tag4, Tag5, Tag6, Tag7, Tag8, Tag9, Tag10, Tag11, Tag12, Tag13, Tag14, Tag15, Tag16, Tag17, Tag18, Tag19, Tag20, Tag21, Tag22, Tag23, Tag24, Tag25, Tag26, Tag27, Tag28, Tag29, Tag30, Tag31 }

    record Datum(Tag tag, Monat monat, int Jahr);

    
    internal class Program
    {

        static void Main(string[] args)
        {
            Datum NewDate = new Datum(Tag.Tag1, Monat.Dez, 2026);
            Console.WriteLine($"{(int)NewDate.tag} {NewDate.monat} {NewDate.Jahr}"  );
        }
    }
}
