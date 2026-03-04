namespace Despertador
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            lblRelogio = new Label();
            tmrRelogio = new System.Windows.Forms.Timer(components);
            mskDespertar = new MaskedTextBox();
            chkDespertar = new CheckBox();
            SuspendLayout();
            // 
            // lblRelogio
            // 
            lblRelogio.BackColor = Color.FromArgb(0, 192, 192);
            lblRelogio.Dock = DockStyle.Top;
            lblRelogio.Font = new Font("Digital Display", 60F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRelogio.ForeColor = Color.White;
            lblRelogio.Location = new Point(0, 0);
            lblRelogio.Name = "lblRelogio";
            lblRelogio.Size = new Size(527, 242);
            lblRelogio.TabIndex = 0;
            lblRelogio.Text = "00:00:00";
            lblRelogio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tmrRelogio
            // 
            tmrRelogio.Enabled = true;
            tmrRelogio.Interval = 1000;
            tmrRelogio.Tick += tmrRelogio_Tick;
            // 
            // mskDespertar
            // 
            mskDespertar.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mskDespertar.Location = new Point(90, 320);
            mskDespertar.Mask = "00:00:00";
            mskDespertar.Name = "mskDespertar";
            mskDespertar.Size = new Size(318, 103);
            mskDespertar.TabIndex = 1;
            mskDespertar.TextAlign = HorizontalAlignment.Center;
            // 
            // chkDespertar
            // 
            chkDespertar.AutoSize = true;
            chkDespertar.Location = new Point(287, 429);
            chkDespertar.Name = "chkDespertar";
            chkDespertar.Size = new Size(127, 29);
            chkDespertar.TabIndex = 2;
            chkDespertar.Text = "Desativado";
            chkDespertar.UseVisualStyleBackColor = true;
            chkDespertar.CheckedChanged += chkDespertar_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(527, 644);
            Controls.Add(chkDespertar);
            Controls.Add(mskDespertar);
            Controls.Add(lblRelogio);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Despertador 1sem2026";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRelogio;
        private System.Windows.Forms.Timer tmrRelogio;
        private MaskedTextBox mskDespertar;
        private CheckBox chkDespertar;
    }
}
