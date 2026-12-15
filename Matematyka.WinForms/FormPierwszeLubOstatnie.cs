using Matematyka.Core;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Matematyka.WinForms
{
    public partial class FormPierwszeLubOstatnie : Form
    {
        private readonly List<UczenObecnosci> uczniowie = new List<UczenObecnosci>();

        public FormPierwszeLubOstatnie()
        {
            InitializeComponent();
        }

        public void WczytajDane(List<UczenObecnosci> dane)
        {
            uczniowie.Clear();
            if (dane != null) uczniowie.AddRange(dane);
            WyswietlWyniki();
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
                    WyswietlWyniki();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Błąd wczytywania", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void WyswietlWyniki()
        {
            dataGridViewPierwszeLubOstatnie.Rows.Clear();
            List<WynikPierwszeLubOstatnie> wyniki = new PierwszeLubOstatnie().Analizuj(uczniowie);

            foreach (WynikPierwszeLubOstatnie wynik in wyniki)
            {
                dataGridViewPierwszeLubOstatnie.Rows.Add(
                    wynik.Klasa,
                    String.IsNullOrWhiteSpace(wynik.DzienTygodnia) ? "Brak danych" : wynik.DzienTygodnia,
                    wynik.LiczbaNieobecnosci,
                    wynik.LiczbaPierwszychLekcji,
                    wynik.LiczbaOstatnichLekcji);
            }

            labelPodsumowanie.Text = wyniki.Count == 0
                ? "Brak danych o klasach"
                : "Przeanalizowano klasy: " + wyniki.Count;
        }

        public void Odswiez()
        {
            WyswietlWyniki();
        }
    }
}
