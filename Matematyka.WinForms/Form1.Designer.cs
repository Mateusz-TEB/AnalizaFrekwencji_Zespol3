namespace Matematyka.WinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonTabelka = new System.Windows.Forms.Button();
            this.buttonFrekwencja = new System.Windows.Forms.Button();
            this.buttonProcentNieobecnosci = new System.Windows.Forms.Button();
            this.buttonPierwszeLubOstatnie = new System.Windows.Forms.Button();
            this.buttonFiltr = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.buttonTabelka.Location = new System.Drawing.Point(260, 195);
            this.buttonTabelka.Name = "buttonTabelka";
            this.buttonTabelka.Size = new System.Drawing.Size(280, 48);
            this.buttonTabelka.Text = "Tabelka";
            this.buttonTabelka.Click += new System.EventHandler(this.ButtonTabelka_Click);

            this.buttonFrekwencja.Location = new System.Drawing.Point(260, 255);
            this.buttonFrekwencja.Name = "buttonFrekwencja";
            this.buttonFrekwencja.Size = new System.Drawing.Size(280, 48);
            this.buttonFrekwencja.Text = "Najgorsza frekwencja";
            this.buttonFrekwencja.Click += new System.EventHandler(this.ButtonFrekwencja_Click);

            this.buttonProcentNieobecnosci.Location = new System.Drawing.Point(260, 315);
            this.buttonProcentNieobecnosci.Name = "buttonProcentNieobecnosci";
            this.buttonProcentNieobecnosci.Size = new System.Drawing.Size(280, 48);
            this.buttonProcentNieobecnosci.Text = "Procent nieobecności ucznia";
            this.buttonProcentNieobecnosci.Click += new System.EventHandler(this.ButtonProcentNieobecnosci_Click);

            this.buttonPierwszeLubOstatnie.Location = new System.Drawing.Point(260, 375);
            this.buttonPierwszeLubOstatnie.Name = "buttonPierwszeLubOstatnie";
            this.buttonPierwszeLubOstatnie.Size = new System.Drawing.Size(280, 48);
            this.buttonPierwszeLubOstatnie.Text = "Najczęściej opuszczany dzień";
            this.buttonPierwszeLubOstatnie.Click += new System.EventHandler(this.ButtonPierwszeLubOstatnie_Click);

            this.buttonFiltr.Location = new System.Drawing.Point(260, 435);
            this.buttonFiltr.Name = "buttonFiltr";
            this.buttonFiltr.Size = new System.Drawing.Size(280, 48);
            this.buttonFiltr.Text = "Filtr frekwencji poniżej 50%";
            this.buttonFiltr.Click += new System.EventHandler(this.ButtonFiltr_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 510);
            this.Controls.Add(this.buttonTabelka);
            this.Controls.Add(this.buttonFrekwencja);
            this.Controls.Add(this.buttonProcentNieobecnosci);
            this.Controls.Add(this.buttonPierwszeLubOstatnie);
            this.Controls.Add(this.buttonFiltr);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Analizator frekwencji";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button buttonTabelka;
        private System.Windows.Forms.Button buttonFrekwencja;
        private System.Windows.Forms.Button buttonProcentNieobecnosci;
        private System.Windows.Forms.Button buttonPierwszeLubOstatnie;
        private System.Windows.Forms.Button buttonFiltr;
    }
}

