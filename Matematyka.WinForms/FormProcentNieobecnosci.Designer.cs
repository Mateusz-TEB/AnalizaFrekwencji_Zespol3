namespace Matematyka.WinForms
{
    partial class FormProcentNieobecnosci
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonOtworz;
        private System.Windows.Forms.DataGridView dataGridViewNieobecnosci;
        private System.Windows.Forms.Label labelPodsumowanie;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonOtworz = new System.Windows.Forms.Button();
            this.dataGridViewNieobecnosci = new System.Windows.Forms.DataGridView();
            this.labelPodsumowanie = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNieobecnosci)).BeginInit();
            this.SuspendLayout();

            this.buttonOtworz.Location = new System.Drawing.Point(12, 12);
            this.buttonOtworz.Name = "buttonOtworz";
            this.buttonOtworz.Size = new System.Drawing.Size(180, 35);
            this.buttonOtworz.Text = "Wczytaj plik CSV";
            this.buttonOtworz.UseVisualStyleBackColor = true;
            this.buttonOtworz.Click += new System.EventHandler(this.buttonOtworz_Click);

            this.labelPodsumowanie.Location = new System.Drawing.Point(210, 18);
            this.labelPodsumowanie.Size = new System.Drawing.Size(560, 23);
            this.labelPodsumowanie.Text = "Nie wczytano danych";

            this.dataGridViewNieobecnosci.AllowUserToAddRows = false;
            this.dataGridViewNieobecnosci.AllowUserToDeleteRows = false;
            this.dataGridViewNieobecnosci.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewNieobecnosci.Location = new System.Drawing.Point(12, 55);
            this.dataGridViewNieobecnosci.Name = "dataGridViewNieobecnosci";
            this.dataGridViewNieobecnosci.ReadOnly = true;
            this.dataGridViewNieobecnosci.RowHeadersVisible = false;
            this.dataGridViewNieobecnosci.Size = new System.Drawing.Size(860, 394);
            this.dataGridViewNieobecnosci.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewNieobecnosci.Columns.Add("Uczen", "Uczeń");
            this.dataGridViewNieobecnosci.Columns.Add("Klasa", "Klasa");
            this.dataGridViewNieobecnosci.Columns.Add("Numer", "Numer");
            this.dataGridViewNieobecnosci.Columns.Add("Nieobecnosci", "Nieobecności");
            this.dataGridViewNieobecnosci.Columns.Add("Procent", "Procent nieobecności");
            this.dataGridViewNieobecnosci.Columns.Add("Dzien", "Najwięcej nieobecności: dzień");
            this.dataGridViewNieobecnosci.Columns.Add("Lekcja", "Najwięcej nieobecności: lekcja");

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 461);
            this.Controls.Add(this.buttonOtworz);
            this.Controls.Add(this.labelPodsumowanie);
            this.Controls.Add(this.dataGridViewNieobecnosci);
            this.Name = "FormProcentNieobecnosci";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Procent nieobecności ucznia";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNieobecnosci)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
