using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace OOP_DigitalUhr
{
    internal class Uhr
    {
        int stunden;
        int minuten;
        int weckStunden;
        int weckMinuten;
        bool weckerAktiv;
        public Uhr(int stunden, int minuten)
        {
            this.stunden = stunden;
            this.minuten = minuten;
        }

        public void SetzeZeit(int newStunden, int newMinuten )
        {
            if ((newStunden >= 0 && newStunden < 24) && (newMinuten >= 0 && newMinuten < 60))
            {
                stunden = newStunden;
                minuten = newMinuten;
            }
            else
                Console.WriteLine("Die neue Zeit ist ungültig");
        }

        public void StelleWecker(int weckStunden, int weckMinuten)
        {
            if ((weckStunden >= 0 && weckStunden < 24) && (weckMinuten >= 0 && weckMinuten < 60))
            {
                this.weckStunden = weckStunden;
                this.weckMinuten = weckMinuten;
                weckerAktiv = true;
            }
            else
                Console.WriteLine("Die neue Zeit ist ungültig");
        }

        public void WeckerAus()
        {
            
            weckerAktiv = false;
           
        }

        public void Schlummenrn()
        {
            if (weckMinuten < 55)
            {
                weckMinuten += 5;

            }
            else
            {
                weckMinuten = weckMinuten + 5 - 60;
                stunden++;
            }
            
        }
        public void ZeigeZeit()
        {
            Console.WriteLine($"Es ist {stunden:D2} hh: {minuten:D2} mm Uhr");
        }

        public void Tick()
        {

            if (minuten < 59)
            {
                minuten ++;

            }
            else 
            {
                minuten = 0;
                if (stunden < 23)
                {
                    stunden++;
                }
                else
                {
                    stunden = 0;
                }
               

            }
          
            if (weckerAktiv == true && stunden == weckStunden && minuten == weckMinuten)
            {
                
                 Console.WriteLine("RIIIIIIIIING!!!!");
                if (Random.Shared.Next(2) == 0)
                {
                    WeckerAus();
                }
                else
                    Schlummenrn();

            }
        }
        public void Vorstellen(int PlusMinuten)
        {
            for (int i = 0; i < PlusMinuten; i++)
            {
                Tick();
            }
            
        }
        static void Main(string[] args)
        {
            Uhr meineUhr = new Uhr(22, 30);
            meineUhr.StelleWecker(23, 00);
            while (true)
            {
                meineUhr.Tick();
                meineUhr.ZeigeZeit();
                Thread.Sleep(20);

            }
        }
    }
}
