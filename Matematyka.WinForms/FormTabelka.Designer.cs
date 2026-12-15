namespace Matematyka.WinForms
{
    partial class FormTabelka
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonOtworz;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label labelPodsumowanie;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonOtworz = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.labelPodsumowanie = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            this.buttonOtworz.Location = new System.Drawing.Point(12, 12);
            this.buttonOtworz.Name = "buttonOtworz";
            this.buttonOtworz.Size = new System.Drawing.Size(180, 38);
            this.buttonOtworz.Text = "Wczytaj plik CSV";
            this.buttonOtworz.UseVisualStyleBackColor = true;
            this.buttonOtworz.Click += new System.EventHandler(this.buttonOtworz_Click);

            this.progressBar1.Location = new System.Drawing.Point(210, 18);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(180, 24);

            this.labelPodsumowanie.Location = new System.Drawing.Point(410, 18);
            this.labelPodsumowanie.Size = new System.Drawing.Size(420, 24);
            this.labelPodsumowanie.Text = "Nie wczytano danych";

            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.Location = new System.Drawing.Point(12, 58);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(860, 390);
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.Columns.Add("Uczen", "Uczeń");
            this.dataGridView1.Columns.Add("Klasa", "Klasa");
            this.dataGridView1.Columns.Add("Obecnosci", "Obecności");
            this.dataGridView1.Columns.Add("Nieobecnosci", "Nieobecności");
            this.dataGridView1.Columns.Add("Procent", "Frekwencja %");
            this.dataGridView1.Columns.Add("Pasek", "Wykres obecności");
            this.dataGridView1.Columns[4].DefaultCellStyle.Format = "0.0";
            this.dataGridView1.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dataGridView1_CellPainting);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 461);
            this.Controls.Add(this.buttonOtworz);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.labelPodsumowanie);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FormTabelka";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tabela frekwencji";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
