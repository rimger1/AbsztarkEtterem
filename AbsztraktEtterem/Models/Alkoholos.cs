using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsztraktEtterem
{
    public class Alkoholos : Ital
    {
        public double AlkoholFok { get; set; }
        public string Tipus { get; set; }

        public Alkoholos(string nev, int ar, int urmeret, double alkoholFok, string tipus) : base(nev, ar, urmeret)
        {
            if (alkoholFok < 0 || alkoholFok > 100)
            {
                    Console.WriteLine("Az alkoholfok 0 és 100 között lehet!");
            }

            AlkoholFok = alkoholFok;
            Tipus = tipus;
        }

        public override void Leiras()
        {
            Console.WriteLine($"Alkoholos ital: {Nev}");
            Console.WriteLine($"Típus: {Tipus}");
            Console.WriteLine($"Űrtartalom: {Urtartalom} ml");
            Console.WriteLine($"Alkoholtartalom: {AlkoholFok}%");
        }

        public override void ArMegjelenitese()
        {
            base.ArMegjelenitese();
            Console.WriteLine($"({Urtartalom} ml, {AlkoholFok}% alkohol)");
        }
    }
}