using System;
using System.Collections.Generic;
using System.Linq;

namespace Matematyka.Core
{
    public sealed class Frekwencja
    {
        public List<UczenObecnosci> PobierzNajgorszych(IEnumerable<UczenObecnosci> uczniowie)
        {
            return SortujOdNajgorszej(uczniowie);
        }

        public List<UczenObecnosci> PobierzNajgorszych(IEnumerable<UczenObecnosci> uczniowie, int liczba)
        {
            return PobierzNajgorszychFrekwencje(uczniowie, liczba);
        }

        public List<UczenObecnosci> NajgorszaFrekwencja(IEnumerable<UczenObecnosci> uczniowie, int liczba)
        {
            return PobierzNajgorszychFrekwencje(uczniowie, liczba);
        }

        public static List<UczenObecnosci> PobierzNajgorszychFrekwencje(IEnumerable<UczenObecnosci> uczniowie, int liczba)
        {
            if (uczniowie == null) throw new ArgumentNullException("uczniowie");
            if (liczba < 0) throw new ArgumentOutOfRangeException("liczba", "Liczba uczniów nie mo¿e byæ ujemna.");

            return uczniowie
                .Where(u => u != null)
                .Where(u => u.LiczbaLekcji > 0)
                .OrderBy(u => u.ProcentFrekwencji)
                .ThenBy(u => u.PelneNazwisko, StringComparer.CurrentCultureIgnoreCase)
                .Take(liczba)
                .ToList();
        }

        public static List<UczenObecnosci> SortujOdNajgorszej(IEnumerable<UczenObecnosci> uczniowie)
        {
            if (uczniowie == null) throw new ArgumentNullException("uczniowie");
            return uczniowie
                .Where(u => u != null)
                .Where(u => u.LiczbaLekcji > 0)
                .OrderBy(u => u.ProcentFrekwencji)
                .ThenBy(u => u.PelneNazwisko, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        public static List<UczenObecnosci> GetWorstAttendance(IEnumerable<UczenObecnosci> uczniowie, int liczba)
        {
            return PobierzNajgorszychFrekwencje(uczniowie, liczba);
        }
    }

    public sealed class frekwencja
    {
        private readonly Frekwencja implementacja = new Frekwencja();

        public List<UczenObecnosci> PobierzNajgorszych(IEnumerable<UczenObecnosci> uczniowie)
        {
            return implementacja.PobierzNajgorszych(uczniowie);
        }

        public List<UczenObecnosci> PobierzNajgorszych(IEnumerable<UczenObecnosci> uczniowie, int liczba)
        {
            return implementacja.PobierzNajgorszych(uczniowie, liczba);
        }

        public List<UczenObecnosci> NajgorszaFrekwencja(IEnumerable<UczenObecnosci> uczniowie, int liczba)
        {
            return implementacja.NajgorszaFrekwencja(uczniowie, liczba);
        }

        public static List<UczenObecnosci> PobierzNajgorszychFrekwencje(IEnumerable<UczenObecnosci> uczniowie, int liczba)
        {
            return Frekwencja.PobierzNajgorszychFrekwencje(uczniowie, liczba);
        }

        public static List<UczenObecnosci> SortujOdNajgorszej(IEnumerable<UczenObecnosci> uczniowie)
        {
            return Frekwencja.SortujOdNajgorszej(uczniowie);
        }
    }
}
