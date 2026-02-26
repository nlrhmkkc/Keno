using System;
using System.Collections.Generic;
using System.Linq;

namespace KENO
{
    public class NapiKeno
    {
        public int Ev { get; private set; }
        public int Het { get; private set; }
        public int Nap { get; private set; }
        public string HuzasDatum { get; private set; }
        public List<int> HuzottSzamok { get; private set; }

        public NapiKeno(string sor)
        {
            string[] reszek = sor.Split(';');
            Ev = int.Parse(reszek[0]);
            Het = int.Parse(reszek[1]);
            Nap = int.Parse(reszek[2]);
            HuzasDatum = reszek[3];
            HuzottSzamok = new List<int>();
            for (int i = 4; i < reszek.Length; i++)
            {
                if (int.TryParse(reszek[i], out int szam))
                    HuzottSzamok.Add(szam);
            }
        }

        public int TalalatSzam(List<int> tippek)
        {
            return tippek.Count(t => HuzottSzamok.Contains(t));
        }

        public bool Helyes()
        {
            if (HuzottSzamok.Count != 20) return false;
            if (HuzottSzamok.Distinct().Count() != 20) return false;
            return true;
        }
    }
}
