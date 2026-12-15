using System;
using System.Windows.Forms;

namespace Matematyka.WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ButtonTabelka_Click(object sender, EventArgs e)
        {
            using (var okno = new FormTabelka()) okno.ShowDialog(this);
        }

        private void ButtonFrekwencja_Click(object sender, EventArgs e)
        {
            using (var okno = new FormFrekwencja()) okno.ShowDialog(this);
        }

        private void ButtonProcentNieobecnosci_Click(object sender, EventArgs e)
        {
            using (var okno = new FormProcentNieobecnosci()) okno.ShowDialog(this);
        }

        private void ButtonPierwszeLubOstatnie_Click(object sender, EventArgs e)
        {
            using (var okno = new FormPierwszeLubOstatnie()) okno.ShowDialog(this);
        }

        private void ButtonFiltr_Click(object sender, EventArgs e)
        {
            using (var okno = new FormFiltr()) okno.ShowDialog(this);
        }
    }
}
