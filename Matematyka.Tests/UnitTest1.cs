using Microsoft.VisualStudio.TestTools.UnitTesting;
using Matematyka.Core;

namespace Matematyka.Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            var testJan = new test_jan();
            Assert.IsTrue(testJan.CzyJestParzysta(4));
        }

        [TestMethod]
        public void Wczytywanie_PomijaPusteWierszeINaglowkiPodsumowujace()
        {
            const string csv = "Imię;Nazwisko;Klasa;Numer z dziennika;Lekcja 1;Lekcja 2\nAnna;Kowalska;3A;1;+;-\nJan;Nowak;3A;2;obecny;nb\nPODSUMOWANIE KLASY;;;\n\n";

            var wynik = new Wczytywanie().ParsujCsv(csv);

            Assert.AreEqual(2, wynik.Count);
            Assert.AreEqual("Anna Kowalska", wynik[0].PelneNazwisko);
            Assert.AreEqual(50.0, wynik[0].ProcentFrekwencji, 0.001);
            Assert.AreEqual(1, wynik[0].LiczbaNieobecnosci);
            Assert.AreEqual(StatusObecnosci.Nieobecny, wynik[0].Lekcje[1].Status);
        }

        [TestMethod]
        public void RozpoznajStatus_RozpoznajeNieobecnoscUsprawiedliwiona()
        {
            Assert.AreEqual(StatusObecnosci.NieobecnyUsprawiedliwiony,
                Wczytywanie.RozpoznajStatus("U"));
        }

        [TestMethod]
        public void ParsujCsv_NowyFormatCSVRozpoznajeDaneISpoznienia()
        {
            const string csv = "NrDziennika;Imie;Nazwisko;Klasa;2026-09-03;2026-09-07\n1;Jan;Kowalski;3B;ob;sp\n2;Anna;Nowak;3B;nb;zw";

            var wynik = new Wczytywanie().WczytajDaneFrekwencji(csv);

            Assert.AreEqual(2, wynik.Count);
            Assert.AreEqual("3B", wynik[0].Klasa);
            Assert.AreEqual("1", wynik[0].NumerZDziennika);
            Assert.AreEqual(2, wynik[0].LiczbaObecnosci);
            Assert.AreEqual(StatusObecnosci.Obecny, wynik[0].Lekcje[1].Status);
            Assert.AreEqual("2026-09-07", wynik[0].Lekcje[1].Data);
            Assert.AreEqual(0, wynik[0].Lekcje[1].NumerLekcji);
            Assert.AreEqual(2, wynik[1].LiczbaNieobecnosci);
            Assert.AreEqual(StatusObecnosci.Nieobecny, wynik[1].Lekcje[0].Status);
            Assert.AreEqual(StatusObecnosci.NieobecnyUsprawiedliwiony, wynik[1].Lekcje[1].Status);
        }
    }
}
