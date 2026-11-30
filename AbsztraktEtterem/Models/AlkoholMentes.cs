using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsztraktEtterem
{
    public class AlkoholMentes : Ital
    {
        public bool Szensavas { get; set; }
        public bool Cukormentes { get; set; }

        public AlkoholMentes(string nev, int ar, int urmeret, bool szenSavas, bool cukormentes) : base(nev, ar, urmeret)
        {
            Szensavas = szenSavas;
            Cukormentes = cukormentes;
        }

        public override void Leiras()
        {
            Console.WriteLine($"Alkoholmentes ital: {Nev}");
            Console.WriteLine($"Űrtartalom: {Urtartalom} ml");
            Console.WriteLine($"Szénsavas: {(Szensavas ? "igen" : "nem")}");
            Console.WriteLine($"Cukormentes: {(Cukormentes ? "igen" : "nem")}");
        }

        public override void ArMegjelenitese()
        {
            base.ArMegjelenitese();
            Console.WriteLine($"({Urtartalom} ml, {(Szensavas ? "szénsavas" : "szénsavmentes")})");
        }
    }
}