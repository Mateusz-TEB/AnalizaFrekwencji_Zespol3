using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Matematyka.Core;

namespace Matematyka.Tests
{
    [TestClass]
    public class PierwszeLubOstatnieTest
    {
        [TestMethod]
        public void Analizuj_WskazujeDzienZNajwiekszaLicbaNieobecnosciNaKrawedziach()
        {
            var uczniowie = new List<UczenObecnosci>
            {
                UtworzUczen("Anna", "A", "3A",
                    UtworzLekcja("07.12.2026", 1, StatusObecnosci.Obecny),
                    UtworzLekcja("07.12.2026", 8, StatusObecnosci.Nieobecny),
                    UtworzLekcja("08.12.2026", 1, StatusObecnosci.Obecny),
                    UtworzLekcja("08.12.2026", 8, StatusObecnosci.Nieobecny)),
                UtworzUczen("Jan", "B", "3A",
                    UtworzLekcja("07.12.2026", 1, StatusObecnosci.Nieobecny),
                    UtworzLekcja("07.12.2026", 8, StatusObecnosci.Obecny),
                    UtworzLekcja("08.12.2026", 1, StatusObecnosci.Obecny),
                    UtworzLekcja("08.12.2026", 8, StatusObecnosci.Obecny))
            };

            WynikPierwszeLubOstatnie wynik = new pierwszeLubOstatnie().PobierzNajczestszyDzien(uczniowie, "3A");

            Assert.AreEqual("Poniedziałek", wynik.DzienTygodnia);
            Assert.AreEqual(2, wynik.LiczbaNieobecnosci);
        }

        [TestMethod]
        public void Analizuj_NowyCSVZliczaNieobecnosciWDniachBezNumerowLekcji()
        {
            var uczniowie = new List<UczenObecnosci>
            {
                UtworzUczen("Anna", "A", "3B",
                    UtworzLekcja("2026-09-03", 0, StatusObecnosci.Nieobecny),
                    UtworzLekcja("2026-09-07", 0, StatusObecnosci.Nieobecny)),
                UtworzUczen("Jan", "B", "3B",
                    UtworzLekcja("2026-09-03", 0, StatusObecnosci.Obecny),
                    UtworzLekcja("2026-09-07", 0, StatusObecnosci.Nieobecny))
            };

            WynikPierwszeLubOstatnie wynik = new PierwszeLubOstatnie().PobierzNajczestszyDzien(uczniowie, "3B");

            Assert.AreEqual("Poniedziałek", wynik.DzienTygodnia);
            Assert.AreEqual(2, wynik.LiczbaNieobecnosci);
        }

        [TestMethod]
        public void Analizuj_BrakNieobecnosciPodajePustyDzien()
        {
            var uczniowie = new List<UczenObecnosci>
            {
                UtworzUczen("Anna", "A", "3A",
                    UtworzLekcja("07.12.2026", 1, StatusObecnosci.Obecny),
                    UtworzLekcja("07.12.2026", 8, StatusObecnosci.Obecny))
            };

            WynikPierwszeLubOstatnie wynik = new PierwszeLubOstatnie().PobierzNajczestszyDzien(uczniowie, "3A");

            Assert.AreEqual("", wynik.DzienTygodnia);
            Assert.AreEqual(0, wynik.LiczbaNieobecnosci);
        }

        [TestMethod]
        public void Analizuj_WyznaczaGraniczneLekcjeIndywidualnieDlaDnia()
        {
            var uczniowie = new List<UczenObecnosci>
            {
                UtworzUczen("Anna", "A", "3A",
                    UtworzLekcja("07.12.2026", 1, StatusObecnosci.Obecny),
                    UtworzLekcja("07.12.2026", 8, StatusObecnosci.Nieobecny),
                    UtworzLekcja("08.12.2026", 2, StatusObecnosci.Nieobecny))
            };

            WynikPierwszeLubOstatnie wynik = new PierwszeLubOstatnie().PobierzNajczestszyDzien(uczniowie, "3A");

            Assert.AreEqual("Poniedziałek", wynik.DzienTygodnia);
            Assert.AreEqual(1, wynik.LiczbaOstatnichLekcji);
        }

        private static UczenObecnosci UtworzUczen(string imie, string nazwisko, string klasa, params LekcjaObecnosci[] lekcje)
        {
            var uczen = new UczenObecnosci { Imie = imie, Nazwisko = nazwisko, Klasa = klasa };
            uczen.Lekcje.AddRange(lekcje);
            return uczen;
        }

        private static LekcjaObecnosci UtworzLekcja(string data, int numer, StatusObecnosci status)
        {
            return new LekcjaObecnosci { Data = data, NumerLekcji = numer, Status = status };
        }
    }
}
