using System.Xml.Linq;

namespace OOP_Mensch
{
    enum Geschlecht
    {
        Mann,
        Frau
    }

    class Position
    {
        public int x;
        public int y;

    }


    class Mensch
    {
        string _name;
        string _vorname;
        Geschlecht _geschlecht;
        float _groesse;
        float _gewicht;
        int _alter;
        Position _eventPosition = new Position();
        int _EnergieVorrat = 100;

        public Mensch(string name, string vorname, Geschlecht geschlecht)
        {
            _name = name;
            _vorname = vorname;
            _geschlecht = geschlecht;

        }

        public void setGroesse(float groesse)
        {
            _groesse = groesse;
        }



        public void setGewicht(float gewicht)
        {
            _gewicht = gewicht;
        }

        public void setAlter(int alter)
        {
            _alter = alter;
        }

        public void setEnergieVorrat(int EnergieVorrat)
        {
            _EnergieVorrat = EnergieVorrat;
        }

        public void Vorstellung()
        {
            if ((int)_geschlecht == 0)
                Console.Write($"Hallo! Ich bin ein Mann. ");
            else
                Console.Write($"Hallo! Ich bin eine Frau. ");
            Console.WriteLine($"Mein Name ist {_name} {_vorname}. Ich bin {_alter} Jahre alt. Ich befinde mich in X: {_eventPosition.x}, Y: {_eventPosition.y}. Mein EnergieVorrat ist {_EnergieVorrat}");
            Console.WriteLine($"Mein Gewicht ist {_gewicht}");
        }
        public void BewegenZu(int x, int y)
        {
            if (_EnergieVorrat >= (Math.Abs(_eventPosition.x - x) + Math.Abs(_eventPosition.y - y)))
            {
                _EnergieVorrat -= Math.Abs(_eventPosition.x - x) + Math.Abs(_eventPosition.y - y);
                _eventPosition.x = x;
                _eventPosition.y = y;
                _gewicht--;
            }
        }

        public void Essen(int essenEnergie)
        {
            _EnergieVorrat += essenEnergie;
            if ((_EnergieVorrat + essenEnergie) > 100)
            {
                _EnergieVorrat -= essenEnergie * 2;
                _gewicht++;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Mensch erstePerson = new Mensch("Kepeleva", "Svetlana", Geschlecht.Frau);

            erstePerson.setAlter(50);
            erstePerson.setGewicht(62);
            erstePerson.setEnergieVorrat(70);
            erstePerson.Vorstellung();
            erstePerson.BewegenZu(20, 30);
            erstePerson.Vorstellung();
            erstePerson.Essen(20);
            erstePerson.Vorstellung();
            erstePerson.BewegenZu(100, 30);
            erstePerson.Vorstellung();

        }
    }
}
