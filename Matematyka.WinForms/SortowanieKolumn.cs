using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace Matematyka.WinForms
{
    public static class SortowanieKolumn
    {
        private sealed class StanSortowania
        {
            public int Kolumna = -1;
            public ListSortDirection Kierunek = ListSortDirection.Ascending;
        }

        private sealed class PorownywaczKomorek : System.Collections.IComparer
        {
            private readonly int kolumna;
            private readonly ListSortDirection kierunek;

            public PorownywaczKomorek(int kolumna, ListSortDirection kierunek)
            {
                this.kolumna = kolumna;
                this.kierunek = kierunek;
            }

            public int Compare(object a, object b)
            {
                var wierszA = a as DataGridViewRow;
                var wierszB = b as DataGridViewRow;
                if (wierszA == null || wierszB == null) return 0;

                object wartoscA = wierszA.Cells[kolumna].Value;
                object wartoscB = wierszB.Cells[kolumna].Value;
                int wynik = PorownajWartosci(wartoscA, wartoscB);
                return kierunek == ListSortDirection.Ascending ? wynik : -wynik;
            }

            private static int PorownajWartosci(object wartoscA, object wartoscB)
            {
                if (wartoscA == null && wartoscB == null) return 0;
                if (wartoscA == null) return -1;
                if (wartoscB == null) return 1;

                decimal liczbaA;
                decimal liczbaB;
                if (decimal.TryParse(Convert.ToString(wartoscA, CultureInfo.InvariantCulture), NumberStyles.Any,
                    CultureInfo.InvariantCulture, out liczbaA) &&
                    decimal.TryParse(Convert.ToString(wartoscB, CultureInfo.InvariantCulture), NumberStyles.Any,
                        CultureInfo.InvariantCulture, out liczbaB))
                {
                    return liczbaA.CompareTo(liczbaB);
                }

                CompareInfo porownywacz = CultureInfo.GetCultureInfo("pl-PL").CompareInfo;
                return porownywacz.Compare(Convert.ToString(wartoscA), Convert.ToString(wartoscB),
                    CompareOptions.IgnoreCase);
            }
        }

        private static readonly Dictionary<DataGridView, StanSortowania> Stany =
            new Dictionary<DataGridView, StanSortowania>();

        public static void WlaczSortowanie(DataGridView tabela)
        {
            if (tabela == null) return;

            foreach (DataGridViewColumn kolumna in tabela.Columns)
                kolumna.SortMode = DataGridViewColumnSortMode.Programmatic;

            tabela.ColumnHeaderMouseClick -= KolumnaNaglowekKliknieta;
            tabela.ColumnHeaderMouseClick += KolumnaNaglowekKliknieta;

            if (!Stany.ContainsKey(tabela))
                Stany[tabela] = new StanSortowania();
        }

        private static void KolumnaNaglowekKliknieta(object sender, DataGridViewCellMouseEventArgs e)
        {
            var tabela = sender as DataGridView;
            if (tabela == null || e.ColumnIndex < 0 || tabela.Rows.Count == 0) return;

            StanSortowania stan;
            if (!Stany.TryGetValue(tabela, out stan))
            {
                stan = new StanSortowania();
                Stany[tabela] = stan;
            }

            ListSortDirection kierunek = ListSortDirection.Ascending;
            if (stan.Kolumna == e.ColumnIndex && stan.Kierunek == ListSortDirection.Ascending)
                kierunek = ListSortDirection.Descending;

            tabela.Sort(new PorownywaczKomorek(e.ColumnIndex, kierunek));

            foreach (DataGridViewColumn kolumna in tabela.Columns)
                kolumna.HeaderCell.SortGlyphDirection = SortOrder.None;

            tabela.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection =
                kierunek == ListSortDirection.Ascending ? SortOrder.Ascending : SortOrder.Descending;

            stan.Kolumna = e.ColumnIndex;
            stan.Kierunek = kierunek;
        }
    }
}
