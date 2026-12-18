using Matematyka.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Matematyka.WinForms
{
    public partial class FormFrekwencja : Form
    {
        private readonly List<UczenObecnosci> uczniowie = new List<UczenObecnosci>();

        public FormFrekwencja()
        {
            InitializeComponent();
            SortowanieKolumn.WlaczSortowanie(dataGridViewFrekwencja);
        }

        public void WczytajDane(List<UczenObecnosci> dane)
        {
            uczniowie.Clear();
            if (dane != null) uczniowie.AddRange(dane);
            WyswietlNajgorszych();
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
                    WyswietlNajgorszych();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "B³¹d wczytywania", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void WyswietlNajgorszych()
        {
            dataGridViewFrekwencja.Rows.Clear();
            List<UczenObecnosci> wynik = Frekwencja.SortujOdNajgorszej(uczniowie);

            foreach (UczenObecnosci uczen in wynik)
            {
                int index = dataGridViewFrekwencja.Rows.Add(
                    uczen.PelneNazwisko,
                    uczen.Klasa,
                    uczen.NumerZDziennika,
                    uczen.LiczbaNieobecnosci,
                    uczen.ProcentFrekwencji);

                DataGridViewRow wiersz = dataGridViewFrekwencja.Rows[index];
                wiersz.Cells[4].Style.BackColor = uczen.ProcentFrekwencji < 75
                    ? Color.LightCoral
                    : uczen.ProcentFrekwencji < 90 ? Color.Khaki : Color.White;
            }

            labelPodsumowanie.Text = wynik.Count == 0
                ? "Brak uczniów z danymi frekwencji"
                : "Najgorsza frekwencja: " + wynik.Count + " uczniów";
        }

        private void numericUpDownLimit_ValueChanged(object sender, EventArgs e)
        {
            WyswietlNajgorszychLimitu((int)numericUpDownLimit.Value);
        }

        private void WyswietlNajgorszychLimitu(int limit)
        {
            dataGridViewFrekwencja.Rows.Clear();
            List<UczenObecnosci> wynik = Frekwencja.PobierzNajgorszychFrekwencje(uczniowie, limit);
            foreach (UczenObecnosci uczen in wynik)
            {
                int index = dataGridViewFrekwencja.Rows.Add(
                    uczen.PelneNazwisko, uczen.Klasa, uczen.NumerZDziennika,
                    uczen.LiczbaNieobecnosci, uczen.ProcentFrekwencji);
                dataGridViewFrekwencja.Rows[index].Cells[4].Style.BackColor =
                    uczen.ProcentFrekwencji < 75 ? Color.LightCoral : uczen.ProcentFrekwencji < 90 ? Color.Khaki : Color.White;
            }
            labelPodsumowanie.Text = "Wyœwietlono " + wynik.Count + " uczniów z najgorsz¹ frekwencj¹";
        }

        public void Odswiez()
        {
            WyswietlNajgorszychLimitu((int)numericUpDownLimit.Value);
        }
    }
}
