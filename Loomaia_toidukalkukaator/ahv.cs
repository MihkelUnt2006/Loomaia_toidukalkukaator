using System;
using System.Collections.Generic;
using System.Text;

namespace Loomaia_toidukalkukaator
{
    internal class Ahv : ILoom
    {
        public int Banaanid { get; set; }

        public int Kogus { get; set; }

        public string ToiduTuup => "Taimne";

        public Ahv(int banaanid, int kogus)
        {
            if (banaanid < 0)
            {
                Console.WriteLine("Vale banaanide arv!");
                Banaanid = 0;
            }
            else
            {
                Banaanid = banaanid;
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
            return (Banaanid * 0.2) * Kogus;
        }

        public void KuvaInfo()
        {
            Console.WriteLine($"Ahv | Banaane: {Banaanid} | Kogus: {Kogus} | Toit: {ArvutaToiduvajadus():F2} kg");
        }
    }
}