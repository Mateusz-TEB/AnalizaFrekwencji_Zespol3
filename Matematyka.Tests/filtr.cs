using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Matematyka.Core;

namespace Matematyka.Tests
{
    [TestClass]
    public class FiltrTest
    {
        [TestMethod]
        public void FiltrujPonizej50_ZwracaTylkoFrekwencjePonizejProgu()
        {
            var uczniowie = new List<UczenObecnosci>
            {
                Utworz("Anna", "A", 4, 6),
                Utworz("Jan", "B", 5, 5),
                Utworz("Piotr", "C", 3, 7),
                Utworz("Ewa", "D", 0, 0)
            };

            List<UczenObecnosci> wynik = Filtr.PobierzZagrozonych(uczniowie);

            Assert.AreEqual(2, wynik.Count);
            Assert.AreEqual("Piotr C", wynik[0].PelneNazwisko);
            Assert.AreEqual("Anna A", wynik[1].PelneNazwisko);
        }

        [TestMethod]
        public void FiltrujPonizej50_NieZwracaFrekwencjiRownej50()
        {
            var uczniowie = new List<UczenObecnosci>
            {
                Utworz("Jan", "B", 5, 5)
            };

            List<UczenObecnosci> wynik = Filtr.FiltrujPonizej50(uczniowie);

            Assert.AreEqual(0, wynik.Count);
        }

        [TestMethod]
        public void FiltrujPonizej50_NullZwracaWyjatek()
        {
            Assert.ThrowsException<System.ArgumentNullException>(() => Filtr.FiltrujPonizej50(null));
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
