using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsztraktEtterem
{
    public abstract class Etel
    {
        
        public string Nev { get; set; }
        public int Ar { get; set; }
        public string Kategoria { get; set; }

        
        public Etel(string nev, int ar, string kategoria)
        {
            Nev = nev;
            Ar = ar;
            Kategoria = kategoria;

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
