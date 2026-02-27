using System.Windows.Forms;

namespace lab18
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonShow1D = new Button();
            this.buttonCalc1D = new Button();
            this.buttonShow2D = new Button();
            this.buttonSwap2D = new Button();
            this.textBoxOutput = new TextBox();
            this.labelTitle = new Label();

            this.SuspendLayout();

            this.labelTitle.Text = "Масиви";
            this.labelTitle.Location = new System.Drawing.Point(20, 20);
            this.labelTitle.Width = 400;
            this.labelTitle.Height = 25;
            this.labelTitle.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);

            this.buttonShow1D.Text = "Показати 1D масив";
            this.buttonShow1D.Location = new System.Drawing.Point(20, 60);
            this.buttonShow1D.Width = 200;
            this.buttonShow1D.Height = 40;
            this.buttonShow1D.Click += new System.EventHandler(this.buttonShow1D_Click);

            this.buttonCalc1D.Text = "Обчислити 1D масив";
            this.buttonCalc1D.Location = new System.Drawing.Point(20, 120);
            this.buttonCalc1D.Width = 200;
            this.buttonCalc1D.Height = 40;
            this.buttonCalc1D.Click += new System.EventHandler(this.buttonCalc1D_Click);

            this.buttonShow2D.Text = "Показати 2D масив";
            this.buttonShow2D.Location = new System.Drawing.Point(20, 180);
            this.buttonShow2D.Width = 200;
            this.buttonShow2D.Height = 40;
            this.buttonShow2D.Click += new System.EventHandler(this.buttonShow2D_Click);

            this.buttonSwap2D.Text = "Перестановки 2D масиву";
            this.buttonSwap2D.Location = new System.Drawing.Point(20, 240);
            this.buttonSwap2D.Width = 200;
            this.buttonSwap2D.Height = 40;
            this.buttonSwap2D.Click += new System.EventHandler(this.buttonSwap2D_Click);

            this.textBoxOutput.Location = new System.Drawing.Point(240, 60);
            this.textBoxOutput.Multiline = true;
            this.textBoxOutput.Width = 440;
            this.textBoxOutput.Height = 220;
            this.textBoxOutput.ScrollBars = ScrollBars.Vertical;
            this.textBoxOutput.ReadOnly = true;
            this.textBoxOutput.Font = new System.Drawing.Font("Consolas", 11F);

            this.ClientSize = new System.Drawing.Size(700, 320);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.buttonShow1D);
            this.Controls.Add(this.buttonCalc1D);
            this.Controls.Add(this.buttonShow2D);
            this.Controls.Add(this.buttonSwap2D);
            this.Controls.Add(this.textBoxOutput);
            this.Text = "Коверда";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Button buttonShow1D;
        private Button buttonCalc1D;
        private Button buttonShow2D;
        private Button buttonSwap2D;
        private TextBox textBoxOutput;
        private Label labelTitle;
    }
}