using Matematyka.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Matematyka.WinForms
{
    public partial class FormTabelka : Form
    {
        private readonly List<UczenObecnosci> uczniowie = new List<UczenObecnosci>();

        public FormTabelka()
        {
            InitializeComponent();
            SortowanieKolumn.WlaczSortowanie(dataGridView1);
        }

        private void buttonOtworz_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Wczytaj listę nieobecności";
                dialog.Filter = "Pliki CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
                dialog.FilterIndex = 1;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    uczniowie.Clear();
                    uczniowie.AddRange(new Wczytywanie().Wczytaj(dialog.FileName));
                    WyswietlTabele();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Błąd wczytywania", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void WyswietlTabele()
        {
            dataGridView1.Rows.Clear();
            progressBar1.Maximum = uczniowie.Count == 0 ? 1 : uczniowie.Count;
            progressBar1.Value = 0;

            foreach (UczenObecnosci uczen in uczniowie)
            {
                int index = dataGridView1.Rows.Add(
                    uczen.PelneNazwisko,
                    uczen.Klasa,
                    uczen.LiczbaObecnosci,
                    uczen.LiczbaNieobecnosci,
                    uczen.ProcentFrekwencji,
                    uczen.ProcentFrekwencji);

                DataGridViewRow wiersz = dataGridView1.Rows[index];
                wiersz.Tag = uczen;
                if (uczen.LiczbaLekcji > 0 && uczen.ProcentFrekwencji < 75)
                    wiersz.Cells[4].Style.BackColor = Color.LightCoral;
                else if (uczen.LiczbaLekcji > 0 && uczen.ProcentFrekwencji < 90)
                    wiersz.Cells[4].Style.BackColor = Color.Khaki;

                progressBar1.Value = index + 1 <= progressBar1.Maximum ? index + 1 : progressBar1.Maximum;
            }

            int nieklasyfikowani = 0;
            int krytyczni = 0;
            foreach (UczenObecnosci uczen in uczniowie)
            {
                if (uczen.LiczbaLekcji == 0) nieklasyfikowani++;
                else if (uczen.ProcentFrekwencji < 75) krytyczni++;
            }

            labelPodsumowanie.Text = "Uczeń: " + uczniowie.Count
                + " | nieklasyfikowani: " + nieklasyfikowani
                + " | frekwencja <75%: " + krytyczni;
        }

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 5) return;
            var uczen = dataGridView1.Rows[e.RowIndex].Tag as UczenObecnosci;
            if (uczen == null) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
            Rectangle pasek = Rectangle.Inflate(e.CellBounds, -4, -6);
            e.Graphics.FillRectangle(Brushes.WhiteSmoke, pasek);

            int szerokosc = (int)(pasek.Width * Math.Max(0, Math.Min(100, uczen.ProcentFrekwencji)) / 100.0);
            Color kolor = uczen.ProcentFrekwencji < 75 ? Color.Crimson :
                          uczen.ProcentFrekwencji < 90 ? Color.Goldenrod : Color.SeaGreen;
            e.Graphics.FillRectangle(new SolidBrush(kolor), new Rectangle(pasek.X, pasek.Y, szerokosc, pasek.Height));
            TextRenderer.DrawText(e.Graphics, uczen.ProcentFrekwencji.ToString("0.0") + "%",
                dataGridView1.Font, pasek, Color.Black,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            e.Handled = true;
        }
    }
}
