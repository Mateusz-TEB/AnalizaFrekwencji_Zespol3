using System;
using System.Collections.Generic;
using System.Linq;

namespace Matematyka.Core
{
    public sealed class Filtr
    {
        public const double ProgFrekwencji = 50.0;

        public static List<UczenObecnosci> FiltrujPonizej50(IEnumerable<UczenObecnosci> uczniowie)
        {
            if (uczniowie == null) throw new ArgumentNullException("uczniowie");

            return uczniowie
                .Where(u => u != null)
                .Where(u => u.LiczbaLekcji > 0)
                .Where(u => u.ProcentFrekwencji < ProgFrekwencji)
                .OrderBy(u => u.ProcentFrekwencji)
                .ThenBy(u => u.PelneNazwisko, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        public static List<UczenObecnosci> PobierzZagrozonych(IEnumerable<UczenObecnosci> uczniowie)
        {
            return FiltrujPonizej50(uczniowie);
        }

        public static List<UczenObecnosci> PobierzPonizej50(IEnumerable<UczenObecnosci> uczniowie)
        {
            return FiltrujPonizej50(uczniowie);
        }

        public List<UczenObecnosci> Filtruj(IEnumerable<UczenObecnosci> uczniowie)
        {
            return FiltrujPonizej50(uczniowie);
        }
    }

    public sealed class filtr
    {
        public List<UczenObecnosci> FiltrujPonizej50(IEnumerable<UczenObecnosci> uczniowie)
        {
            return Filtr.FiltrujPonizej50(uczniowie);
        }

        public List<UczenObecnosci> PobierzZagrozonych(IEnumerable<UczenObecnosci> uczniowie)
        {
            return Filtr.PobierzZagrozonych(uczniowie);
        }

        public List<UczenObecnosci> PobierzPonizej50(IEnumerable<UczenObecnosci> uczniowie)
        {
            return Filtr.PobierzPonizej50(uczniowie);
        }
    }
}
