namespace ParkingSystem
{
    partial class frmZatvoriRacun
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
            this.btnIzlaz = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblRacunBroj = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblBarkod = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblVrijemeUlaska = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblVrijemIzlaska = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblSati = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblDana = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblNaplatiti = new System.Windows.Forms.Label();
            this.cbGubitakTiketa = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btnIzlaz
            // 
            this.btnIzlaz.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnIzlaz.Image = global::ParkingSystem.Properties.Resources.cancel;
            this.btnIzlaz.Location = new System.Drawing.Point(313, 315);
            this.btnIzlaz.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.btnIzlaz.Name = "btnIzlaz";
            this.btnIzlaz.Size = new System.Drawing.Size(123, 55);
            this.btnIzlaz.TabIndex = 0;
            this.btnIzlaz.Text = "Enter";
            this.btnIzlaz.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnIzlaz.UseVisualStyleBackColor = true;
            this.btnIzlaz.Click += new System.EventHandler(this.btnIzlaz_Click);
            this.btnIzlaz.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btnOK_KeyDown);
            // 
            // btnOK
            // 
            this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnOK.Image = global::ParkingSystem.Properties.Resources.accept;
            this.btnOK.Location = new System.Drawing.Point(14, 315);
            this.btnOK.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(123, 55);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "Space";
            this.btnOK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            this.btnOK.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btnOK_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Račun broj:";
            // 
            // lblRacunBroj
            // 
            this.lblRacunBroj.AutoSize = true;
            this.lblRacunBroj.Location = new System.Drawing.Point(204, 9);
            this.lblRacunBroj.Name = "lblRacunBroj";
            this.lblRacunBroj.Size = new System.Drawing.Size(77, 25);
            this.lblRacunBroj.TabIndex = 3;
            this.lblRacunBroj.Text = "33333";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Barkod:";
            // 
            // lblBarkod
            // 
            this.lblBarkod.AutoSize = true;
            this.lblBarkod.Location = new System.Drawing.Point(204, 43);
            this.lblBarkod.Name = "lblBarkod";
            this.lblBarkod.Size = new System.Drawing.Size(194, 25);
            this.lblBarkod.TabIndex = 5;
            this.lblBarkod.Text = "66666666666666";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 77);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(174, 25);
            this.label4.TabIndex = 6;
            this.label4.Text = "Vrijeme ulaska:";
            // 
            // lblVrijemeUlaska
            // 
            this.lblVrijemeUlaska.AutoSize = true;
            this.lblVrijemeUlaska.Location = new System.Drawing.Point(204, 77);
            this.lblVrijemeUlaska.Name = "lblVrijemeUlaska";
            this.lblVrijemeUlaska.Size = new System.Drawing.Size(196, 25);
            this.lblVrijemeUlaska.TabIndex = 7;
            this.lblVrijemeUlaska.Text = "02.02.2014 08.11";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 111);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(179, 25);
            this.label5.TabIndex = 8;
            this.label5.Text = "Vrijeme izlaska:";
            // 
            // lblVrijemIzlaska
            // 
            this.lblVrijemIzlaska.AutoSize = true;
            this.lblVrijemIzlaska.Location = new System.Drawing.Point(204, 111);
            this.lblVrijemIzlaska.Name = "lblVrijemIzlaska";
            this.lblVrijemIzlaska.Size = new System.Drawing.Size(196, 25);
            this.lblVrijemIzlaska.TabIndex = 9;
            this.lblVrijemIzlaska.Text = "03.03.2014 09.15";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 180);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(144, 25);
            this.label6.TabIndex = 10;
            this.label6.Text = "Ukupno sati:";
            // 
            // lblSati
            // 
            this.lblSati.AutoSize = true;
            this.lblSati.Location = new System.Drawing.Point(204, 180);
            this.lblSati.Name = "lblSati";
            this.lblSati.Size = new System.Drawing.Size(38, 25);
            this.lblSati.TabIndex = 11;
            this.lblSati.Text = "25";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 146);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(158, 25);
            this.label7.TabIndex = 12;
            this.label7.Text = "Ukupno dana:";
            // 
            // lblDana
            // 
            this.lblDana.AutoSize = true;
            this.lblDana.Location = new System.Drawing.Point(204, 146);
            this.lblDana.Name = "lblDana";
            this.lblDana.Size = new System.Drawing.Size(25, 25);
            this.lblDana.TabIndex = 13;
            this.lblDana.Text = "1";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label8.ForeColor = System.Drawing.Color.Blue;
            this.label8.Location = new System.Drawing.Point(11, 236);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(171, 31);
            this.label8.TabIndex = 14;
            this.label8.Text = "NAPLATITI:";
            // 
            // lblNaplatiti
            // 
            this.lblNaplatiti.AutoSize = true;
            this.lblNaplatiti.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblNaplatiti.ForeColor = System.Drawing.Color.Brown;
            this.lblNaplatiti.Location = new System.Drawing.Point(199, 218);
            this.lblNaplatiti.Name = "lblNaplatiti";
            this.lblNaplatiti.Size = new System.Drawing.Size(80, 55);
            this.lblNaplatiti.TabIndex = 15;
            this.lblNaplatiti.Text = "21";
            // 
            // cbGubitakTiketa
            // 
            this.cbGubitakTiketa.AutoSize = true;
            this.cbGubitakTiketa.Location = new System.Drawing.Point(17, 277);
            this.cbGubitakTiketa.Name = "cbGubitakTiketa";
            this.cbGubitakTiketa.Size = new System.Drawing.Size(285, 29);
            this.cbGubitakTiketa.TabIndex = 16;
            this.cbGubitakTiketa.Text = "Izgubljen tiket (autobus)";
            this.cbGubitakTiketa.UseVisualStyleBackColor = true;
            this.cbGubitakTiketa.CheckedChanged += new System.EventHandler(this.cbGubitakTiketa_CheckedChanged);
            this.cbGubitakTiketa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btnOK_KeyDown);
            // 
            // frmZatvoriRacun
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(442, 384);
            this.ControlBox = false;
            this.Controls.Add(this.cbGubitakTiketa);
            this.Controls.Add(this.lblNaplatiti);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblDana);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblSati);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblVrijemIzlaska);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblVrijemeUlaska);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblBarkod);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblRacunBroj);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnIzlaz);
            this.Controls.Add(this.btnOK);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "frmZatvoriRacun";
            this.Opacity = 0.95;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Zatvaranje računa";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frmZatvoriRacun_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btnOK_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnIzlaz;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblRacunBroj;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblBarkod;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblVrijemeUlaska;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblVrijemIzlaska;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblSati;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblDana;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblNaplatiti;
        private System.Windows.Forms.CheckBox cbGubitakTiketa;
    }
}