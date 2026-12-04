using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AbsztraktEtterem
{
    internal class Program
    {
        private const string EtelFajl = "etelek.txt";
        private const string ItalFajl = "italok.txt";

        private static List<Etel> etelek = new List<Etel>();
        private static List<Ital> italok = new List<Ital>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            etelek = FileIO.EtelekBetoltese(EtelFajl);
            italok = FileIO.ItalokBetoltese(ItalFajl);

            bool fut = true;
            while (fut)
            {
                Menu();
                string valasz = Console.ReadLine();
                Console.WriteLine();

                switch (valasz)
                {
                    case "1": Listazas(); break;
                    case "2": UjEtel(); break;
                    case "3": UjItal(); break;
                    case "4": Kereses(); break;
                    case "5": Arlista(); break;
                    case "6": Mentes(); break;
                    case "7": Betoltes(); break;
                    case "0": fut = false; break;
                    default: Console.WriteLine("Érvénytelen menüpont!"); break;
                }

                if (fut)
                {
                    Console.WriteLine("\nNyomj Entert a folytatáshoz...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        static void Menu()
        {
            Console.WriteLine("=== ABSZTRAKT ÉTTEREM ===");
            Console.WriteLine("1 - Étlap listázása (részletes)");
            Console.WriteLine("2 - Új étel felvétele");
            Console.WriteLine("3 - Új ital felvétele");
            Console.WriteLine("4 - Keresés névre");
            Console.WriteLine("5 - Árlista");
            Console.WriteLine("6 - Mentés fájlba");
            Console.WriteLine("7 - Betöltés fájlból");
            Console.WriteLine("0 - Kilépés");
            Console.Write("Választás: ");
        }



        static void Listazas()
        {
            Console.WriteLine("--- ÉTELEK ---");
            if (etelek.Count == 0) Console.WriteLine("(nincs étel)");
            foreach (Etel e in etelek)
            {
                e.Leiras();
                Console.WriteLine();
            }

            Console.WriteLine("--- ITALOK ---");
            if (italok.Count == 0) Console.WriteLine("(nincs ital)");
            foreach (Ital i in italok)
            {
                i.Leiras();
                Console.WriteLine();
            }
        }

        static void Arlista()
        {
            Console.WriteLine("--- ÁRLISTA ---");
            foreach (Etel e in etelek) e.ArMegjelenitese();
            foreach (Ital i in italok) i.ArMegjelenitese();

            if (etelek.Count == 0 && italok.Count == 0)
                Console.WriteLine("(üres az étlap)");
        }

        static void Kereses()
        {
            Console.Write("Keresett név (részlet is jó): ");
            string kereso = (Console.ReadLine() ?? "").Trim();
            bool talalt = false;

            foreach (Etel e in etelek)
            {
                if (e.Nev.IndexOf(kereso, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    e.Leiras();
                    Console.WriteLine();
                    talalt = true;
                }
            }

            foreach (Ital i in italok)
            {
                if (i.Nev.IndexOf(kereso, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    i.Leiras();
                    Console.WriteLine();
                    talalt = true;
                }
            }

            if (!talalt) Console.WriteLine("Nincs találat.");
        }



        static void UjEtel()
        {
            Console.WriteLine("1 - Főétel");
            Console.WriteLine("2 - Desszert");
            Console.Write("Típus: ");
            string tipus = Console.ReadLine();

            try
            {
                if (tipus == "1")
                {
                    string nev = OlvasSzoveg("Név: ");
                    int ar = OlvasEgesz("Ár (Ft): ");
                    string koret = OlvasSzoveg("Köret: ");
                    bool husos = OlvasIgenNem("Húsos? (i/n): ");
                    etelek.Add(new Foetel(nev, ar, koret, husos));
                }
                else if (tipus == "2")
                {
                    string nev = OlvasSzoveg("Név: ");
                    int ar = OlvasEgesz("Ár (Ft): ");
                    bool cukormentes = OlvasIgenNem("Cukormentes? (i/n): ");
                    string iz = OlvasSzoveg("Íz: ");
                    etelek.Add(new Desszert(nev, ar, cukormentes, iz));
                }
                else
                {
                    Console.WriteLine("Érvénytelen típus!");
                    return;
                }

                Console.WriteLine("Étel felvéve.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Hiba: " + ex.Message);
            }
        }

        static void UjItal()
        {
            Console.WriteLine("1 - Alkoholos");
            Console.WriteLine("2 - Alkoholmentes");
            Console.Write("Típus: ");
            string tipus = Console.ReadLine();

            try
            {
                if (tipus == "1")
                {
                    string nev = OlvasSzoveg("Név: ");
                    int ar = OlvasEgesz("Ár (Ft): ");
                    int urtartalom = OlvasEgesz("Űrtartalom (ml): ");
                    double fok = OlvasTort("Alkoholfok (%): ");
                    string fajta = OlvasSzoveg("Fajta (pl. sör, bor): ");
                    italok.Add(new Alkoholos(nev, ar, urtartalom, fok, fajta));
                }
                else if (tipus == "2")
                {
                    string nev = OlvasSzoveg("Név: ");
                    int ar = OlvasEgesz("Ár (Ft): ");
                    int urtartalom = OlvasEgesz("Űrtartalom (ml): ");
                    bool szensavas = OlvasIgenNem("Szénsavas? (i/n): ");
                    bool cukormentes = OlvasIgenNem("Cukormentes? (i/n): ");
                    italok.Add(new AlkoholMentes(nev, ar, urtartalom, szensavas, cukormentes));
                }
                else
                {
                    Console.WriteLine("Érvénytelen típus!");
                    return;
                }

                Console.WriteLine("Ital felvéve.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Hiba: " + ex.Message);
            }
        }



        static void Mentes()
        {
            FileIO.EtelekMentese(EtelFajl, etelek);
            FileIO.ItalokMentese(ItalFajl, italok);
            Console.WriteLine($"Mentve: {EtelFajl}, {ItalFajl}");
        }

        static void Betoltes()
        {
            etelek = FileIO.EtelekBetoltese(EtelFajl);
            italok = FileIO.ItalokBetoltese(ItalFajl);
            Console.WriteLine($"Betöltve: {etelek.Count} étel, {italok.Count} ital.");
        }



        static string OlvasSzoveg(string kerdes)
        {
            while (true)
            {
                Console.Write(kerdes);
                string s = (Console.ReadLine() ?? "").Trim();
                if (s != "") return s;
                Console.WriteLine("Nem lehet üres!");
            }
        }

        static int OlvasEgesz(string kerdes)
        {
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out int szam)) return szam;
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        static double OlvasTort(string kerdes)
        {
            while (true)
            {
                Console.Write(kerdes);
                string s = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double szam))
                    return szam;
                Console.WriteLine("Számot adj meg!");
            }
        }

        static bool OlvasIgenNem(string kerdes)
        {
            while (true)
            {
                Console.Write(kerdes);
                string s = (Console.ReadLine() ?? "").Trim().ToLower();
                if (s == "i" || s == "igen") return true;
                if (s == "n" || s == "nem") return false;
                Console.WriteLine("Írd: i vagy n!");
            }
        }
    }
}
