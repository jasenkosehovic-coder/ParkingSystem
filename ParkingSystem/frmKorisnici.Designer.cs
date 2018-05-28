namespace ParkingSystem
{
    partial class frmKorisnici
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKorisnici));
            this.dgvKorisnici = new System.Windows.Forms.DataGridView();
            this.btnIzmjeni = new System.Windows.Forms.Button();
            this.btnUnesi = new System.Windows.Forms.Button();
            this.btnNoviUnos = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbAdmin = new System.Windows.Forms.CheckBox();
            this.cbAktivan = new System.Windows.Forms.CheckBox();
            this.txtIme = new System.Windows.Forms.TextBox();
            this.txtPrezime = new System.Windows.Forms.TextBox();
            this.txtKorisnik = new System.Windows.Forms.TextBox();
            this.txtLozinka = new System.Windows.Forms.TextBox();
            this.lblID = new System.Windows.Forms.Label();
            this.lblStara = new System.Windows.Forms.Label();
            this.txtLozinkaStara = new System.Windows.Forms.TextBox();
            this.lblNova = new System.Windows.Forms.Label();
            this.txtLozinkaNova = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorisnici)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvKorisnici
            // 
            this.dgvKorisnici.AllowUserToAddRows = false;
            this.dgvKorisnici.AllowUserToDeleteRows = false;
            this.dgvKorisnici.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKorisnici.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvKorisnici.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvKorisnici.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKorisnici.Location = new System.Drawing.Point(12, 150);
            this.dgvKorisnici.MultiSelect = false;
            this.dgvKorisnici.Name = "dgvKorisnici";
            this.dgvKorisnici.ReadOnly = true;
            this.dgvKorisnici.RowHeadersVisible = false;
            this.dgvKorisnici.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgvKorisnici.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKorisnici.ShowCellErrors = false;
            this.dgvKorisnici.ShowCellToolTips = false;
            this.dgvKorisnici.ShowEditingIcon = false;
            this.dgvKorisnici.ShowRowErrors = false;
            this.dgvKorisnici.Size = new System.Drawing.Size(746, 384);
            this.dgvKorisnici.TabIndex = 0;
            this.dgvKorisnici.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvKorisnici_CellMouseDoubleClick);
            // 
            // btnIzmjeni
            // 
            this.btnIzmjeni.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIzmjeni.Image = global::ParkingSystem.Properties.Resources.Change_x_24x24;
            this.btnIzmjeni.Location = new System.Drawing.Point(669, 101);
            this.btnIzmjeni.Name = "btnIzmjeni";
            this.btnIzmjeni.Size = new System.Drawing.Size(89, 40);
            this.btnIzmjeni.TabIndex = 2;
            this.btnIzmjeni.Text = "Izmjeni";
            this.btnIzmjeni.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnIzmjeni.UseVisualStyleBackColor = true;
            this.btnIzmjeni.Click += new System.EventHandler(this.btnIzmjeni_Click);
            // 
            // btnUnesi
            // 
            this.btnUnesi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUnesi.Enabled = false;
            this.btnUnesi.Image = global::ParkingSystem.Properties.Resources.additional_money_24x24;
            this.btnUnesi.Location = new System.Drawing.Point(669, 55);
            this.btnUnesi.Name = "btnUnesi";
            this.btnUnesi.Size = new System.Drawing.Size(89, 40);
            this.btnUnesi.TabIndex = 3;
            this.btnUnesi.Text = "Unesi";
            this.btnUnesi.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnUnesi.UseVisualStyleBackColor = true;
            this.btnUnesi.Click += new System.EventHandler(this.btnUnesi_Click);
            // 
            // btnNoviUnos
            // 
            this.btnNoviUnos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNoviUnos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnNoviUnos.Image = global::ParkingSystem.Properties.Resources.Add_24x24;
            this.btnNoviUnos.Location = new System.Drawing.Point(669, 9);
            this.btnNoviUnos.Name = "btnNoviUnos";
            this.btnNoviUnos.Size = new System.Drawing.Size(89, 40);
            this.btnNoviUnos.TabIndex = 1;
            this.btnNoviUnos.Text = "Novi";
            this.btnNoviUnos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNoviUnos.UseVisualStyleBackColor = true;
            this.btnNoviUnos.Click += new System.EventHandler(this.btnNoviUnos_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Ime:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Prezime:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Korisnik:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Lozinka:";
            // 
            // cbAdmin
            // 
            this.cbAdmin.AutoSize = true;
            this.cbAdmin.Location = new System.Drawing.Point(207, 11);
            this.cbAdmin.Name = "cbAdmin";
            this.cbAdmin.Size = new System.Drawing.Size(70, 20);
            this.cbAdmin.TabIndex = 12;
            this.cbAdmin.Text = "Admin";
            this.cbAdmin.UseVisualStyleBackColor = true;
            // 
            // cbAktivan
            // 
            this.cbAktivan.AutoSize = true;
            this.cbAktivan.Location = new System.Drawing.Point(207, 41);
            this.cbAktivan.Name = "cbAktivan";
            this.cbAktivan.Size = new System.Drawing.Size(78, 20);
            this.cbAktivan.TabIndex = 13;
            this.cbAktivan.Text = "Aktivan";
            this.cbAktivan.UseVisualStyleBackColor = true;
            // 
            // txtIme
            // 
            this.txtIme.Location = new System.Drawing.Point(84, 9);
            this.txtIme.MaxLength = 20;
            this.txtIme.Name = "txtIme";
            this.txtIme.Size = new System.Drawing.Size(100, 22);
            this.txtIme.TabIndex = 14;
            // 
            // txtPrezime
            // 
            this.txtPrezime.Location = new System.Drawing.Point(86, 42);
            this.txtPrezime.MaxLength = 20;
            this.txtPrezime.Name = "txtPrezime";
            this.txtPrezime.Size = new System.Drawing.Size(100, 22);
            this.txtPrezime.TabIndex = 15;
            // 
            // txtKorisnik
            // 
            this.txtKorisnik.Location = new System.Drawing.Point(85, 79);
            this.txtKorisnik.MaxLength = 10;
            this.txtKorisnik.Name = "txtKorisnik";
            this.txtKorisnik.Size = new System.Drawing.Size(100, 22);
            this.txtKorisnik.TabIndex = 16;
            // 
            // txtLozinka
            // 
            this.txtLozinka.Location = new System.Drawing.Point(86, 110);
            this.txtLozinka.MaxLength = 10;
            this.txtLozinka.Name = "txtLozinka";
            this.txtLozinka.Size = new System.Drawing.Size(100, 22);
            this.txtLozinka.TabIndex = 17;
            this.txtLozinka.UseSystemPasswordChar = true;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(204, 82);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(23, 16);
            this.lblID.TabIndex = 18;
            this.lblID.Text = "ID";
            this.lblID.Visible = false;
            // 
            // lblStara
            // 
            this.lblStara.AutoSize = true;
            this.lblStara.Location = new System.Drawing.Point(204, 113);
            this.lblStara.Name = "lblStara";
            this.lblStara.Size = new System.Drawing.Size(49, 16);
            this.lblStara.TabIndex = 19;
            this.lblStara.Text = "Stara:";
            this.lblStara.Visible = false;
            // 
            // txtLozinkaStara
            // 
            this.txtLozinkaStara.Location = new System.Drawing.Point(259, 110);
            this.txtLozinkaStara.MaxLength = 10;
            this.txtLozinkaStara.Name = "txtLozinkaStara";
            this.txtLozinkaStara.Size = new System.Drawing.Size(100, 22);
            this.txtLozinkaStara.TabIndex = 20;
            this.txtLozinkaStara.UseSystemPasswordChar = true;
            this.txtLozinkaStara.Visible = false;
            // 
            // lblNova
            // 
            this.lblNova.AutoSize = true;
            this.lblNova.Location = new System.Drawing.Point(365, 113);
            this.lblNova.Name = "lblNova";
            this.lblNova.Size = new System.Drawing.Size(49, 16);
            this.lblNova.TabIndex = 21;
            this.lblNova.Text = "Nova:";
            this.lblNova.Visible = false;
            // 
            // txtLozinkaNova
            // 
            this.txtLozinkaNova.Location = new System.Drawing.Point(420, 110);
            this.txtLozinkaNova.MaxLength = 10;
            this.txtLozinkaNova.Name = "txtLozinkaNova";
            this.txtLozinkaNova.Size = new System.Drawing.Size(100, 22);
            this.txtLozinkaNova.TabIndex = 22;
            this.txtLozinkaNova.UseSystemPasswordChar = true;
            this.txtLozinkaNova.Visible = false;
            this.txtLozinkaNova.Enter += new System.EventHandler(this.txtLozinkaNova_Enter);
            // 
            // frmKorisnici
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(770, 546);
            this.Controls.Add(this.txtLozinkaNova);
            this.Controls.Add(this.lblNova);
            this.Controls.Add(this.txtLozinkaStara);
            this.Controls.Add(this.lblStara);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.txtLozinka);
            this.Controls.Add(this.txtKorisnik);
            this.Controls.Add(this.txtPrezime);
            this.Controls.Add(this.txtIme);
            this.Controls.Add(this.cbAktivan);
            this.Controls.Add(this.cbAdmin);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnUnesi);
            this.Controls.Add(this.btnIzmjeni);
            this.Controls.Add(this.btnNoviUnos);
            this.Controls.Add(this.dgvKorisnici);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ForeColor = System.Drawing.Color.Navy;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmKorisnici";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Korisnici";
            this.Load += new System.EventHandler(this.frmKorisnici_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorisnici)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvKorisnici;
        private System.Windows.Forms.Button btnNoviUnos;
        private System.Windows.Forms.Button btnIzmjeni;
        private System.Windows.Forms.Button btnUnesi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox cbAdmin;
        private System.Windows.Forms.CheckBox cbAktivan;
        private System.Windows.Forms.TextBox txtIme;
        private System.Windows.Forms.TextBox txtPrezime;
        private System.Windows.Forms.TextBox txtKorisnik;
        private System.Windows.Forms.TextBox txtLozinka;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblStara;
        private System.Windows.Forms.TextBox txtLozinkaStara;
        private System.Windows.Forms.Label lblNova;
        private System.Windows.Forms.TextBox txtLozinkaNova;
    }
}