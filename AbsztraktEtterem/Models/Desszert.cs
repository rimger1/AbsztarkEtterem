
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsztraktEtterem
{
    public class Desszert : Etel
    {
        public bool Cukormentes { get; set; }
        public string Iz { get; set; }

        public Desszert(string nev, int ar, bool cukormentes, string iz) : base(nev, ar, "Desszert")
        {
            Cukormentes = cukormentes;
            Iz = iz;
        }

        public override void Leiras()
        {
            Console.WriteLine("Desszert neve: " + Nev);
            Console.WriteLine("Íze: " + Iz);
            Console.WriteLine("Ára: " + Ar + " Ft");

            if (Cukormentes)
            {
                Console.WriteLine("Cukormentes: Igen");
            }
            else
            {
                Console.WriteLine("Cukormentes: Nem");
            }
        }

        public override void ArMegjelenitese()
        {
            Console.WriteLine(
                "Desszert ára: " + Ar + " Ft");
        }
    }
}
