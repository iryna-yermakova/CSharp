namespace OOP_DigitalUhr
{
    internal class Uhr
    {
        int stunden;
        int minuten;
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
        public void ZeigeZeit()
        {
            Console.WriteLine($"Es ist {stunden:D2} hh: {minuten:D2} mm Uhr");
        }

        public void Tick()
        {
            if ((stunden < 23) && (minuten == 59))
            {
                stunden++;
                minuten = 0;

            }
            else if ((stunden == 23) && (minuten == 59))
            {
                stunden = 0;
                minuten = 0;

            }
            else
            {
                minuten++;
            }
        }
        public void Vorstellen(int PlusMinuten)
        {
            //if ((minuten + PlusMinuten % 60) < 60 && (stunden + PlusMinuten / 60)< 23)
            //{
            //    minuten = minuten + PlusMinuten % 60;
            //    stunden = stunden + PlusMinuten / 60;
            //}
            if ((minuten + PlusMinuten % 60) == 60 && (stunden + PlusMinuten / 60+1) < 23)
            {
                minuten = 0;
                stunden = stunden + PlusMinuten / 60 + 1;
            }

            else if ((minuten + PlusMinuten % 60) == 60 && (stunden + PlusMinuten / 60+1) == 24)
            {
                minuten = 0;
                stunden = 0;
            }

            else if ((stunden + PlusMinuten / 60) > 24)
            {
                minuten = minuten + PlusMinuten % 60;
                stunden = stunden + PlusMinuten / 60-24;
            }
            else 
            {
                
                minuten = minuten + PlusMinuten%60;
                stunden = stunden + PlusMinuten/60;
            }
        }
        static void Main(string[] args)
        {
            Uhr meineUhr = new Uhr(10, 30);
            //meineUhr.ZeigeZeit();
            //meineUhr.SetzeZeit(26, 0);
            //meineUhr.ZeigeZeit();
            //meineUhr.Tick();
            meineUhr.ZeigeZeit();
            meineUhr.Vorstellen(5*60+20);
            meineUhr.ZeigeZeit();

        }
    }
}
