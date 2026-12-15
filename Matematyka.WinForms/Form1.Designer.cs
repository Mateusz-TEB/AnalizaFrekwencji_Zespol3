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
            this.SuspendLayout();

            this.buttonTabelka.Location = new System.Drawing.Point(260, 195);
            this.buttonTabelka.Name = "buttonTabelka";
            this.buttonTabelka.Size = new System.Drawing.Size(280, 48);
            this.buttonTabelka.Text = "Tabelka";
            this.buttonTabelka.Click += new System.EventHandler(this.ButtonTabelka_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonTabelka);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Analizator frekwencji";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button buttonTabelka;
    }
}

