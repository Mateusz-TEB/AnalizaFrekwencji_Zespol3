using Matematyka.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Matematyka.WinForms
{
    public partial class FormProcentNieobecnosci : Form
    {
        private readonly List<UczenObecnosci> uczniowie = new List<UczenObecnosci>();

        public FormProcentNieobecnosci()
        {
            InitializeComponent();
        }

        public void WczytajDane(List<UczenObecnosci> dane)
        {
            uczniowie.Clear();
            if (dane != null) uczniowie.AddRange(dane);
            Wyswietl();
        }

        private void buttonOtworz_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Wczytaj dane nieobecności";
                dialog.Filter = "Pliki CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    uczniowie.Clear();
                    uczniowie.AddRange(new Wczytywanie().Wczytaj(dialog.FileName));
                    Wyswietl();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Błąd wczytywania", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Wyswietl()
        {
            dataGridViewNieobecnosci.Rows.Clear();
            var analiza = new ProcentNieobecnosci();

            foreach (UczenObecnosci uczen in uczniowie)
            {
                WynikNieobecnosci wynik = analiza.Analizuj(uczen);
                int index = dataGridViewNieobecnosci.Rows.Add(
                    uczen.PelneNazwisko,
                    uczen.Klasa,
                    uczen.NumerZDziennika,
                    wynik.LiczbaNieobecnosci,
                    wynik.ProcentNieobecnosci.ToString("0.0") + "%",
                    String.IsNullOrWhiteSpace(wynik.DzienTygodnia) ? "-" : wynik.DzienTygodnia,
                    wynik.NumerLekcji > 0 ? wynik.NumerLekcji + ". lekcja" : "-");

                DataGridViewRow wiersz = dataGridViewNieobecnosci.Rows[index];
                wiersz.Cells[4].Style.BackColor = wynik.ProcentNieobecnosci >= 25
                    ? Color.LightCoral
                    : wynik.ProcentNieobecnosci >= 10 ? Color.Khaki : Color.White;
            }

            labelPodsumowanie.Text = uczniowie.Count == 0
                ? "Brak danych o nieobecnościach"
                : "Przeanalizowano uczniów: " + uczniowie.Count;
        }
    }
}
