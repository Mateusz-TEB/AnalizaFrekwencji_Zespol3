using Microsoft.VisualStudio.TestTools.UnitTesting;
using Matematyka.Core;

namespace Matematyka.Tests
{
    [TestClass]
    public class ProcentNieobecnosciTest
    {
        [TestMethod]
        public void LiczProcentNieobecnosci_ZliczaNieusprawiedliwioneIusprawiedliwione()
        {
            var uczen = new UczenObecnosci();
            uczen.Lekcje.Add(new LekcjaObecnosci { Status = StatusObecnosci.Obecny });
            uczen.Lekcje.Add(new LekcjaObecnosci { Status = StatusObecnosci.Nieobecny });
            uczen.Lekcje.Add(new LekcjaObecnosci { Status = StatusObecnosci.NieobecnyUsprawiedliwiony });

            var wynik = new ProcentNieobecnosci().LiczProcentNieobecnosci(uczen);

            Assert.AreEqual(66.666, wynik, 0.01);
        }

        [TestMethod]
        public void Analizuj_WskazujeNajgorszyDzienINumerLekcji()
        {
            var uczen = new UczenObecnosci();
            uczen.Lekcje.Add(new LekcjaObecnosci { Data = "07.12.2026", NumerLekcji = 8, Status = StatusObecnosci.Nieobecny });
            uczen.Lekcje.Add(new LekcjaObecnosci { Data = "07.12.2026", NumerLekcji = 8, Status = StatusObecnosci.NieobecnyUsprawiedliwiony });
            uczen.Lekcje.Add(new LekcjaObecnosci { Data = "08.12.2026", NumerLekcji = 1, Status = StatusObecnosci.Nieobecny });
            uczen.Lekcje.Add(new LekcjaObecnosci { Data = "08.12.2026", NumerLekcji = 1, Status = StatusObecnosci.Obecny });

            WynikNieobecnosci wynik = new procentNieobecnosci().Analizuj(uczen);

            Assert.AreEqual("Poniedziałek", wynik.DzienTygodnia);
            Assert.AreEqual(8, wynik.NumerLekcji);
            Assert.AreEqual(75.0, wynik.ProcentNieobecnosci, 0.001);
        }

        [TestMethod]
        public void Analizuj_SpoznienieNieJestNieobecnoscia()
        {
            var uczen = new UczenObecnosci();
            uczen.Lekcje.Add(new LekcjaObecnosci { Data = "2026-09-03", Status = StatusObecnosci.Obecny });

            WynikNieobecnosci wynik = new ProcentNieobecnosci().Analizuj(uczen);

            Assert.AreEqual(0.0, wynik.ProcentNieobecnosci);
            Assert.AreEqual(0, wynik.LiczbaNieobecnosci);
            Assert.AreEqual(1, wynik.LiczbaZnanychLekcji);
        }

        [TestMethod]
        public void Analizuj_BrakNieobecnosciNiePodajeMaksimum()
        {
            var uczen = new UczenObecnosci();
            uczen.Lekcje.Add(new LekcjaObecnosci { Data = "07.12.2026", NumerLekcji = 1, Status = StatusObecnosci.Obecny });

            WynikNieobecnosci wynik = new ProcentNieobecnosci().Analizuj(uczen);

            Assert.AreEqual(0.0, wynik.ProcentNieobecnosci);
            Assert.AreEqual("", wynik.DzienTygodnia);
            Assert.AreEqual(0, wynik.NumerLekcji);
        }
    }
}
