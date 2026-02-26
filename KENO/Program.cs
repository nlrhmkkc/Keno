using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace KENO
{
    class Program
    {
        static int Szorzo(NapiKeno keno, List<int> tippek)
        {
            Dictionary<String, int> nyeroParok = new Dictionary<string, int>(){
                {"10-10",1000000}, {"10-9",8000}, {"10-8",350}, {"10-7",30}, {"10-6",3}, {"10-5",1}, {"10-0",2},
                {"9-9",100000}, {"9-8",1200}, {"9-7",100}, {"9-6",12}, {"9-5",3}, {"9-0",1},
                {"8-8",20000}, {"8-7",350}, {"8-6",25}, {"8-5",5}, {"8-0",1},
                {"7-7",5000}, {"7-6",60}, {"7-5",6}, {"7-4",1}, {"7-0",1},
                {"6-6",500}, {"6-5",20}, {"6-4",3}, {"6-0",1},
                {"5-5",200}, {"5-4",10}, {"5-3",2},
                {"4-4",100}, {"4-3",2},
                {"3-3",15}, {"3-2",1},
                {"2-2",6},
                {"1-1",2}
            };
            int jatekTipus = tippek.Count;
            int talalatokSzama = keno.TalalatSzam(tippek);
            string kulcs = jatekTipus + "-" + talalatokSzama;

            if (nyeroParok.ContainsKey(kulcs))
                return nyeroParok[kulcs];
            else
                return 0;
        }

        static void Main(string[] args)
        {
            // 6. Feladat
            string projektMappa = AppDomain.CurrentDomain.BaseDirectory;
            string fajlNev = Path.Combine(projektMappa, "johuzasok.csv");
            if (!File.Exists(fajlNev))
                fajlNev = Path.Combine(projektMappa, "..", "..", "..", "johuzasok.csv");
            fajlNev = Path.GetFullPath(fajlNev);

            List<NapiKeno> huzasok = new List<NapiKeno>();
            try
            {
                string[] sorok = File.ReadAllLines(fajlNev);
                for (int i = 1; i < sorok.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(sorok[i]))
                        huzasok.Add(new NapiKeno(sorok[i]));
                }
                Console.WriteLine("6. feladat: Állomány beolvasása sikeres!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a fájl beolvasásakor: " + ex.Message);
                return;
            }

            // 7. Feladat
            int hibasSorok = huzasok.Count(h => !h.Helyes());
            Console.WriteLine($"7. feladat: Hibás sorok száma:{hibasSorok}");

            List<NapiKeno> hibatlanHuzasok = huzasok.Where(h => h.Helyes()).ToList();

            // 9. Feladat
            Console.WriteLine("9. feladat: Nyeremény számítása");
            List<int> tippek = new List<int>();

            while (true)
            {
                Console.Write("Kérem a tippjét! Vesszővel elválasztva sorolja fel a számokat:");
                string tippInput = Console.ReadLine() ?? "";
                try
                {
                    tippek = tippInput.Split(',')
                        .Select(x => int.Parse(x.Trim()))
                        .ToList();
                    if (tippek.Count < 1 || tippek.Count > 10)
                    {
                        Console.WriteLine("A játéktípus 1..10 lehet!");
                        tippek.Clear();
                        continue;
                    }
                    break;
                }
                catch
                {
                    Console.WriteLine("A játéktípus 1..10 lehet!");
                }
            }

            int tet = 0;
            while (true)
            {
                Console.Write("Kérem a fogadási összeget! :");
                string osszegStr = Console.ReadLine() ?? "";
                if (int.TryParse(osszegStr, out int osszeg))
                {
                    if (osszeg >= 200 && osszeg <= 1000 && osszeg % 200 == 0)
                    {
                        tet = osszeg / 200;
                        break;
                    }
                }
                Console.WriteLine("Hibás összeg!");
            }

            NapiKeno utolsoNap = hibatlanHuzasok.First();
            int szorzo = Szorzo(utolsoNap, tippek);
            int nyeremeny = szorzo * tet * 200;

            if (nyeremeny > 0)
                Console.WriteLine($"Nyereménye:{nyeremeny}");
            else
                Console.WriteLine("Sajnos nem nyert!");

            // 10. Feladat
            Console.WriteLine("10. feladat:");
            List<int> tippek2020 = new List<int> { 17, 28, 32, 44, 54, 63, 72, 75 };
            int tet2020 = 4;
            Console.WriteLine($"8-as játék 2020-ban, tét:{tet2020}X [{string.Join(",", tippek2020)}]");

            var huzasok2020 = hibatlanHuzasok
                .Where(h => h.Ev == 2020)
                .OrderByDescending(h => h.HuzasDatum)
                .ToList();

            int osszesKoltseg = huzasok2020.Count * tet2020 * 200;
            int osszesNyeremeny = 0;

            foreach (var nap in huzasok2020)
            {
                int sz = Szorzo(nap, tippek2020);
                int ny = sz * tet2020 * 200;
                if (ny > 0)
                {
                    string datum = nap.HuzasDatum.Replace("-", ".").Replace("/", ".");
                    string[] dp = datum.Split('.');
                    string formattedDate = $"{dp[0]}.{dp[1].PadLeft(2,'0')}.{dp[2].PadLeft(2,'0')}";
                    Console.WriteLine($"{formattedDate} - {ny}");
                    osszesNyeremeny += ny;
                }
            }

            Console.WriteLine($"Összesen {osszesKoltseg} Ft-ot költött Kenóra");
            Console.WriteLine($"Összesen {osszesNyeremeny} Ft-ot nyert");
        }
    }
}
