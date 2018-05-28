namespace ParkingSystem
{
    partial class frmKartice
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
            this.txtAddBarkod = new System.Windows.Forms.TextBox();
            this.dtpVaziDo = new System.Windows.Forms.DateTimePicker();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnIzlaz = new System.Windows.Forms.Button();
            this.lblBarkod = new System.Windows.Forms.Label();
            this.lblVaziDo = new System.Windows.Forms.Label();
            this.lblTablica = new System.Windows.Forms.Label();
            this.txtTablice = new System.Windows.Forms.TextBox();
            this.rbDoDatuma = new System.Windows.Forms.RadioButton();
            this.rbDana = new System.Windows.Forms.RadioButton();
            this.txtDana = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtAddBarkod
            // 
            this.txtAddBarkod.Location = new System.Drawing.Point(16, 32);
            this.txtAddBarkod.MaxLength = 14;
            this.txtAddBarkod.Name = "txtAddBarkod";
            this.txtAddBarkod.Size = new System.Drawing.Size(190, 26);
            this.txtAddBarkod.TabIndex = 0;
            // 
            // dtpVaziDo
            // 
            this.dtpVaziDo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpVaziDo.Location = new System.Drawing.Point(26, 125);
            this.dtpVaziDo.Name = "dtpVaziDo";
            this.dtpVaziDo.Size = new System.Drawing.Size(117, 26);
            this.dtpVaziDo.TabIndex = 1;
            this.dtpVaziDo.Enter += new System.EventHandler(this.dtpVaziDo_Enter);
            // 
            // btnOk
            // 
            this.btnOk.Image = global::ParkingSystem.Properties.Resources.accept;
            this.btnOk.Location = new System.Drawing.Point(12, 234);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(94, 47);
            this.btnOk.TabIndex = 2;
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnIzlaz
            // 
            this.btnIzlaz.Image = global::ParkingSystem.Properties.Resources.cancel;
            this.btnIzlaz.Location = new System.Drawing.Point(142, 234);
            this.btnIzlaz.Name = "btnIzlaz";
            this.btnIzlaz.Size = new System.Drawing.Size(94, 47);
            this.btnIzlaz.TabIndex = 3;
            this.btnIzlaz.UseVisualStyleBackColor = true;
            this.btnIzlaz.Click += new System.EventHandler(this.btnIzlaz_Click);
            // 
            // lblBarkod
            // 
            this.lblBarkod.AutoSize = true;
            this.lblBarkod.Location = new System.Drawing.Point(12, 9);
            this.lblBarkod.Name = "lblBarkod";
            this.lblBarkod.Size = new System.Drawing.Size(226, 20);
            this.lblBarkod.TabIndex = 4;
            this.lblBarkod.Text = "Upisati novi barkod kartice:";
            // 
            // lblVaziDo
            // 
            this.lblVaziDo.AutoSize = true;
            this.lblVaziDo.Location = new System.Drawing.Point(12, 72);
            this.lblVaziDo.Name = "lblVaziDo";
            this.lblVaziDo.Size = new System.Drawing.Size(106, 20);
            this.lblVaziDo.TabIndex = 5;
            this.lblVaziDo.Text = "Kartica važi:";
            // 
            // lblTablica
            // 
            this.lblTablica.AutoSize = true;
            this.lblTablica.Location = new System.Drawing.Point(12, 164);
            this.lblTablica.Name = "lblTablica";
            this.lblTablica.Size = new System.Drawing.Size(71, 20);
            this.lblTablica.TabIndex = 6;
            this.lblTablica.Text = "Tablica:";
            // 
            // txtTablice
            // 
            this.txtTablice.Location = new System.Drawing.Point(16, 187);
            this.txtTablice.MaxLength = 20;
            this.txtTablice.Name = "txtTablice";
            this.txtTablice.Size = new System.Drawing.Size(130, 26);
            this.txtTablice.TabIndex = 7;
            // 
            // rbDoDatuma
            // 
            this.rbDoDatuma.AutoSize = true;
            this.rbDoDatuma.Location = new System.Drawing.Point(26, 95);
            this.rbDoDatuma.Name = "rbDoDatuma";
            this.rbDoDatuma.Size = new System.Drawing.Size(115, 24);
            this.rbDoDatuma.TabIndex = 8;
            this.rbDoDatuma.Text = "Do datuma";
            this.rbDoDatuma.UseVisualStyleBackColor = true;
            this.rbDoDatuma.CheckedChanged += new System.EventHandler(this.rbDoDatuma_CheckedChanged);
            // 
            // rbDana
            // 
            this.rbDana.AutoSize = true;
            this.rbDana.Checked = true;
            this.rbDana.Location = new System.Drawing.Point(147, 95);
            this.rbDana.Name = "rbDana";
            this.rbDana.Size = new System.Drawing.Size(70, 24);
            this.rbDana.TabIndex = 9;
            this.rbDana.TabStop = true;
            this.rbDana.Text = "Dana";
            this.rbDana.UseVisualStyleBackColor = true;
            this.rbDana.CheckedChanged += new System.EventHandler(this.rbDoDatuma_CheckedChanged);
            // 
            // txtDana
            // 
            this.txtDana.Location = new System.Drawing.Point(149, 125);
            this.txtDana.MaxLength = 999;
            this.txtDana.Name = "txtDana";
            this.txtDana.Size = new System.Drawing.Size(68, 26);
            this.txtDana.TabIndex = 10;
            this.txtDana.Enter += new System.EventHandler(this.txtDana_Enter);
            // 
            // frmKartice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(248, 293);
            this.Controls.Add(this.txtDana);
            this.Controls.Add(this.rbDana);
            this.Controls.Add(this.rbDoDatuma);
            this.Controls.Add(this.txtTablice);
            this.Controls.Add(this.lblTablica);
            this.Controls.Add(this.lblVaziDo);
            this.Controls.Add(this.lblBarkod);
            this.Controls.Add(this.btnIzlaz);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.dtpVaziDo);
            this.Controls.Add(this.txtAddBarkod);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ForeColor = System.Drawing.Color.Navy;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmKartice";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kartice";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frmKartice_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtAddBarkod;
        private System.Windows.Forms.DateTimePicker dtpVaziDo;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnIzlaz;
        private System.Windows.Forms.Label lblBarkod;
        private System.Windows.Forms.Label lblVaziDo;
        private System.Windows.Forms.Label lblTablica;
        private System.Windows.Forms.TextBox txtTablice;
        private System.Windows.Forms.RadioButton rbDoDatuma;
        private System.Windows.Forms.RadioButton rbDana;
        private System.Windows.Forms.TextBox txtDana;
    }
}