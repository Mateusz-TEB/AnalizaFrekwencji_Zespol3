using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Matematyka.Core
{
    public sealed class WynikPierwszeLubOstatnie
    {
        public string Klasa { get; set; }
        public string DzienTygodnia { get; set; }
        public int LiczbaNieobecnosci { get; set; }
        public int LiczbaPierwszychLekcji { get; set; }
        public int LiczbaOstatnichLekcji { get; set; }
    }

    public sealed class pierwszeLubOstatnie
    {
        private readonly PierwszeLubOstatnie implementacja = new PierwszeLubOstatnie();

        public List<WynikPierwszeLubOstatnie> Analizuj(IEnumerable<UczenObecnosci> uczniowie)
        {
            return implementacja.Analizuj(uczniowie);
        }

        public WynikPierwszeLubOstatnie PobierzNajczestszyDzien(IEnumerable<UczenObecnosci> uczniowie, string klasa)
        {
            return implementacja.PobierzNajczestszyDzien(uczniowie, klasa);
        }

        public List<WynikPierwszeLubOstatnie> Oblicz(IEnumerable<UczenObecnosci> uczniowie)
        {
            return implementacja.Analizuj(uczniowie);
        }
    }

    public sealed class PierwszeLubOstatnie
    {
        public List<WynikPierwszeLubOstatnie> Analizuj(IEnumerable<UczenObecnosci> uczniowie)
        {
            if (uczniowie == null) throw new ArgumentNullException("uczniowie");

            var klasy = uczniowie
                .Where(u => u != null)
                .Select(u => String.IsNullOrWhiteSpace(u.Klasa) ? "Bez klasy" : u.Klasa.Trim())
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(k => k, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            var wynik = new List<WynikPierwszeLubOstatnie>();
            foreach (string klasa in klasy)
            {
                WynikPierwszeLubOstatnie analiza = PobierzNajczestszyDzien(uczniowie, klasa);
                if (analiza != null) wynik.Add(analiza);
            }
            return wynik;
        }

        public WynikPierwszeLubOstatnie PobierzNajczestszyDzien(IEnumerable<UczenObecnosci> uczniowie, string klasa)
        {
            if (uczniowie == null) throw new ArgumentNullException("uczniowie");

            string nazwaKlasy = String.IsNullOrWhiteSpace(klasa) ? "Bez klasy" : klasa.Trim();
            var uczniowieKlasy = uczniowie.Where(u =>
                u != null && (String.IsNullOrWhiteSpace(u.Klasa) ? "Bez klasy" : u.Klasa.Trim())
                    .Equals(nazwaKlasy, StringComparison.CurrentCultureIgnoreCase)).ToList();

            if (uczniowieKlasy.Count == 0) return null;

            var graniceDni = new Dictionary<string, LekcjaGranice>(StringComparer.Ordinal);
            foreach (UczenObecnosci uczen in uczniowieKlasy)
            {
                if (uczen.Lekcje == null) continue;
                foreach (LekcjaObecnosci lekcja in uczen.Lekcje)
                {
                    if (lekcja == null || lekcja.NumerLekcji <= 0 || String.IsNullOrWhiteSpace(lekcja.Data)) continue;
                    string dzienKlucz = lekcja.Data.Trim();
                    LekcjaGranice granice;
                    if (!graniceDni.TryGetValue(dzienKlucz, out granice))
                    {
                        granice = new LekcjaGranice
                        {
                            Pierwsza = lekcja.NumerLekcji,
                            Ostatnia = lekcja.NumerLekcji
                        };
                        graniceDni[dzienKlucz] = granice;
                    }
                    else
                    {
                        if (lekcja.NumerLekcji < granice.Pierwsza) granice.Pierwsza = lekcja.NumerLekcji;
                        if (lekcja.NumerLekcji > granice.Ostatnia) granice.Ostatnia = lekcja.NumerLekcji;
                    }
                }
            }

            var liczbyDni = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
            var liczbyPierwszych = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
            var liczbyOstatnich = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);

            foreach (UczenObecnosci uczen in uczniowieKlasy)
            {
                if (uczen.Lekcje == null) continue;
                foreach (LekcjaObecnosci lekcja in uczen.Lekcje)
                {
                    if (!CzyNieobecnosc(lekcja) || String.IsNullOrWhiteSpace(lekcja.Data)) continue;

                    string dzien = PobierzDzienTygodnia(lekcja.Data);
                    if (String.IsNullOrWhiteSpace(dzien)) continue;

                    liczbyDni[dzien] = PobierzLiczbe(liczbyDni, dzien) + 1;

                    if (lekcja.NumerLekcji > 0)
                    {
                        LekcjaGranice granice;
                        if (graniceDni.TryGetValue(lekcja.Data.Trim(), out granice))
                        {
                            bool pierwsza = lekcja.NumerLekcji == granice.Pierwsza;
                            bool ostatnia = lekcja.NumerLekcji == granice.Ostatnia;
                            if (pierwsza) liczbyPierwszych[dzien] = PobierzLiczbe(liczbyPierwszych, dzien) + 1;
                            if (ostatnia) liczbyOstatnich[dzien] = PobierzLiczbe(liczbyOstatnich, dzien) + 1;
                        }
                    }
                }
            }

            if (liczbyDni.Count == 0)
            {
                return new WynikPierwszeLubOstatnie
                {
                    Klasa = nazwaKlasy,
                    DzienTygodnia = "",
                    LiczbaNieobecnosci = 0,
                    LiczbaPierwszychLekcji = 0,
                    LiczbaOstatnichLekcji = 0
                };
            }

            string dzienMax = "";
            int liczbaMax = -1;
            foreach (string dzien in KolejnoscDniTygodnia)
            {
                int liczba = PobierzLiczbe(liczbyDni, dzien);
                if (liczba > liczbaMax)
                {
                    liczbaMax = liczba;
                    dzienMax = dzien;
                }
            }

            return new WynikPierwszeLubOstatnie
            {
                Klasa = nazwaKlasy,
                DzienTygodnia = dzienMax,
                LiczbaNieobecnosci = liczbaMax,
                LiczbaPierwszychLekcji = PobierzLiczbe(liczbyPierwszych, dzienMax),
                LiczbaOstatnichLekcji = PobierzLiczbe(liczbyOstatnich, dzienMax)
            };
        }

        public static string PobierzDzienTygodnia(string data)
        {
            if (String.IsNullOrWhiteSpace(data)) return "";
            DateTime dzien;
            if (DateTime.TryParseExact(data.Trim(), new[] { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "d-M-yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out dzien))
                return NazwaDnia(dzien);
            return "";
        }

        private static bool CzyNieobecnosc(LekcjaObecnosci lekcja)
        {
            return lekcja != null && (lekcja.Status == StatusObecnosci.Nieobecny || lekcja.Status == StatusObecnosci.NieobecnyUsprawiedliwiony);
        }

        private static int PobierzLiczbe(IDictionary<string, int> slownik, string klucz)
        {
            int liczba;
            return slownik.TryGetValue(klucz, out liczba) ? liczba : 0;
        }

        private static string NazwaDnia(DateTime dzien)
        {
            switch (dzien.DayOfWeek)
            {
                case DayOfWeek.Monday: return "Poniedziałek";
                case DayOfWeek.Tuesday: return "Wtorek";
                case DayOfWeek.Wednesday: return "Środa";
                case DayOfWeek.Thursday: return "Czwartek";
                case DayOfWeek.Friday: return "Piątek";
                case DayOfWeek.Saturday: return "Sobota";
                case DayOfWeek.Sunday: return "Niedziela";
                default: return "";
            }
        }

        private static readonly string[] KolejnoscDniTygodnia =
        {
            "Poniedziałek", "Wtorek", "Środa", "Czwartek", "Piątek", "Sobota", "Niedziela"
        };

        private sealed class LekcjaGranice
        {
            public int Pierwsza { get; set; }
            public int Ostatnia { get; set; }
        }
    }
}
