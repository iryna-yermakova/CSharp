using System.ComponentModel.Design;
using System.Runtime.CompilerServices;

namespace OOP_Klass_TV
{
    enum switchedON 
    { 
        an,
        aus
    }

    enum Channels
    {
        news,
        films,
        nature,
        kids

    }

    internal class TV
    {
        switchedON switchStand;
        int volumStand;
        Channels AktuellChannel;

        public TV (switchedON switchStand, int volumStand, Channels AktuellChannel)
        {
            this.switchStand = switchStand;
            if (volumStand > 0 && volumStand < 100)
            this.volumStand = volumStand;
            this.AktuellChannel = AktuellChannel;


        }
        public switchedON IsOn()
        {
            Console.WriteLine($"Der TV is {switchStand}");
            return switchStand;
        }
        public switchedON TurnOn()
        {
            switchStand = switchedON.an;
            Console.WriteLine($"TV is {switchStand}");
            return switchStand;
        }

        public switchedON TurnOff()
        {
            switchStand = switchedON.aus;
            Console.WriteLine($"TV is {switchStand}");
            return switchStand;
        }

        public int VolumStandAusgeben()
        {
            Console.WriteLine($"Der aktuelle Volumstand is {volumStand}");
            return volumStand;
        }
        public void RaiseVolume()
        {
            if (volumStand > 0 && volumStand < 100)
            {
                volumStand++;
                Console.WriteLine($"{volumStand}");
               
            }
            else
                Console.WriteLine("100 ist Maximal");
        }

        public void LowerVolume()
        {
            if (volumStand > 0)
            {
                volumStand--;
                Console.WriteLine($"{volumStand}");
            }
            else
                Console.WriteLine("0 ist Minimal");
        }

        public void GetInfo()
        {
            Console.WriteLine($"TV is {IsOn()}, sein Loutstand = {VolumStandAusgeben()}");
        }

        public void WecheslnChannel(Channels newChannel)
        {
            if (switchStand == switchedON.an)
                {
                AktuellChannel = newChannel;
                
            }
            else
                Console.WriteLine("TV ist aus");
        }
        static void Main(string[] args)
        {
            TV meinTV = new TV (switchedON.an, 50, Channels.films);
            meinTV.IsOn();
            meinTV.TurnOn();
            meinTV.IsOn();
            meinTV.TurnOff();
            meinTV.IsOn();
            meinTV.VolumStandAusgeben();
            //meinTV.RaiseVolume();
            //meinTV.RaiseVolume();
            
            
            meinTV.LowerVolume();
            meinTV.LowerVolume();
            meinTV.LowerVolume();
            meinTV.LowerVolume();
            meinTV.VolumStandAusgeben();
            meinTV.GetInfo();
            meinTV.WecheslnChannel(Channels.nature);
            Console.WriteLine(meinTV.AktuellChannel);
        }
    }
}
