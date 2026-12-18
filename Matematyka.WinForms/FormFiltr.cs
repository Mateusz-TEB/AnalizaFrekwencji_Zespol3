using Matematyka.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Matematyka.WinForms
{
    public partial class FormFiltr : Form
    {
        private readonly List<UczenObecnosci> uczniowie = new List<UczenObecnosci>();

        public FormFiltr()
        {
            InitializeComponent();
            SortowanieKolumn.WlaczSortowanie(dataGridViewFiltr);
        }

        public void WczytajDane(List<UczenObecnosci> dane)
        {
            uczniowie.Clear();
            if (dane != null) uczniowie.AddRange(dane);
            WyswietlZagrozonych();
        }

        private void buttonOtworz_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Wczytaj dane frekwencji";
                dialog.Filter = "Pliki CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    uczniowie.Clear();
                    uczniowie.AddRange(new Wczytywanie().Wczytaj(dialog.FileName));
                    WyswietlZagrozonych();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Błąd wczytywania", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void WyswietlZagrozonych()
        {
            dataGridViewFiltr.Rows.Clear();
            List<UczenObecnosci> wynik = Filtr.PobierzZagrozonych(uczniowie);

            foreach (UczenObecnosci uczen in wynik)
            {
                int index = dataGridViewFiltr.Rows.Add(
                    uczen.PelneNazwisko,
                    uczen.Klasa,
                    uczen.NumerZDziennika,
                    uczen.LiczbaObecnosci,
                    uczen.LiczbaNieobecnosci,
                    uczen.ProcentFrekwencji);

                dataGridViewFiltr.Rows[index].DefaultCellStyle.BackColor = Color.LightCoral;
            }

            labelPodsumowanie.Text = wynik.Count == 0
                ? "Brak uczniów poniżej 50% frekwencji"
                : "Zagrożonych nieklasyfikowaniem: " + wynik.Count;
        }
    }
}
