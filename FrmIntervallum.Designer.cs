namespace WFA25092201
{
    partial class FrmIntervallum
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
            txtAlsoHatar = new TextBox();
            lblUI01 = new Label();
            btnMegallapit = new Button();
            lblSzoveg = new Label();
            txtFelsoHatar = new TextBox();
            lblUI02 = new Label();
            txtMegadottSzam = new TextBox();
            lblUI03 = new Label();
            SuspendLayout();
            // 
            // txtAlsoHatar
            // 
            txtAlsoHatar.Location = new Point(12, 31);
            txtAlsoHatar.Name = "txtAlsoHatar";
            txtAlsoHatar.Size = new Size(100, 32);
            txtAlsoHatar.TabIndex = 1;
            // 
            // lblUI01
            // 
            lblUI01.AutoSize = true;
            lblUI01.Font = new Font("Segoe UI", 10F);
            lblUI01.Location = new Point(12, 9);
            lblUI01.Name = "lblUI01";
            lblUI01.Size = new Size(74, 19);
            lblUI01.TabIndex = 1;
            lblUI01.Text = "Alsó határ:";
            // 
            // btnMegallapit
            // 
            btnMegallapit.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnMegallapit.Location = new Point(169, 81);
            btnMegallapit.Name = "btnMegallapit";
            btnMegallapit.Size = new Size(163, 54);
            btnMegallapit.TabIndex = 4;
            btnMegallapit.Text = "megállapít";
            btnMegallapit.UseVisualStyleBackColor = true;
            // 
            // lblSzoveg
            // 
            lblSzoveg.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSzoveg.Location = new Point(12, 138);
            lblSzoveg.Name = "lblSzoveg";
            lblSzoveg.Size = new Size(320, 54);
            lblSzoveg.TabIndex = 3;
            lblSzoveg.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtFelsoHatar
            // 
            txtFelsoHatar.Location = new Point(232, 31);
            txtFelsoHatar.Name = "txtFelsoHatar";
            txtFelsoHatar.Size = new Size(100, 32);
            txtFelsoHatar.TabIndex = 2;
            // 
            // lblUI02
            // 
            lblUI02.AutoSize = true;
            lblUI02.Font = new Font("Segoe UI", 10F);
            lblUI02.Location = new Point(232, 9);
            lblUI02.Name = "lblUI02";
            lblUI02.Size = new Size(79, 19);
            lblUI02.TabIndex = 1;
            lblUI02.Text = "Felső határ:";
            // 
            // txtMegadottSzam
            // 
            txtMegadottSzam.Location = new Point(12, 103);
            txtMegadottSzam.Name = "txtMegadottSzam";
            txtMegadottSzam.Size = new Size(100, 32);
            txtMegadottSzam.TabIndex = 3;
            // 
            // lblUI03
            // 
            lblUI03.AutoSize = true;
            lblUI03.Font = new Font("Segoe UI", 10F);
            lblUI03.Location = new Point(12, 81);
            lblUI03.Name = "lblUI03";
            lblUI03.Size = new Size(108, 19);
            lblUI03.TabIndex = 1;
            lblUI03.Text = "Megadott szám:";
            // 
            // FrmIntervallum
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 201);
            Controls.Add(lblSzoveg);
            Controls.Add(btnMegallapit);
            Controls.Add(lblUI02);
            Controls.Add(lblUI03);
            Controls.Add(lblUI01);
            Controls.Add(txtFelsoHatar);
            Controls.Add(txtMegadottSzam);
            Controls.Add(txtAlsoHatar);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            MaximizeBox = false;
            MaximumSize = new Size(360, 240);
            MinimumSize = new Size(360, 240);
            Name = "FrmIntervallum";
            Text = "Intervallum";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAlsoHatar;
        private Label lblUI01;
        private Button btnMegallapit;
        private Label lblSzoveg;
        private TextBox txtFelsoHatar;
        private Label lblUI02;
        private TextBox txtMegadottSzam;
        private Label lblUI03;
    }
}
