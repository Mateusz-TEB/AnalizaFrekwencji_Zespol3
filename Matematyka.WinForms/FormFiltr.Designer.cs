namespace Matematyka.WinForms
{
    partial class FormFiltr
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonOtworz;
        private System.Windows.Forms.DataGridView dataGridViewFiltr;
        private System.Windows.Forms.Label labelPodsumowanie;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonOtworz = new System.Windows.Forms.Button();
            this.dataGridViewFiltr = new System.Windows.Forms.DataGridView();
            this.labelPodsumowanie = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFiltr)).BeginInit();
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

            this.dataGridViewFiltr.AllowUserToAddRows = false;
            this.dataGridViewFiltr.AllowUserToDeleteRows = false;
            this.dataGridViewFiltr.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewFiltr.Location = new System.Drawing.Point(12, 55);
            this.dataGridViewFiltr.Name = "dataGridViewFiltr";
            this.dataGridViewFiltr.ReadOnly = true;
            this.dataGridViewFiltr.RowHeadersVisible = false;
            this.dataGridViewFiltr.Size = new System.Drawing.Size(860, 394);
            this.dataGridViewFiltr.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewFiltr.Columns.Add("Uczen", "Uczeń");
            this.dataGridViewFiltr.Columns.Add("Klasa", "Klasa");
            this.dataGridViewFiltr.Columns.Add("Numer", "Numer");
            this.dataGridViewFiltr.Columns.Add("Obecnosci", "Obecności");
            this.dataGridViewFiltr.Columns.Add("Nieobecnosci", "Nieobecności");
            this.dataGridViewFiltr.Columns.Add("Frekwencja", "Frekwencja");
            this.dataGridViewFiltr.Columns[5].DefaultCellStyle.Format = "0.0";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 461);
            this.Controls.Add(this.buttonOtworz);
            this.Controls.Add(this.labelPodsumowanie);
            this.Controls.Add(this.dataGridViewFiltr);
            this.Name = "FormFiltr";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Filtr - frekwencja poniżej 50%";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFiltr)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
