using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsztraktEtterem
{
    public abstract class Ital
    {
        public string Nev { get; set; }
        public int Ar { get; set; }
        public int Urtartalom { get; set; }

        public Ital(string nev, int ar, int urmeret)
        {
            Nev = nev;
            Ar = ar;
            Urtartalom = urmeret;

            ArEllenorzes();
        }

        
        public abstract void Leiras();

        
        public virtual void ArMegjelenitese()
        {
            Console.WriteLine($"{Nev} - {Ar} Ft");
        }

        
        protected void ArEllenorzes()
        {
            if (Ar < 0)
            {
                throw new ArgumentException(
                    "Az ár nem lehet negatív!");
            }
        }
    }
}
