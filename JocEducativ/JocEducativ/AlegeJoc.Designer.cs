namespace JocEducativ
{
    partial class AlegeJoc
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
            dgvGhiceste = new DataGridView();
            dgvSarpe = new DataGridView();
            lblUtilizator = new Label();
            lblGhiceste = new Label();
            lblSarpe = new Label();
            btnGhiceste = new Button();
            btnSarpe = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGhiceste).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSarpe).BeginInit();
            SuspendLayout();
            // 
            // dgvGhiceste
            // 
            dgvGhiceste.AllowUserToAddRows = false;
            dgvGhiceste.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGhiceste.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGhiceste.Location = new Point(65, 175);
            dgvGhiceste.Name = "dgvGhiceste";
            dgvGhiceste.ReadOnly = true;
            dgvGhiceste.RowHeadersVisible = false;
            dgvGhiceste.Size = new Size(294, 150);
            dgvGhiceste.TabIndex = 0;
            // 
            // dgvSarpe
            // 
            dgvSarpe.AllowUserToAddRows = false;
            dgvSarpe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSarpe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSarpe.Location = new Point(412, 175);
            dgvSarpe.Name = "dgvSarpe";
            dgvSarpe.ReadOnly = true;
            dgvSarpe.RowHeadersVisible = false;
            dgvSarpe.Size = new Size(277, 150);
            dgvSarpe.TabIndex = 1;
            // 
            // lblUtilizator
            // 
            lblUtilizator.AutoSize = true;
            lblUtilizator.Location = new Point(65, 55);
            lblUtilizator.Name = "lblUtilizator";
            lblUtilizator.Size = new Size(78, 15);
            lblUtilizator.TabIndex = 2;
            lblUtilizator.Text = "Bine ati venit!";
            // 
            // lblGhiceste
            // 
            lblGhiceste.AutoSize = true;
            lblGhiceste.Location = new Point(149, 145);
            lblGhiceste.Name = "lblGhiceste";
            lblGhiceste.Size = new Size(99, 15);
            lblGhiceste.TabIndex = 3;
            lblGhiceste.Text = "Top scor Ghiceste";
            // 
            // lblSarpe
            // 
            lblSarpe.AutoSize = true;
            lblSarpe.Location = new Point(491, 145);
            lblSarpe.Name = "lblSarpe";
            lblSarpe.Size = new Size(128, 15);
            lblSarpe.TabIndex = 4;
            lblSarpe.Text = "Top scor ȘarpeEducativ";
            // 
            // btnGhiceste
            // 
            btnGhiceste.Location = new Point(159, 371);
            btnGhiceste.Name = "btnGhiceste";
            btnGhiceste.Size = new Size(75, 23);
            btnGhiceste.TabIndex = 5;
            btnGhiceste.Text = "ghiceste";
            btnGhiceste.UseVisualStyleBackColor = true;
            btnGhiceste.Click += btnGhiceste_Click;
            // 
            // btnSarpe
            // 
            btnSarpe.Location = new Point(524, 371);
            btnSarpe.Name = "btnSarpe";
            btnSarpe.Size = new Size(75, 23);
            btnSarpe.TabIndex = 6;
            btnSarpe.Text = "ȘarpeEducativ";
            btnSarpe.UseVisualStyleBackColor = true;
            btnSarpe.Click += btnSarpe_Click;
            // 
            // AlegeJoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(btnSarpe);
            Controls.Add(btnGhiceste);
            Controls.Add(lblSarpe);
            Controls.Add(lblGhiceste);
            Controls.Add(lblUtilizator);
            Controls.Add(dgvSarpe);
            Controls.Add(dgvGhiceste);
            Name = "AlegeJoc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AlegeJoc";
            Load += AlegeJoc_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGhiceste).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSarpe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvGhiceste;
        private DataGridView dgvSarpe;
        private Label lblUtilizator;
        private Label lblGhiceste;
        private Label lblSarpe;
        private Button btnGhiceste;
        private Button btnSarpe;
    }
}