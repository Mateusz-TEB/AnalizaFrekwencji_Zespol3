using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Matematyka.Core
{
    public enum StatusObecnosci
    {
        Nieznany,
        Obecny,
        Nieobecny,
        NieobecnyUsprawiedliwiony
    }

    public sealed class LekcjaObecnosci
    {
        public string Data { get; set; }
        public int NumerLekcji { get; set; }
        public StatusObecnosci Status { get; set; }
        public string WartoscOryginalna { get; set; }
    }

    public sealed class UczenObecnosci
    {
        public UczenObecnosci()
        {
            Lekcje = new List<LekcjaObecnosci>();
        }

        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public string Klasa { get; set; }
        public string NumerZDziennika { get; set; }
        public List<LekcjaObecnosci> Lekcje { get; set; }

        public string PelneNazwisko
        {
            get { return (Imie + " " + Nazwisko).Trim(); }
        }

        public int LiczbaLekcji
        {
            get { return Lekcje == null ? 0 : Lekcje.Count; }
        }

        public int LiczbaObecnosci
        {
            get
            {
                int licznik = 0;
                if (Lekcje == null) return 0;
                foreach (LekcjaObecnosci lekcja in Lekcje)
                    if (lekcja.Status == StatusObecnosci.Obecny) licznik++;
                return licznik;
            }
        }

        public int LiczbaNieobecnosci
        {
            get
            {
                int licznik = 0;
                if (Lekcje == null) return 0;
                foreach (LekcjaObecnosci lekcja in Lekcje)
                    if (lekcja.Status == StatusObecnosci.Nieobecny || lekcja.Status == StatusObecnosci.NieobecnyUsprawiedliwiony) licznik++;
                return licznik;
            }
        }

        public double ProcentFrekwencji
        {
            get
            {
                int znane = LiczbaObecnosci + LiczbaNieobecnosci;
                return znane == 0 ? 0 : LiczbaObecnosci * 100.0 / znane;
            }
        }
    }

    /// <summary>
    /// Wczytuje dane frekwencji z pliku CSV i zamienia je na obiekty uczniów z lekcjami.
    /// </summary>
    public sealed class Wczytywanie
    {
        /// <summary>Wczytuje i parsuje plik CSV z zapisami obecności.</summary>
        /// <param name="sciezka">Pełna ścieżka do pliku CSV.</param>
        public List<UczenObecnosci> Wczytaj(string sciezka)
        {
            if (String.IsNullOrWhiteSpace(sciezka)) throw new ArgumentException("Nie podano ścieżki pliku.", "sciezka");
            if (!File.Exists(sciezka)) throw new FileNotFoundException("Nie znaleziono pliku CSV.", sciezka);

            Encoding encoding = DetectEncoding(sciezka);
            string tresc = File.ReadAllText(sciezka, encoding);
            return ParsujCsv(tresc);
        }

        /// <summary>Wczytuje plik CSV, gdy nazwa metody ma być bardziej opisowa.</summary>
        public List<UczenObecnosci> WczytajPlik(string sciezka)
        {
            return Wczytaj(sciezka);
        }

        /// <summary>Wczytuje dane frekwencji bezpośrednio z tekstu CSV.</summary>
        public List<UczenObecnosci> WczytajDaneFrekwencji(string trescCsv)
        {
            return ParsujCsv(trescCsv);
        }

        /// <summary>Przetwarza tekst CSV na listę uczniów i ich zapisów.</summary>
        public List<UczenObecnosci> ParsujCsv(string tresc)
        {
            var wynik = new List<UczenObecnosci>();
            if (String.IsNullOrWhiteSpace(tresc)) return wynik;

            string[] linie = tresc.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            if (linie.Length == 0) return wynik;

            List<string[]> wiersze = new List<string[]>();
            foreach (string linia in linie)
            {
                if (String.IsNullOrWhiteSpace(linia)) continue;
                wiersze.Add(RozdzielWiersz(linia));
            }
            if (wiersze.Count == 0) return wynik;

            int naglowekIndex = ZnajdzNaglowek(wiersze);
            if (naglowekIndex < 0) naglowekIndex = 0;

            string[] naglowki = wiersze[naglowekIndex];
            int kolumnaImie = ZnajdzKolumnę(naglowki, new[] { "imię", "imie", "uczennica/uczeń", "uczeń", "uczen", "uczniowie" });
            int kolumnaNazwisko = ZnajdzKolumnę(naglowki, new[] { "nazwisko" });
            int kolumnaKlasa = ZnajdzKolumnę(naglowki, new[] { "klasa", "oddział", "oddzial" });
            int kolumnaNumer = ZnajdzKolumnę(naglowki, new[] { "numer z dziennika", "numer dziennika", "nrdziennika", "nr dziennika", "nr", "lp" });

            for (int i = naglowekIndex + 1; i < wiersze.Count; i++)
            {
                string[] pola = wiersze[i];
                if (pola.Length == 0) continue;

                string imie = kolumnaImie >= 0 && kolumnaImie < pola.Length ? pola[kolumnaImie].Trim() : "";
                string nazwisko = kolumnaNazwisko >= 0 && kolumnaNazwisko < pola.Length ? pola[kolumnaNazwisko].Trim() : "";

                if (kolumnaImie >= 0 && kolumnaNazwisko < 0 && nazwisko == "")
                {
                    string pelne = imie;
                    int spacja = pelne.IndexOf(' ');
                    if (spacja > 0)
                    {
                        imie = pelne.Substring(0, spacja).Trim();
                        nazwisko = pelne.Substring(spacja + 1).Trim();
                    }
                }

                if (kolumnaImie < 0 && pola.Length >= 2)
                {
                    imie = pola[0].Trim();
                    if (kolumnaNazwisko < 0) nazwisko = pola[1].Trim();
                }

                if (String.IsNullOrWhiteSpace(imie) && String.IsNullOrWhiteSpace(nazwisko)) continue;
                string opisWiersza = UnikodNazwa((imie + " " + nazwisko).Trim());
                if (opisWiersza.StartsWith("podsumowanie") || opisWiersza.StartsWith("razem") ||
                    opisWiersza.StartsWith("suma") || opisWiersza.StartsWith("frekwencja klasy")) continue;

                var uczen = new UczenObecnosci
                {
                    Imie = imie,
                    Nazwisko = nazwisko,
                    Klasa = kolumnaKlasa >= 0 && kolumnaKlasa < pola.Length ? pola[kolumnaKlasa].Trim() : "",
                    NumerZDziennika = kolumnaNumer >= 0 && kolumnaNumer < pola.Length ? pola[kolumnaNumer].Trim() : ""
                };

                int start = 0;
                if (kolumnaImie >= 0) start = 0;
                for (int k = 0; k < naglowki.Length && k < pola.Length; k++)
                {
                    if (k == kolumnaImie || k == kolumnaNazwisko || k == kolumnaKlasa || k == kolumnaNumer) continue;
                    string naglowek = UnikodNazwa(naglowki[k]);
                    if (String.IsNullOrWhiteSpace(naglowek) || ZawieraPodsumowanie(naglowek)) continue;

                    string wartosc = pola[k].Trim();
                    if (wartosc == "") continue;

                    var lekcja = new LekcjaObecnosci
                    {
                        Data = WyodrebnijDate(naglowek),
                        NumerLekcji = WyodrebnijNumerLekcji(naglowek),
                        WartoscOryginalna = wartosc,
                        Status = RozpoznajStatus(wartosc)
                    };
                    uczen.Lekcje.Add(lekcja);
                }

                wynik.Add(uczen);
            }
            return wynik;
        }

        /// <summary>
        /// Rozpoznaje skróty CSV. Spóźnienie ("sp") jest liczone jako obecność.
        /// </summary>
        public static StatusObecnosci RozpoznajStatus(string wartosc)
        {
            if (String.IsNullOrWhiteSpace(wartosc)) return StatusObecnosci.Nieznany;
            string v = UnikodNazwa(wartosc);

            if (v == "u" || v == "zw" || v.IndexOf("uspraw") >= 0 || v.IndexOf("zwoln") >= 0) return StatusObecnosci.NieobecnyUsprawiedliwiony;
            if (v == "nb" || v == "n" || v == "-" || v == "0" || v.IndexOf("nieobec") >= 0 || v == "x") return StatusObecnosci.Nieobecny;
            if (v == "+" || v == "o" || v == "ob" || v == "sp" || v == "1" || v.IndexOf("obecn") >= 0 || v.IndexOf("spozn") >= 0) return StatusObecnosci.Obecny;
            return StatusObecnosci.Nieznany;
        }

        private static Encoding DetectEncoding(string sciezka)
        {
            byte[] dane = File.ReadAllBytes(sciezka);
            if (dane.Length >= 3 && dane[0] == 0xef && dane[1] == 0xbb && dane[2] == 0xbf) return Encoding.UTF8;
            if (dane.Length >= 2 && dane[0] == 0xff && dane[1] == 0xfe) return Encoding.Unicode;
            if (dane.Length >= 2 && dane[0] == 0xfe && dane[1] == 0xff) return Encoding.BigEndianUnicode;

            // Testy i pliki e-dziennika najczęściej używają UTF-8 albo Windows-1250.
            try
            {
                string tekst = Encoding.UTF8.GetString(dane);
                if (!tekst.Contains("\ufffd")) return Encoding.UTF8;
            }
            catch { }
            return Encoding.GetEncoding(1250);
        }

        private static int ZnajdzNaglowek(List<string[]> wiersze)
        {
            for (int i = 0; i < wiersze.Count; i++)
            {
                for (int k = 0; k < wiersze[i].Length; k++)
                {
                    string n = UnikodNazwa(wiersze[i][k]);
                    if (n.IndexOf("imi") >= 0 || n.IndexOf("nazwisko") >= 0 || n.IndexOf("uczen") >= 0)
                        return i;
                }
            }
            return -1;
        }

        private static int ZnajdzKolumnę(string[] naglowki, string[] nazwy)
        {
            for (int i = 0; i < naglowki.Length; i++)
            {
                string n = UnikodNazwa(naglowki[i]);
                foreach (string nazwa in nazwy)
                    if (n == nazwa || n.IndexOf(nazwa) >= 0) return i;
            }
            return -1;
        }

        private static string[] RozdzielWiersz(string linia)
        {
            var pola = new List<string>();
            var pole = new StringBuilder();
            bool cudzyslow = false;
            for (int i = 0; i < linia.Length; i++)
            {
                char znak = linia[i];
                if (znak == '"')
                {
                    if (cudzyslow && i + 1 < linia.Length && linia[i + 1] == '"')
                    {
                        pole.Append('"'); i++;
                    }
                    else cudzyslow = !cudzyslow;
                }
                else if (znak == ';' && !cudzyslow)
                {
                    pola.Add(pole.ToString()); pole.Clear();
                }
                else pole.Append(znak);
            }
            pola.Add(pole.ToString());
            return pola.ToArray();
        }

        private static string UnikodNazwa(string wartosc)
        {
            if (String.IsNullOrWhiteSpace(wartosc)) return "";
            string n = wartosc.Trim().ToLowerInvariant();
            n = n.Replace("ą", "a").Replace("ć", "c").Replace("ę", "e").Replace("ł", "l")
                 .Replace("ń", "n").Replace("ó", "o").Replace("ś", "s").Replace("ź", "z").Replace("ż", "z");
            return n;
        }

        private static bool ZawieraPodsumowanie(string naglowek)
        {
            return naglowek.IndexOf("razem") >= 0 || naglowek.IndexOf("podsum") >= 0 ||
                   naglowek.IndexOf("frekwencja") >= 0 || naglowek.IndexOf("procent") >= 0;
        }

        private static string WyodrebnijDate(string naglowek)
        {
            Match m = Regex.Match(naglowek, @"\d{1,2}[./-]\d{1,2}(?:[./-]\d{2,4})?|\d{4}[./-]\d{1,2}[./-]\d{1,2}");
            return m.Success ? m.Value : naglowek;
        }

        private static int WyodrebnijNumerLekcji(string naglowek)
        {
            // W nowym CSV nagłówki są datami; nie przypisujemy im numeru lekcji.
            if (Regex.IsMatch(naglowek, @"\d{4}[./-]\d{1,2}[./-]\d{1,2}")) return 0;

            Match lekcja = Regex.Match(naglowek, @"lekcj[a-z]*\s*(\d+)", RegexOptions.IgnoreCase);
            int numer;
            if (lekcja.Success && Int32.TryParse(lekcja.Groups[1].Value, out numer)) return numer;

            // Obsługa nagłówków bez wyrazu „lekcja”, np. „Poniedziałek 8”.
            MatchCollection matches = Regex.Matches(naglowek, @"\d+");
            if (matches.Count == 0) return 0;
            if (Int32.TryParse(matches[matches.Count - 1].Value, out numer) && numer >= 1 && numer <= 12)
                return numer;
            return 0;
        }
    }
}
