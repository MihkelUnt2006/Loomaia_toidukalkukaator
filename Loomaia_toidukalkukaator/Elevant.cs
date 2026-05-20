using System;
using System.Collections.Generic;
using System.Text;

namespace Loomaia_toidukalkukaator
{
    public class Elevant : ILoom
    {
        public double Kaal { get; set; }

        public double KihvadePikkus { get; set; }

        public int Kogus { get; set; }

        public string ToiduTuup => "Taimne";

        public Elevant(double kaal, double kihvad, int kogus)
        {
            if (kaal <= 0)
            {
                Console.WriteLine("Vale elevandi kaal!");
                Kaal = 2000;
            }
            else
            {
                Kaal = kaal;
            }

            KihvadePikkus = kihvad;

            if (kogus <= 0)
            {
                Kogus = 1;
            }
            else
            {
                Kogus = kogus;
            }
        }

        public double ArvutaToiduvajadus()
        {
            return ((Kaal * 0.10) + (KihvadePikkus * 20)) * Kogus;
        }

        public void KuvaInfo()
        {
            Console.WriteLine($"Elevant | Kaal: {Kaal} kg | Kihvad: {KihvadePikkus} m | Toit: {ArvutaToiduvajadus():F2} kg");
        }
    }
}
