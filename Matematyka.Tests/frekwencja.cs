using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Matematyka.Core;

namespace Matematyka.Tests
{
    [TestClass]
    public class FrekwencjaTest
    {
        [TestMethod]
        public void SortujOdNajgorszej_PorzadkujeRosnacoPoProcentach()
        {
            var uczniowie = new List<UczenObecnosci>
            {
                Utworz("Anna", "Dobra", 9, 1),
                Utworz("Jan", "Slaba", 5, 5),
                Utworz("Piotr", "Srednia", 7, 3)
            };

            List<UczenObecnosci> wynik = Frekwencja.SortujOdNajgorszej(uczniowie);

            Assert.AreEqual("Jan Slaba", wynik[0].PelneNazwisko);
            Assert.AreEqual("Piotr Srednia", wynik[1].PelneNazwisko);
            Assert.AreEqual("Anna Dobra", wynik[2].PelneNazwisko);
        }

        [TestMethod]
        public void PobierzNajgorszych_OgraniczaListeIWykluczaNieklasyfikowanych()
        {
            var uczniowie = new List<UczenObecnosci>
            {
                Utworz("Anna", "A", 8, 2),
                Utworz("Jan", "B", 4, 6),
                Utworz("Ewa", "C", 0, 0),
                Utworz("Marek", "D", 5, 5)
            };

            List<UczenObecnosci> wynik = Frekwencja.PobierzNajgorszychFrekwencje(uczniowie, 2);

            Assert.AreEqual(2, wynik.Count);
            Assert.AreEqual("Jan B", wynik[0].PelneNazwisko);
            Assert.AreEqual("Marek D", wynik[1].PelneNazwisko);
        }

        private static UczenObecnosci Utworz(string imie, string nazwisko, int obecnosci, int nieobecnosci)
        {
            var uczen = new UczenObecnosci { Imie = imie, Nazwisko = nazwisko };
            for (int i = 0; i < obecnosci; i++)
                uczen.Lekcje.Add(new LekcjaObecnosci { Status = StatusObecnosci.Obecny });
            for (int i = 0; i < nieobecnosci; i++)
                uczen.Lekcje.Add(new LekcjaObecnosci { Status = StatusObecnosci.Nieobecny });
            return uczen;
        }
    }
}
