using System;
using System.Collections.Generic;
using System.Text;

namespace Loomaia_toidukalkukaator
{
    public class Lovi : ILoom
    {
        public double Kaal { get; set; }
        public int Kogus { get; set; }
        public string ToiduTuup => "Liha";
        public Lovi(double kaal, int kogus)
        {
            if (kaal <= 0 || kaal > 400)
            {
                Console.WriteLine("Vale lõvi kaal!");
                Kaal = 150;
            }
            else
            {
                Kaal = kaal;
            }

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
            return (Kaal * 0.05) * Kogus;
        }
        public void KuvaInfo()
        {
            Console.WriteLine($"Lõvi | Kaal: {Kaal} kg | Kogus: {Kogus} | Toit: {ArvutaToiduvajadus():F2} kg");
        }
    }
}
