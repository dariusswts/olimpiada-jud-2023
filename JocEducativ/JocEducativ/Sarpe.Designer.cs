namespace JocEducativ
{
    partial class Sarpe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlJoc = new Panel();
            lblAfisare = new Label();
            lblPunctaj = new Label();
            btnStart = new Button();
            btnStop = new Button();
            SuspendLayout();
            // 
            // pnlJoc
            // 
            pnlJoc.BackColor = Color.Black;
            pnlJoc.Location = new Point(21, 12);
            pnlJoc.Name = "pnlJoc";
            pnlJoc.Size = new Size(400, 400);
            pnlJoc.TabIndex = 0;
            // 
            // lblAfisare
            // 
            lblAfisare.AutoSize = true;
            lblAfisare.Location = new Point(444, 133);
            lblAfisare.Name = "lblAfisare";
            lblAfisare.Size = new Size(86, 15);
            lblAfisare.TabIndex = 1;
            lblAfisare.Text = "Afisare Punctaj";
            // 
            // lblPunctaj
            // 
            lblPunctaj.AutoSize = true;
            lblPunctaj.Location = new Point(475, 167);
            lblPunctaj.Name = "lblPunctaj";
            lblPunctaj.Size = new Size(13, 15);
            lblPunctaj.TabIndex = 2;
            lblPunctaj.Text = "0";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(21, 433);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 3;
            btnStart.Text = "Start joc";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(346, 433);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 4;
            btnStop.Text = "Stop joc";
            btnStop.UseVisualStyleBackColor = true;
            // 
            // Sarpe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 511);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(lblPunctaj);
            Controls.Add(lblAfisare);
            Controls.Add(pnlJoc);
            Name = "Sarpe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sarpe";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlJoc;
        private Label lblAfisare;
        private Label lblPunctaj;
        private Button btnStart;
        private Button btnStop;
    }
}