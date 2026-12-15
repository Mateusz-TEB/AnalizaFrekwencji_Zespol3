using System;
using System.Collections.Generic;

namespace Matematyka.Core
{
    public sealed class WynikNieobecnosci
    {
        public UczenObecnosci Uczen { get; set; }
        public double ProcentNieobecnosci { get; set; }
        public int LiczbaNieobecnosci { get; set; }
        public int LiczbaZnanychLekcji { get; set; }
        public string DzienTygodnia { get; set; }
        public int NumerLekcji { get; set; }
        public int LiczbaNieobecnosciWDniu { get; set; }
        public int LiczbaNieobecnosciNaLekcji { get; set; }

        public string NajwiecejNieobecnosci
        {
            get
            {
                if (String.IsNullOrWhiteSpace(DzienTygodnia) && NumerLekcji <= 0)
                    return "Brak danych o nieobecnościach";

                string dzien = String.IsNullOrWhiteSpace(DzienTygodnia) ? "dzień nieznany" : DzienTygodnia;
                string lekcja = NumerLekcji > 0 ? NumerLekcji + ". lekcja" : "lekcja nieznana";
                return dzien + " - " + lekcja;
            }
        }

        public string NajczesciejNieobecnyDzien
        {
            get { return DzienTygodnia; }
        }

        public int NajczesciejNieobecnaLekcja
        {
            get { return NumerLekcji; }
        }
    }

    public sealed class ProcentNieobecnosci
    {
        public static double ObliczProcent(UczenObecnosci uczen)
        {
            return new ProcentNieobecnosci().Oblicz(uczen);
        }

        public static double LiczProcent(UczenObecnosci uczen)
        {
            return new ProcentNieobecnosci().Oblicz(uczen);
        }

        public static WynikNieobecnosci Przeanalizuj(UczenObecnosci uczen)
        {
            return new ProcentNieobecnosci().Analizuj(uczen);
        }

        public double Oblicz(UczenObecnosci uczen)
        {
            if (uczen == null) throw new ArgumentNullException("uczen");

            int znane = 0;
            int nieobecne = 0;
            if (uczen.Lekcje != null)
            {
                foreach (LekcjaObecnosci lekcja in uczen.Lekcje)
                {
                    if (lekcja == null) continue;
                    if (lekcja.Status == StatusObecnosci.Obecny ||
                        lekcja.Status == StatusObecnosci.Nieobecny ||
                        lekcja.Status == StatusObecnosci.NieobecnyUsprawiedliwiony)
                    {
                        znane++;
                        if (lekcja.Status == StatusObecnosci.Nieobecny ||
                            lekcja.Status == StatusObecnosci.NieobecnyUsprawiedliwiony)
                            nieobecne++;
                    }
                }
            }
            return znane == 0 ? 0.0 : nieobecne * 100.0 / znane;
        }

        public double LiczProcentNieobecnosci(UczenObecnosci uczen)
        {
            return Oblicz(uczen);
        }

        public double PobierzProcentNieobecnosci(UczenObecnosci uczen)
        {
            return Oblicz(uczen);
        }

        public double GetAbsencePercentage(UczenObecnosci uczen)
        {
            return Oblicz(uczen);
        }

        public WynikNieobecnosci Analizuj(UczenObecnosci uczen)
        {
            if (uczen == null) throw new ArgumentNullException("uczen");

            var liczbyDni = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
            var liczbyLekcji = new Dictionary<int, int>();
            int znane = 0;
            int nieobecne = 0;

            if (uczen.Lekcje != null)
            {
                foreach (LekcjaObecnosci lekcja in uczen.Lekcje)
                {
                    if (lekcja == null) continue;
                    bool statusZnany = lekcja.Status == StatusObecnosci.Obecny ||
                                       lekcja.Status == StatusObecnosci.Nieobecny ||
                                       lekcja.Status == StatusObecnosci.NieobecnyUsprawiedliwiony;
                    if (!statusZnany) continue;

                    znane++;
                    if (lekcja.Status != StatusObecnosci.Nieobecny &&
                        lekcja.Status != StatusObecnosci.NieobecnyUsprawiedliwiony)
                        continue;

                    nieobecne++;
                    string dzien = PobierzDzienTygodnia(lekcja.Data);
                    if (!String.IsNullOrWhiteSpace(dzien))
                        liczbyDni[dzien] = GetValue(liczbyDni, dzien) + 1;

                    if (lekcja.NumerLekcji > 0)
                        liczbyLekcji[lekcja.NumerLekcji] = GetValue(liczbyLekcji, lekcja.NumerLekcji) + 1;

                }
            }

            string dzienMax = NajwiekszyKluczDnia(liczbyDni);
            int lekcjaMax = NajwiekszaLekcja(liczbyLekcji);
            int liczbaWDniu = String.IsNullOrWhiteSpace(dzienMax) ? 0 : GetValue(liczbyDni, dzienMax);
            int liczbaNaLekcji = lekcjaMax == 0 ? 0 : GetValue(liczbyLekcji, lekcjaMax);

            return new WynikNieobecnosci
            {
                Uczen = uczen,
                ProcentNieobecnosci = znane == 0 ? 0.0 : nieobecne * 100.0 / znane,
                LiczbaNieobecnosci = nieobecne,
                LiczbaZnanychLekcji = znane,
                DzienTygodnia = dzienMax,
                NumerLekcji = lekcjaMax,
                LiczbaNieobecnosciWDniu = liczbaWDniu,
                LiczbaNieobecnosciNaLekcji = liczbaNaLekcji
            };
        }

