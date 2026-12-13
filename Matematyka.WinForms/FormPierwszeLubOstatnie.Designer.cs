namespace Matematyka.WinForms
{
    partial class FormPierwszeLubOstatnie
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewPierwszeLubOstatnie = new System.Windows.Forms.DataGridView();
            this.buttonOtworz = new System.Windows.Forms.Button();
            this.labelPodsumowanie = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPierwszeLubOstatnie)).BeginInit();
            this.SuspendLayout();

            this.buttonOtworz.Location = new System.Drawing.Point(12, 12);
            this.buttonOtworz.Name = "buttonOtworz";
            this.buttonOtworz.Size = new System.Drawing.Size(180, 35);
            this.buttonOtworz.Text = "Wczytaj plik CSV";
            this.buttonOtworz.UseVisualStyleBackColor = true;
            this.buttonOtworz.Click += new System.EventHandler(this.buttonOtworz_Click);

            this.dataGridViewPierwszeLubOstatnie.AllowUserToAddRows = false;
            this.dataGridViewPierwszeLubOstatnie.AllowUserToDeleteRows = false;
            this.dataGridViewPierwszeLubOstatnie.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewPierwszeLubOstatnie.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPierwszeLubOstatnie.Location = new System.Drawing.Point(12, 55);
            this.dataGridViewPierwszeLubOstatnie.Name = "dataGridViewPierwszeLubOstatnie";
            this.dataGridViewPierwszeLubOstatnie.ReadOnly = true;
            this.dataGridViewPierwszeLubOstatnie.RowHeadersVisible = false;
            this.dataGridViewPierwszeLubOstatnie.Size = new System.Drawing.Size(860, 394);
            this.dataGridViewPierwszeLubOstatnie.Columns.Add("Klasa", "Klasa");
            this.dataGridViewPierwszeLubOstatnie.Columns.Add("Dzien", "Najczęściej opuszczany dzień");
            this.dataGridViewPierwszeLubOstatnie.Columns.Add("Nieobecnosci", "Nieobecności");
            this.dataGridViewPierwszeLubOstatnie.Columns.Add("Pierwsza", "Pierwsza lekcja");
            this.dataGridViewPierwszeLubOstatnie.Columns.Add("Ostatnia", "Ostatnia lekcja");

            this.labelPodsumowanie.Location = new System.Drawing.Point(210, 18);
            this.labelPodsumowanie.Name = "labelPodsumowanie";
            this.labelPodsumowanie.Size = new System.Drawing.Size(560, 23);
            this.labelPodsumowanie.Text = "Nie wczytano danych";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 461);
            this.MinimumSize = new System.Drawing.Size(700, 400);
            this.Controls.Add(this.buttonOtworz);
            this.Controls.Add(this.dataGridViewPierwszeLubOstatnie);
            this.Controls.Add(this.labelPodsumowanie);
            this.Name = "FormPierwszeLubOstatnie";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pierwsze lub ostatnie lekcje";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPierwszeLubOstatnie)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dataGridViewPierwszeLubOstatnie;
        private System.Windows.Forms.Button buttonOtworz;
        private System.Windows.Forms.Label labelPodsumowanie;
    }
}
