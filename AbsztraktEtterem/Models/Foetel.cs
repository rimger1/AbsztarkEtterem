using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsztraktEtterem
{
    public class Foetel : Etel
    {
        public string Koret { get; set; }
        public bool Husos { get; set; }

        public Foetel(string nev, int ar, string koret, bool husos) : base(nev, ar, "Főétel")
        {
            Koret = koret;
            Husos = husos;
        }

        public override void Leiras()
        {
            Console.WriteLine($"Főétel: {Nev}");
            Console.WriteLine($"Köret: {Koret}");
            Console.WriteLine($"Húsos: {(Husos ? "igen" : "nem")}");
        }

        public override void ArMegjelenitese()
        {
            base.ArMegjelenitese();
            Console.WriteLine($"(Kategória: {Kategoria}, köret: {Koret})");
        }
    }
}