        public WynikNieobecnosci PobierzWynik(UczenObecnosci uczen)
        {
            return Analizuj(uczen);
        }

        public string PobierzDzienTygodniaZNajwiekszaNieobecnoscia(UczenObecnosci uczen)
        {
            return Analizuj(uczen).DzienTygodnia;
        }

        public int PobierzNumerLekcjiZNajwiekszaNieobecnoscia(UczenObecnosci uczen)
        {
            return Analizuj(uczen).NumerLekcji;
        }

        public static string PobierzDzienTygodnia(string data)
        {
            return PobierzDzienTygodniaStatycznie(data);
        }

        private static string PobierzDzienTygodniaStatycznie(string data)
        {
            if (String.IsNullOrWhiteSpace(data)) return "";

            string tekst = data.Trim();
            string m = tekst.ToLowerInvariant().Replace("ą", "a").Replace("ę", "e").Replace("ł", "l")
                .Replace("ó", "o").Replace("ś", "s").Replace("ź", "z").Replace("ż", "z");
            if (m.IndexOf("poniedz") >= 0) return "Poniedziałek";
            if (m.IndexOf("wtorek") >= 0) return "Wtorek";
            if (m.IndexOf("sroda") >= 0 || m.IndexOf("środa") >= 0) return "Środa";
            if (m.IndexOf("czwartek") >= 0) return "Czwartek";
            if (m.IndexOf("piatek") >= 0) return "Piątek";
            if (m.IndexOf("sobot") >= 0) return "Sobota";
            if (m.IndexOf("niedz") >= 0) return "Niedziela";

            DateTime dzien;
            string[] formaty = { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "dd.MM", "d.M" };
            if (DateTime.TryParseExact(tekst, formaty, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AllowWhiteSpaces, out dzien))
            {
                switch (dzien.DayOfWeek)
                {
                    case DayOfWeek.Monday: return "Poniedziałek";
                    case DayOfWeek.Tuesday: return "Wtorek";
                    case DayOfWeek.Wednesday: return "Środa";
                    case DayOfWeek.Thursday: return "Czwartek";
                    case DayOfWeek.Friday: return "Piątek";
                    case DayOfWeek.Saturday: return "Sobota";
                    default: return "Niedziela";
                }
            }
            return "";
        }

        private static int GetValue(Dictionary<int, int> slownik, int klucz)
        {
            int wartosc;
            return slownik.TryGetValue(klucz, out wartosc) ? wartosc : 0;
        }

        private static int GetValue(Dictionary<string, int> slownik, string klucz)
        {
            int wartosc;
            return slownik.TryGetValue(klucz, out wartosc) ? wartosc : 0;
        }

        private static string NajwiekszyKluczDnia(Dictionary<string, int> slownik)
        {
            string wynik = null;
            int max = 0;
            foreach (var para in slownik)
                if (para.Value > max) { wynik = para.Key; max = para.Value; }
            return wynik ?? "";
        }

        private static int NajwiekszaLekcja(Dictionary<int, int> slownik)
        {
            int wynik = 0;
            int max = 0;
            foreach (var para in slownik)
                if (para.Value > max) { wynik = para.Key; max = para.Value; }
            return wynik;
        }
    }

    public sealed class procentNieobecnosci
    {
        private readonly ProcentNieobecnosci implementacja = new ProcentNieobecnosci();

        public double Oblicz(UczenObecnosci uczen) { return implementacja.Oblicz(uczen); }
        public double LiczProcentNieobecnosci(UczenObecnosci uczen) { return implementacja.LiczProcentNieobecnosci(uczen); }
        public double PobierzProcentNieobecnosci(UczenObecnosci uczen) { return implementacja.PobierzProcentNieobecnosci(uczen); }
        public WynikNieobecnosci Analizuj(UczenObecnosci uczen) { return implementacja.Analizuj(uczen); }
        public WynikNieobecnosci PobierzWynik(UczenObecnosci uczen) { return implementacja.PobierzWynik(uczen); }
        public string PobierzDzienTygodniaZNajwiekszaNieobecnoscia(UczenObecnosci uczen) { return implementacja.PobierzDzienTygodniaZNajwiekszaNieobecnoscia(uczen); }
        public int PobierzNumerLekcjiZNajwiekszaNieobecnoscia(UczenObecnosci uczen) { return implementacja.PobierzNumerLekcjiZNajwiekszaNieobecnoscia(uczen); }
    }
}
