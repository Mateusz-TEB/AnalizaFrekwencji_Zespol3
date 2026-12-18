namespace Matematyka.WinForms
{
    partial class FormFrekwencja
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonOtworz;
        private System.Windows.Forms.DataGridView dataGridViewFrekwencja;
        private System.Windows.Forms.NumericUpDown numericUpDownLimit;
        private System.Windows.Forms.Label labelLimit;
        private System.Windows.Forms.Label labelPodsumowanie;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonOtworz = new System.Windows.Forms.Button();
            this.dataGridViewFrekwencja = new System.Windows.Forms.DataGridView();
            this.numericUpDownLimit = new System.Windows.Forms.NumericUpDown();
            this.labelLimit = new System.Windows.Forms.Label();
            this.labelPodsumowanie = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFrekwencja)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLimit)).BeginInit();
            this.SuspendLayout();

            this.buttonOtworz.Location = new System.Drawing.Point(12, 12);
            this.buttonOtworz.Name = "buttonOtworz";
            this.buttonOtworz.Size = new System.Drawing.Size(180, 35);
            this.buttonOtworz.Text = "Wczytaj plik CSV";
            this.buttonOtworz.UseVisualStyleBackColor = true;
            this.buttonOtworz.Click += new System.EventHandler(this.buttonOtworz_Click);

            this.labelLimit.Location = new System.Drawing.Point(210, 18);
            this.labelLimit.Size = new System.Drawing.Size(95, 23);
            this.labelLimit.Text = "Liczba uczniów:";

            this.numericUpDownLimit.Location = new System.Drawing.Point(305, 14);
            this.numericUpDownLimit.Minimum = 0;
            this.numericUpDownLimit.Maximum = 1000;
            this.numericUpDownLimit.Value = 10;
            this.numericUpDownLimit.Size = new System.Drawing.Size(60, 20);
            this.numericUpDownLimit.ValueChanged += new System.EventHandler(this.numericUpDownLimit_ValueChanged);

            this.labelPodsumowanie.Location = new System.Drawing.Point(380, 18);
            this.labelPodsumowanie.Size = new System.Drawing.Size(430, 23);
            this.labelPodsumowanie.Text = "Nie wczytano danych";

            this.dataGridViewFrekwencja.AllowUserToAddRows = false;
            this.dataGridViewFrekwencja.AllowUserToDeleteRows = false;
            this.dataGridViewFrekwencja.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewFrekwencja.Location = new System.Drawing.Point(12, 55);
            this.dataGridViewFrekwencja.Name = "dataGridViewFrekwencja";
            this.dataGridViewFrekwencja.ReadOnly = true;
            this.dataGridViewFrekwencja.RowHeadersVisible = false;
            this.dataGridViewFrekwencja.Size = new System.Drawing.Size(860, 394);
            this.dataGridViewFrekwencja.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewFrekwencja.Columns.Add("Uczen", "Uczeñ");
            this.dataGridViewFrekwencja.Columns.Add("Klasa", "Klasa");
            this.dataGridViewFrekwencja.Columns.Add("Numer", "Numer");
            this.dataGridViewFrekwencja.Columns.Add("Nieobecnosci", "Nieobecnoœci");
            this.dataGridViewFrekwencja.Columns.Add("Frekwencja", "Frekwencja");
            this.dataGridViewFrekwencja.Columns[4].DefaultCellStyle.Format = "0.0";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 461);
            this.Controls.Add(this.buttonOtworz);
            this.Controls.Add(this.labelLimit);
            this.Controls.Add(this.numericUpDownLimit);
            this.Controls.Add(this.labelPodsumowanie);
            this.Controls.Add(this.dataGridViewFrekwencja);
            this.Name = "FormFrekwencja";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Najgorsza frekwencja";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFrekwencja)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLimit)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
