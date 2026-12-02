namespace JocEducativ
{
    partial class Autentificare
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblEmail = new Label();
            lblParola = new Label();
            txtEmail = new TextBox();
            txtParola = new TextBox();
            btnLogare = new Button();
            lblTitlu = new Label();
            SuspendLayout();
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(47, 98);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email";
            // 
            // lblParola
            // 
            lblParola.AutoSize = true;
            lblParola.Location = new Point(47, 152);
            lblParola.Name = "lblParola";
            lblParola.Size = new Size(40, 15);
            lblParola.TabIndex = 1;
            lblParola.Text = "Parola";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(139, 90);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 2;
            // 
            // txtParola
            // 
            txtParola.Location = new Point(139, 149);
            txtParola.Name = "txtParola";
            txtParola.PasswordChar = '*';
            txtParola.Size = new Size(100, 23);
            txtParola.TabIndex = 3;
            // 
            // btnLogare
            // 
            btnLogare.Location = new Point(101, 194);
            btnLogare.Name = "btnLogare";
            btnLogare.Size = new Size(75, 23);
            btnLogare.TabIndex = 4;
            btnLogare.Text = "Logare";
            btnLogare.UseVisualStyleBackColor = true;
            // 
            // lblTitlu
            // 
            lblTitlu.AutoSize = true;
            lblTitlu.Location = new Point(89, 30);
            lblTitlu.Name = "lblTitlu";
            lblTitlu.Size = new Size(110, 15);
            lblTitlu.TabIndex = 5;
            lblTitlu.Text = "Conectare utilizator";
            // 
            // Autentificare
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 311);
            Controls.Add(lblTitlu);
            Controls.Add(btnLogare);
            Controls.Add(txtParola);
            Controls.Add(txtEmail);
            Controls.Add(lblParola);
            Controls.Add(lblEmail);
            Name = "Autentificare";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Autentificare_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmail;
        private Label lblParola;
        private TextBox txtEmail;
        private TextBox txtParola;
        private Button btnLogare;
        private Label lblTitlu;
    }
}
