namespace Loomaia_toidukalkukaator
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<ILoom> loomadeList = new List<ILoom>();

            bool tootab = true;

            while (tootab)
            {
                Console.WriteLine("\n loomaaed");
                Console.WriteLine("1 Lisa lõvi");
                Console.WriteLine("2 Lisa elevant");
                Console.WriteLine("3 Lisa ahv");
                Console.WriteLine("0 - Sulge programm");

                Console.Write("Valik: ");
                string valik = Console.ReadLine();

                switch (valik)
                {
                    case "1":

                        Console.Write("Lõvi kaal: ");

                        if (!double.TryParse(Console.ReadLine(), out double loviKaal))
                        {
                            loviKaal = 150;
                        }

                        Console.Write("Lõvide kogus: ");

                        if (!int.TryParse(Console.ReadLine(), out int loviKogus))
                        {
                            loviKogus = 1;
                        }

                        loomadeList.Add(new Lovi(loviKaal, loviKogus));

                        break;

                    case "2":

                        Console.Write("Elevandi kaal: ");

                        if (!double.TryParse(Console.ReadLine(), out double elevandiKaal))
                        {
                            elevandiKaal = 2000;
                        }

                        Console.Write("Kihvade pikkus: ");

                        if (!double.TryParse(Console.ReadLine(), out double kihvad))
                        {
                            kihvad = 1;
                        }

                        Console.Write("Elevante kokku: ");

                        if (!int.TryParse(Console.ReadLine(), out int elevandiKogus))
                        {
                            elevandiKogus = 1;
                        }

                        loomadeList.Add(new Elevant(elevandiKaal, kihvad, elevandiKogus));

                        break;

                    case "3":

                        Console.Write("Banaanide arv: ");

                        if (!int.TryParse(Console.ReadLine(), out int banaanid))
                        {
                            banaanid = 0;
                        }

                        Console.Write("Ahvide kogus: ");

                        if (!int.TryParse(Console.ReadLine(), out int ahviKogus))
                        {
                            ahviKogus = 1;
                        }

                        loomadeList.Add(new Ahv(banaanid, ahviKogus));

                        break;

                    case "0":

                        if (loomadeList.Count == 0)
                        {
                            Console.WriteLine("Loomi pole!");
                            break;
                        }

                        ILoom max = loomadeList
                            .OrderByDescending(x => x.ArvutaToiduvajadus())
                            .First();

                        ILoom min = loomadeList
                            .OrderBy(x => x.ArvutaToiduvajadus())
                            .First();

                        double avg = loomadeList
                            .Average(x => x.ArvutaToiduvajadus());

                        Console.WriteLine("\nKõige suurem sööja:");
                        max.KuvaInfo();

                        Console.WriteLine("\nKõige väiksem sööja:");
                        min.KuvaInfo();

                        Console.WriteLine($"\nKeskmine toidukulu: {avg:F2} kg");

                        tootab = false;

                        break;


                        

                    
                }
            }

            Console.WriteLine("\n LÕPPARUANNE");

            double koguToit = 0;
            double liha = 0;
            double taimne = 0;

            foreach (ILoom loom in loomadeList)
            {
                loom.KuvaInfo();

                double toit = loom.ArvutaToiduvajadus();

                koguToit += toit;

                if (loom.ToiduTuup == "Liha")
                {
                    liha += toit;
                }
                else
                {
                    taimne += toit;
                }
            }

            Console.WriteLine($"\nLiha kokku: {liha:F2} kg");
            Console.WriteLine($"Taimne kokku: {taimne:F2} kg");

            Console.WriteLine($"\nKogu loomaaia toit: {koguToit:F2} kg");
        }
    }
}
