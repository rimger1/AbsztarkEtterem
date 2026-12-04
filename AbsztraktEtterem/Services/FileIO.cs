using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace AbsztraktEtterem
{
    public static class FileIO
    {
        private const char Elvalaszto = ';';


        public static void EtelekMentese(string utvonal, List<Etel> etelek)
        {
            List<string> sorok = new List<string>();

            foreach (Etel e in etelek)
            {
                switch (e)
                {
                    case Foetel f:
                        sorok.Add(Sor("Foetel", f.Nev, f.Ar, f.Koret, f.Husos));
                        break;
                    case Desszert d:
                        sorok.Add(Sor("Desszert", d.Nev, d.Ar, d.Cukormentes, d.Iz));
                        break;
                    default:
                        Console.WriteLine($"Ismeretlen étel típus, kihagyva: {e.Nev}");
                        break;
                }
            }

            File.WriteAllLines(utvonal, sorok);
        }

        public static void ItalokMentese(string utvonal, List<Ital> italok)
        {
            List<string> sorok = new List<string>();

            foreach (Ital i in italok)
            {
                switch (i)
                {
                    case Alkoholos a:
                        sorok.Add(Sor("Alkoholos", a.Nev, a.Ar, a.Urtartalom, a.AlkoholFok, a.Tipus));
                        break;
                    case AlkoholMentes am:
                        sorok.Add(Sor("AlkoholMentes", am.Nev, am.Ar, am.Urtartalom, am.Szensavas, am.Cukormentes));
                        break;
                    default:
                        Console.WriteLine($"Ismeretlen ital típus, kihagyva: {i.Nev}");
                        break;
                }
            }

            File.WriteAllLines(utvonal, sorok);
        }



        public static List<Etel> EtelekBetoltese(string utvonal)
        {
            List<Etel> etelek = new List<Etel>();

            if (!File.Exists(utvonal))
            {
                Console.WriteLine($"A fájl nem található: {utvonal}");
                return etelek;
            }

            string[] sorok = File.ReadAllLines(utvonal);
            for (int n = 0; n < sorok.Length; n++)
            {
                if (string.IsNullOrWhiteSpace(sorok[n])) continue;

                try
                {
                    string[] m = sorok[n].Split(Elvalaszto);

                    switch (m[0])
                    {
                        case "Foetel":
                            etelek.Add(new Foetel(m[1], int.Parse(m[2]), m[3], bool.Parse(m[4])));
                            break;
                        case "Desszert":
                            etelek.Add(new Desszert(m[1], int.Parse(m[2]), bool.Parse(m[3]), m[4]));
                            break;
                        default:
                            Console.WriteLine($"{n + 1}. sor: ismeretlen típus: {m[0]}");
                            break;
                    }
                }
                catch (Exception ex) when (ex is FormatException || ex is IndexOutOfRangeException || ex is ArgumentException)
                {
                    Console.WriteLine($"{n + 1}. sor hibás, kihagyva: {ex.Message}");
                }
            }

            return etelek;
        }

        public static List<Ital> ItalokBetoltese(string utvonal)
        {
            List<Ital> italok = new List<Ital>();

            if (!File.Exists(utvonal))
            {
                Console.WriteLine($"A fájl nem található: {utvonal}");
                return italok;
            }

            string[] sorok = File.ReadAllLines(utvonal);
            for (int n = 0; n < sorok.Length; n++)
            {
                if (string.IsNullOrWhiteSpace(sorok[n])) continue;

                try
                {
                    string[] m = sorok[n].Split(Elvalaszto);

                    switch (m[0])
                    {
                        case "Alkoholos":
                            italok.Add(new Alkoholos(m[1], int.Parse(m[2]), int.Parse(m[3]),
                                double.Parse(m[4], CultureInfo.InvariantCulture), m[5]));
                            break;
                        case "AlkoholMentes":
                            italok.Add(new AlkoholMentes(m[1], int.Parse(m[2]), int.Parse(m[3]),
                                bool.Parse(m[4]), bool.Parse(m[5])));
                            break;
                        default:
                            Console.WriteLine($"{n + 1}. sor: ismeretlen típus: {m[0]}");
                            break;
                    }
                }
                catch (Exception ex) when (ex is FormatException || ex is IndexOutOfRangeException || ex is ArgumentException)
                {
                    Console.WriteLine($"{n + 1}. sor hibás, kihagyva: {ex.Message}");
                }
            }

            return italok;
        }

      
        private static string Sor(params object[] mezok)
        {
            string[] szovegek = new string[mezok.Length];

            for (int i = 0; i < mezok.Length; i++)
            {
                string s = Convert.ToString(mezok[i], CultureInfo.InvariantCulture) ?? "";
                szovegek[i] = s.Replace(Elvalaszto, ',');
            }

            return string.Join(Elvalaszto.ToString(), szovegek);
        }
    }
}
