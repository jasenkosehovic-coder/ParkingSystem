namespace ParkingSystem
{
    partial class Main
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvRacuni = new System.Windows.Forms.DataGridView();
            this.toolStripMenu = new System.Windows.Forms.ToolStrip();
            this.tsbtnExit = new System.Windows.Forms.ToolStripButton();
            this.tsbtnAdmin = new System.Windows.Forms.ToolStripDropDownButton();
            this.korisniciToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.konfiguracijaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dodajKarticuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.brišiKarticuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.autoCijenaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.autobusCijenaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnBlagajna = new System.Windows.Forms.ToolStripDropDownButton();
            this.prometToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.prometA4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zaključenjeDanaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnIzvjestaj = new System.Windows.Forms.ToolStripDropDownButton();
            this.računiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pregledOtvaranjaRampeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.evidencijaRadaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mjesečneKarticeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.karticeVažeDanaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnFiskalni = new System.Windows.Forms.ToolStripDropDownButton();
            this.infoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.statusToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.resetToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.nefiskalniToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.dnevniIzvještajZToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.presijekStanjaXToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.periodičniIzvještajToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.uplataDepozitaToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.duplikatToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.statusPOSPrinteraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnInfo = new System.Windows.Forms.ToolStripButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtpDo = new System.Windows.Forms.DateTimePicker();
            this.dtpOd = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.btnFilter = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnTraziRacun = new System.Windows.Forms.Button();
            this.rbBarkod = new System.Windows.Forms.RadioButton();
            this.rbFiskalniBroj = new System.Windows.Forms.RadioButton();
            this.rbRacunBroj = new System.Windows.Forms.RadioButton();
            this.txtBrojRac = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtZatvoriRacun = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnPOSracun = new System.Windows.Forms.Button();
            this.btnKomentar = new System.Windows.Forms.Button();
            this.btnStorno = new System.Windows.Forms.Button();
            this.btnFiskaliziraj = new System.Windows.Forms.Button();
            this.btnNoviRacun = new System.Windows.Forms.Button();
            this.lblBrojKartica = new System.Windows.Forms.Label();
            this.lblBrojTiketa = new System.Windows.Forms.Label();
            this.lblBrojDnevnih = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblUkupno = new System.Windows.Forms.Label();
            this.lblGodina = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblIznos = new System.Windows.Forms.Label();
            this.lblKorisnik = new System.Windows.Forms.Label();
            this.lblIznosKorisnik = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRacuni)).BeginInit();
            this.toolStripMenu.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvRacuni
            // 
            this.dgvRacuni.AllowUserToAddRows = false;
            this.dgvRacuni.AllowUserToDeleteRows = false;
            this.dgvRacuni.AllowUserToResizeRows = false;
            this.dgvRacuni.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRacuni.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvRacuni.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvRacuni.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.MenuHighlight;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Blue;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRacuni.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRacuni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRacuni.Location = new System.Drawing.Point(12, 147);
            this.dgvRacuni.Name = "dgvRacuni";
            this.dgvRacuni.ReadOnly = true;
            this.dgvRacuni.RowHeadersVisible = false;
            this.dgvRacuni.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgvRacuni.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRacuni.Size = new System.Drawing.Size(982, 187);
            this.dgvRacuni.TabIndex = 1;
            this.dgvRacuni.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRacun_KeyDown);
            // 
            // toolStripMenu
            // 
            this.toolStripMenu.BackColor = System.Drawing.SystemColors.ControlLight;
            this.toolStripMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.toolStripMenu.ImageScalingSize = new System.Drawing.Size(42, 42);
            this.toolStripMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnExit,
            this.tsbtnAdmin,
            this.tsbtnBlagajna,
            this.tsbtnIzvjestaj,
            this.tsbtnFiskalni,
            this.tsbtnInfo});
            this.toolStripMenu.Location = new System.Drawing.Point(0, 0);
            this.toolStripMenu.Name = "toolStripMenu";
            this.toolStripMenu.Size = new System.Drawing.Size(1006, 49);
            this.toolStripMenu.Stretch = true;
            this.toolStripMenu.TabIndex = 2;
            this.toolStripMenu.Text = "toolStrip1";
            this.toolStripMenu.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // tsbtnExit
            // 
            this.tsbtnExit.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbtnExit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnExit.Image = global::ParkingSystem.Properties.Resources.exit_2;
            this.tsbtnExit.ImageTransparentColor = System.Drawing.Color.MidnightBlue;
            this.tsbtnExit.Name = "tsbtnExit";
            this.tsbtnExit.Size = new System.Drawing.Size(46, 46);
            this.tsbtnExit.Text = "IZLAZ";
            this.tsbtnExit.Click += new System.EventHandler(this.tsbtnExit_Click);
            // 
            // tsbtnAdmin
            // 
            this.tsbtnAdmin.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.korisniciToolStripMenuItem,
            this.konfiguracijaToolStripMenuItem,
            this.dodajKarticuToolStripMenuItem,
            this.brišiKarticuToolStripMenuItem,
            this.autoCijenaToolStripMenuItem,
            this.autobusCijenaToolStripMenuItem});
            this.tsbtnAdmin.Image = global::ParkingSystem.Properties.Resources._1;
            this.tsbtnAdmin.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAdmin.Name = "tsbtnAdmin";
            this.tsbtnAdmin.Size = new System.Drawing.Size(55, 46);
            this.tsbtnAdmin.Text = "Administracija";
            // 
            // korisniciToolStripMenuItem
            // 
            this.korisniciToolStripMenuItem.Name = "korisniciToolStripMenuItem";
            this.korisniciToolStripMenuItem.Size = new System.Drawing.Size(176, 24);
            this.korisniciToolStripMenuItem.Text = "Korisnici";
            this.korisniciToolStripMenuItem.Click += new System.EventHandler(this.korisniciToolStripMenuItem_Click);
            // 
            // konfiguracijaToolStripMenuItem
            // 
            this.konfiguracijaToolStripMenuItem.Name = "konfiguracijaToolStripMenuItem";
            this.konfiguracijaToolStripMenuItem.Size = new System.Drawing.Size(176, 24);
            this.konfiguracijaToolStripMenuItem.Text = "Konfiguracija";
            this.konfiguracijaToolStripMenuItem.Click += new System.EventHandler(this.konfiguracijaToolStripMenuItem_Click);
            // 
            // dodajKarticuToolStripMenuItem
            // 
            this.dodajKarticuToolStripMenuItem.Name = "dodajKarticuToolStripMenuItem";
            this.dodajKarticuToolStripMenuItem.Size = new System.Drawing.Size(176, 24);
            this.dodajKarticuToolStripMenuItem.Text = "Dodaj karticu";
            this.dodajKarticuToolStripMenuItem.Click += new System.EventHandler(this.dodajKarticuToolStripMenuItem_Click);
            // 
            // brišiKarticuToolStripMenuItem
            // 
            this.brišiKarticuToolStripMenuItem.Name = "brišiKarticuToolStripMenuItem";
            this.brišiKarticuToolStripMenuItem.Size = new System.Drawing.Size(176, 24);
            this.brišiKarticuToolStripMenuItem.Text = "Briši karticu";
            this.brišiKarticuToolStripMenuItem.Click += new System.EventHandler(this.brišiKarticuToolStripMenuItem_Click);
            // 
            // autoCijenaToolStripMenuItem
            // 
            this.autoCijenaToolStripMenuItem.Name = "autoCijenaToolStripMenuItem";
            this.autoCijenaToolStripMenuItem.Size = new System.Drawing.Size(176, 24);
            this.autoCijenaToolStripMenuItem.Text = "Auto cijena";
            this.autoCijenaToolStripMenuItem.Click += new System.EventHandler(this.autoCijenaToolStripMenuItem_Click);
            // 
            // autobusCijenaToolStripMenuItem
            // 
            this.autobusCijenaToolStripMenuItem.Name = "autobusCijenaToolStripMenuItem";
            this.autobusCijenaToolStripMenuItem.Size = new System.Drawing.Size(176, 24);
            this.autobusCijenaToolStripMenuItem.Text = "Autobus cijena";
            this.autobusCijenaToolStripMenuItem.Click += new System.EventHandler(this.autobusCijenaToolStripMenuItem_Click);
            // 
            // tsbtnBlagajna
            // 
            this.tsbtnBlagajna.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnBlagajna.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.prometToolStripMenuItem1,
            this.prometA4ToolStripMenuItem,
            this.zaključenjeDanaToolStripMenuItem});
            this.tsbtnBlagajna.Image = global::ParkingSystem.Properties.Resources.racun;
            this.tsbtnBlagajna.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnBlagajna.Name = "tsbtnBlagajna";
            this.tsbtnBlagajna.Size = new System.Drawing.Size(55, 46);
            this.tsbtnBlagajna.Text = "Blagajna";
            // 
            // prometToolStripMenuItem1
            // 
            this.prometToolStripMenuItem1.Name = "prometToolStripMenuItem1";
            this.prometToolStripMenuItem1.Size = new System.Drawing.Size(153, 24);
            this.prometToolStripMenuItem1.Text = "Promet";
            this.prometToolStripMenuItem1.Click += new System.EventHandler(this.prometToolStripMenuItem1_Click);
            // 
            // prometA4ToolStripMenuItem
            // 
            this.prometA4ToolStripMenuItem.Name = "prometA4ToolStripMenuItem";
            this.prometA4ToolStripMenuItem.Size = new System.Drawing.Size(153, 24);
            this.prometA4ToolStripMenuItem.Text = "Promet A4";
            this.prometA4ToolStripMenuItem.Click += new System.EventHandler(this.prometA4ToolStripMenuItem_Click);
            // 
            // zaključenjeDanaToolStripMenuItem
            // 
            this.zaključenjeDanaToolStripMenuItem.Name = "zaključenjeDanaToolStripMenuItem";
            this.zaključenjeDanaToolStripMenuItem.Size = new System.Drawing.Size(153, 24);
            this.zaključenjeDanaToolStripMenuItem.Text = "Zaključenje";
            this.zaključenjeDanaToolStripMenuItem.Click += new System.EventHandler(this.zaključenjeDanaToolStripMenuItem_Click);
            // 
            // tsbtnIzvjestaj
            // 
            this.tsbtnIzvjestaj.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnIzvjestaj.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.računiToolStripMenuItem,
            this.pregledOtvaranjaRampeToolStripMenuItem,
            this.evidencijaRadaToolStripMenuItem,
            this.mjesečneKarticeToolStripMenuItem,
            this.karticeVažeDanaToolStripMenuItem});
            this.tsbtnIzvjestaj.Image = global::ParkingSystem.Properties.Resources.dokumenti;
            this.tsbtnIzvjestaj.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnIzvjestaj.Name = "tsbtnIzvjestaj";
            this.tsbtnIzvjestaj.Size = new System.Drawing.Size(55, 46);
            this.tsbtnIzvjestaj.Text = "Izvještaji";
            // 
            // računiToolStripMenuItem
            // 
            this.računiToolStripMenuItem.Name = "računiToolStripMenuItem";
            this.računiToolStripMenuItem.Size = new System.Drawing.Size(195, 24);
            this.računiToolStripMenuItem.Text = "Računi";
            this.računiToolStripMenuItem.Click += new System.EventHandler(this.računiToolStripMenuItem_Click);
            // 
            // pregledOtvaranjaRampeToolStripMenuItem
            // 
            this.pregledOtvaranjaRampeToolStripMenuItem.Name = "pregledOtvaranjaRampeToolStripMenuItem";
            this.pregledOtvaranjaRampeToolStripMenuItem.Size = new System.Drawing.Size(195, 24);
            this.pregledOtvaranjaRampeToolStripMenuItem.Text = "Pregled rampe";
            this.pregledOtvaranjaRampeToolStripMenuItem.Click += new System.EventHandler(this.pregledOtvaranjaRampeToolStripMenuItem_Click);
            // 
            // evidencijaRadaToolStripMenuItem
            // 
            this.evidencijaRadaToolStripMenuItem.Name = "evidencijaRadaToolStripMenuItem";
            this.evidencijaRadaToolStripMenuItem.Size = new System.Drawing.Size(195, 24);
            this.evidencijaRadaToolStripMenuItem.Text = "Evidencija rada";
            this.evidencijaRadaToolStripMenuItem.Click += new System.EventHandler(this.evidencijaRadaToolStripMenuItem_Click);
            // 
            // mjesečneKarticeToolStripMenuItem
            // 
            this.mjesečneKarticeToolStripMenuItem.Name = "mjesečneKarticeToolStripMenuItem";
            this.mjesečneKarticeToolStripMenuItem.Size = new System.Drawing.Size(195, 24);
            this.mjesečneKarticeToolStripMenuItem.Text = "Mjesečne kartice";
            this.mjesečneKarticeToolStripMenuItem.Click += new System.EventHandler(this.mjesečneKarticeToolStripMenuItem_Click);
            // 
            // karticeVažeDanaToolStripMenuItem
            // 
            this.karticeVažeDanaToolStripMenuItem.Name = "karticeVažeDanaToolStripMenuItem";
            this.karticeVažeDanaToolStripMenuItem.Size = new System.Drawing.Size(195, 24);
            this.karticeVažeDanaToolStripMenuItem.Text = "Kartice važe dana";
            this.karticeVažeDanaToolStripMenuItem.Click += new System.EventHandler(this.karticeVažeDanaToolStripMenuItem_Click);
            // 
            // tsbtnFiskalni
            // 
            this.tsbtnFiskalni.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnFiskalni.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.infoToolStripMenuItem1,
            this.statusToolStripMenuItem1,
            this.resetToolStripMenuItem1,
            this.nefiskalniToolStripMenuItem1,
            this.dnevniIzvještajZToolStripMenuItem,
            this.presijekStanjaXToolStripMenuItem1,
            this.periodičniIzvještajToolStripMenuItem1,
            this.uplataDepozitaToolStripMenuItem1,
            this.duplikatToolStripMenuItem1,
            this.statusPOSPrinteraToolStripMenuItem});
            this.tsbtnFiskalni.Image = global::ParkingSystem.Properties.Resources.POS;
            this.tsbtnFiskalni.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnFiskalni.Name = "tsbtnFiskalni";
            this.tsbtnFiskalni.Size = new System.Drawing.Size(55, 46);
            this.tsbtnFiskalni.Text = "Fiskalni printer";
            // 
            // infoToolStripMenuItem1
            // 
            this.infoToolStripMenuItem1.Name = "infoToolStripMenuItem1";
            this.infoToolStripMenuItem1.Size = new System.Drawing.Size(225, 24);
            this.infoToolStripMenuItem1.Text = "Info";
            this.infoToolStripMenuItem1.Click += new System.EventHandler(this.infoToolStripMenuItem1_Click);
            // 
            // statusToolStripMenuItem1
            // 
            this.statusToolStripMenuItem1.Name = "statusToolStripMenuItem1";
            this.statusToolStripMenuItem1.Size = new System.Drawing.Size(225, 24);
            this.statusToolStripMenuItem1.Text = "Status";
            // 
            // resetToolStripMenuItem1
            // 
            this.resetToolStripMenuItem1.Name = "resetToolStripMenuItem1";
            this.resetToolStripMenuItem1.Size = new System.Drawing.Size(225, 24);
            this.resetToolStripMenuItem1.Text = "Reset";
            // 
            // nefiskalniToolStripMenuItem1
            // 
            this.nefiskalniToolStripMenuItem1.Name = "nefiskalniToolStripMenuItem1";
            this.nefiskalniToolStripMenuItem1.Size = new System.Drawing.Size(225, 24);
            this.nefiskalniToolStripMenuItem1.Text = "Nefiskalni tekst";
            // 
            // dnevniIzvještajZToolStripMenuItem
            // 
            this.dnevniIzvještajZToolStripMenuItem.Name = "dnevniIzvještajZToolStripMenuItem";
            this.dnevniIzvještajZToolStripMenuItem.Size = new System.Drawing.Size(225, 24);
            this.dnevniIzvještajZToolStripMenuItem.Text = "Dnevni izvještaj (Z)";
            // 
            // presijekStanjaXToolStripMenuItem1
            // 
            this.presijekStanjaXToolStripMenuItem1.Name = "presijekStanjaXToolStripMenuItem1";
            this.presijekStanjaXToolStripMenuItem1.Size = new System.Drawing.Size(225, 24);
            this.presijekStanjaXToolStripMenuItem1.Text = "Presijek stanja (X)";
            // 
            // periodičniIzvještajToolStripMenuItem1
            // 
            this.periodičniIzvještajToolStripMenuItem1.Name = "periodičniIzvještajToolStripMenuItem1";
            this.periodičniIzvještajToolStripMenuItem1.Size = new System.Drawing.Size(225, 24);
            this.periodičniIzvještajToolStripMenuItem1.Text = "Periodični izvještaj";
            // 
            // uplataDepozitaToolStripMenuItem1
            // 
            this.uplataDepozitaToolStripMenuItem1.Name = "uplataDepozitaToolStripMenuItem1";
            this.uplataDepozitaToolStripMenuItem1.Size = new System.Drawing.Size(225, 24);
            this.uplataDepozitaToolStripMenuItem1.Text = "Uplata depozita";
            // 
            // duplikatToolStripMenuItem1
            // 
            this.duplikatToolStripMenuItem1.Name = "duplikatToolStripMenuItem1";
            this.duplikatToolStripMenuItem1.Size = new System.Drawing.Size(225, 24);
            this.duplikatToolStripMenuItem1.Text = "Duplikat";
            // 
            // statusPOSPrinteraToolStripMenuItem
            // 
            this.statusPOSPrinteraToolStripMenuItem.Name = "statusPOSPrinteraToolStripMenuItem";
            this.statusPOSPrinteraToolStripMenuItem.Size = new System.Drawing.Size(225, 24);
            this.statusPOSPrinteraToolStripMenuItem.Text = "Status barkod printera";
            this.statusPOSPrinteraToolStripMenuItem.Click += new System.EventHandler(this.statusPOSPrinteraToolStripMenuItem_Click);
            // 
            // tsbtnInfo
            // 
            this.tsbtnInfo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnInfo.Image = global::ParkingSystem.Properties.Resources._122;
            this.tsbtnInfo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnInfo.Name = "tsbtnInfo";
            this.tsbtnInfo.Size = new System.Drawing.Size(46, 46);
            this.tsbtnInfo.Text = "Info";
            this.tsbtnInfo.Click += new System.EventHandler(this.tsbtnInfo_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtpDo);
            this.groupBox1.Controls.Add(this.dtpOd);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnFilter);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.groupBox1.Location = new System.Drawing.Point(12, 52);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(221, 89);
            this.groupBox1.TabIndex = 43;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Prikaz računa";
            // 
            // dtpDo
            // 
            this.dtpDo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.dtpDo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDo.Location = new System.Drawing.Point(41, 50);
            this.dtpDo.Name = "dtpDo";
            this.dtpDo.Size = new System.Drawing.Size(107, 23);
            this.dtpDo.TabIndex = 7;
            this.dtpDo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // dtpOd
            // 
            this.dtpOd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.dtpOd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOd.Location = new System.Drawing.Point(41, 21);
            this.dtpOd.Name = "dtpOd";
            this.dtpOd.Size = new System.Drawing.Size(107, 23);
            this.dtpOd.TabIndex = 6;
            this.dtpOd.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 17);
            this.label1.TabIndex = 36;
            this.label1.Text = "OD:";
            // 
            // btnFilter
            // 
            this.btnFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnFilter.ForeColor = System.Drawing.Color.Navy;
            this.btnFilter.Image = global::ParkingSystem.Properties.Resources.refresh;
            this.btnFilter.Location = new System.Drawing.Point(154, 21);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(57, 52);
            this.btnFilter.TabIndex = 9;
            this.btnFilter.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            this.btnFilter.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 53);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 17);
            this.label3.TabIndex = 38;
            this.label3.Text = "DO:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnTraziRacun);
            this.groupBox2.Controls.Add(this.rbBarkod);
            this.groupBox2.Controls.Add(this.rbFiskalniBroj);
            this.groupBox2.Controls.Add(this.rbRacunBroj);
            this.groupBox2.Controls.Add(this.txtBrojRac);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.groupBox2.Location = new System.Drawing.Point(239, 52);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(380, 89);
            this.groupBox2.TabIndex = 64;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Pretraživanje računa";
            // 
            // btnTraziRacun
            // 
            this.btnTraziRacun.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnTraziRacun.Image = global::ParkingSystem.Properties.Resources.Search;
            this.btnTraziRacun.Location = new System.Drawing.Point(308, 16);
            this.btnTraziRacun.Name = "btnTraziRacun";
            this.btnTraziRacun.Size = new System.Drawing.Size(66, 63);
            this.btnTraziRacun.TabIndex = 4;
            this.btnTraziRacun.UseVisualStyleBackColor = true;
            this.btnTraziRacun.Click += new System.EventHandler(this.btnTraziRacun_Click);
            this.btnTraziRacun.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // rbBarkod
            // 
            this.rbBarkod.AutoSize = true;
            this.rbBarkod.Checked = true;
            this.rbBarkod.Location = new System.Drawing.Point(183, 16);
            this.rbBarkod.Name = "rbBarkod";
            this.rbBarkod.Size = new System.Drawing.Size(119, 21);
            this.rbBarkod.TabIndex = 3;
            this.rbBarkod.TabStop = true;
            this.rbBarkod.Text = "Barkod računa";
            this.rbBarkod.UseVisualStyleBackColor = true;
            this.rbBarkod.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // rbFiskalniBroj
            // 
            this.rbFiskalniBroj.AutoSize = true;
            this.rbFiskalniBroj.Location = new System.Drawing.Point(183, 58);
            this.rbFiskalniBroj.Name = "rbFiskalniBroj";
            this.rbFiskalniBroj.Size = new System.Drawing.Size(101, 21);
            this.rbFiskalniBroj.TabIndex = 2;
            this.rbFiskalniBroj.Text = "Fiskalni broj";
            this.rbFiskalniBroj.UseVisualStyleBackColor = true;
            this.rbFiskalniBroj.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // rbRacunBroj
            // 
            this.rbRacunBroj.AutoSize = true;
            this.rbRacunBroj.Location = new System.Drawing.Point(183, 37);
            this.rbRacunBroj.Name = "rbRacunBroj";
            this.rbRacunBroj.Size = new System.Drawing.Size(99, 21);
            this.rbRacunBroj.TabIndex = 1;
            this.rbRacunBroj.Text = "Broj računa";
            this.rbRacunBroj.UseVisualStyleBackColor = true;
            this.rbRacunBroj.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // txtBrojRac
            // 
            this.txtBrojRac.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtBrojRac.Location = new System.Drawing.Point(20, 47);
            this.txtBrojRac.MaxLength = 12;
            this.txtBrojRac.Name = "txtBrojRac";
            this.txtBrojRac.Size = new System.Drawing.Size(157, 26);
            this.txtBrojRac.TabIndex = 2;
            this.txtBrojRac.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBrojRac_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.Location = new System.Drawing.Point(17, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 17);
            this.label2.TabIndex = 0;
            this.label2.Text = "Broj:";
            // 
            // txtZatvoriRacun
            // 
            this.txtZatvoriRacun.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtZatvoriRacun.Location = new System.Drawing.Point(6, 26);
            this.txtZatvoriRacun.MaxLength = 15;
            this.txtZatvoriRacun.Name = "txtZatvoriRacun";
            this.txtZatvoriRacun.Size = new System.Drawing.Size(304, 47);
            this.txtZatvoriRacun.TabIndex = 0;
            this.txtZatvoriRacun.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            this.txtZatvoriRacun.Leave += new System.EventHandler(this.txtZatvoriRacun_Leave);
            this.txtZatvoriRacun.Enter += new System.EventHandler(this.txtZatvoriRacun_Enter);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtZatvoriRacun);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.groupBox3.Location = new System.Drawing.Point(625, 52);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(316, 89);
            this.groupBox3.TabIndex = 72;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Zatvaranje računa:";
            // 
            // btnPOSracun
            // 
            this.btnPOSracun.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPOSracun.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnPOSracun.ForeColor = System.Drawing.Color.Navy;
            this.btnPOSracun.Image = global::ParkingSystem.Properties.Resources.printer_24x24;
            this.btnPOSracun.Location = new System.Drawing.Point(299, 340);
            this.btnPOSracun.Name = "btnPOSracun";
            this.btnPOSracun.Size = new System.Drawing.Size(118, 59);
            this.btnPOSracun.TabIndex = 74;
            this.btnPOSracun.Text = "POS račun (F4)";
            this.btnPOSracun.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPOSracun.UseVisualStyleBackColor = true;
            this.btnPOSracun.Click += new System.EventHandler(this.btnPOSracun_Click);
            this.btnPOSracun.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // btnKomentar
            // 
            this.btnKomentar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKomentar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnKomentar.ForeColor = System.Drawing.Color.Navy;
            this.btnKomentar.Image = global::ParkingSystem.Properties.Resources.inventuraLista;
            this.btnKomentar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKomentar.Location = new System.Drawing.Point(783, 340);
            this.btnKomentar.Name = "btnKomentar";
            this.btnKomentar.Size = new System.Drawing.Size(110, 59);
            this.btnKomentar.TabIndex = 73;
            this.btnKomentar.Text = "Komentar (F5)";
            this.btnKomentar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnKomentar.UseVisualStyleBackColor = true;
            this.btnKomentar.Click += new System.EventHandler(this.btnKomentar_Click);
            this.btnKomentar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // btnStorno
            // 
            this.btnStorno.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStorno.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnStorno.ForeColor = System.Drawing.Color.Navy;
            this.btnStorno.Image = global::ParkingSystem.Properties.Resources.cancel;
            this.btnStorno.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStorno.Location = new System.Drawing.Point(899, 340);
            this.btnStorno.Name = "btnStorno";
            this.btnStorno.Size = new System.Drawing.Size(95, 59);
            this.btnStorno.TabIndex = 67;
            this.btnStorno.Text = "Storno (Delete)";
            this.btnStorno.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnStorno.UseVisualStyleBackColor = true;
            this.btnStorno.Click += new System.EventHandler(this.btnStorno_Click);
            this.btnStorno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // btnFiskaliziraj
            // 
            this.btnFiskaliziraj.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnFiskaliziraj.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnFiskaliziraj.ForeColor = System.Drawing.Color.Navy;
            this.btnFiskaliziraj.Image = global::ParkingSystem.Properties.Resources.tm_u210_24x241;
            this.btnFiskaliziraj.Location = new System.Drawing.Point(175, 340);
            this.btnFiskaliziraj.Name = "btnFiskaliziraj";
            this.btnFiskaliziraj.Size = new System.Drawing.Size(118, 59);
            this.btnFiskaliziraj.TabIndex = 66;
            this.btnFiskaliziraj.Text = "Fiskalizacija (F3)";
            this.btnFiskaliziraj.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFiskaliziraj.UseVisualStyleBackColor = true;
            this.btnFiskaliziraj.Click += new System.EventHandler(this.btnFiskaliziraj_Click);
            this.btnFiskaliziraj.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // btnNoviRacun
            // 
            this.btnNoviRacun.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNoviRacun.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnNoviRacun.ForeColor = System.Drawing.Color.Navy;
            this.btnNoviRacun.Image = global::ParkingSystem.Properties.Resources.add;
            this.btnNoviRacun.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNoviRacun.Location = new System.Drawing.Point(12, 340);
            this.btnNoviRacun.Name = "btnNoviRacun";
            this.btnNoviRacun.Size = new System.Drawing.Size(156, 59);
            this.btnNoviRacun.TabIndex = 1;
            this.btnNoviRacun.Text = "Novi račun (F8)";
            this.btnNoviRacun.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNoviRacun.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNoviRacun.UseVisualStyleBackColor = true;
            this.btnNoviRacun.Click += new System.EventHandler(this.btnNoviRacun_Click);
            this.btnNoviRacun.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtZatvoriRacun_KeyDown);
            // 
            // lblBrojKartica
            // 
            this.lblBrojKartica.AutoSize = true;
            this.lblBrojKartica.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblBrojKartica.Location = new System.Drawing.Point(371, 3);
            this.lblBrojKartica.Name = "lblBrojKartica";
            this.lblBrojKartica.Size = new System.Drawing.Size(30, 31);
            this.lblBrojKartica.TabIndex = 75;
            this.lblBrojKartica.Text = "0";
            // 
            // lblBrojTiketa
            // 
            this.lblBrojTiketa.AutoSize = true;
            this.lblBrojTiketa.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblBrojTiketa.Location = new System.Drawing.Point(495, 3);
            this.lblBrojTiketa.Name = "lblBrojTiketa";
            this.lblBrojTiketa.Size = new System.Drawing.Size(30, 31);
            this.lblBrojTiketa.TabIndex = 76;
            this.lblBrojTiketa.Text = "0";
            // 
            // lblBrojDnevnih
            // 
            this.lblBrojDnevnih.AutoSize = true;
            this.lblBrojDnevnih.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblBrojDnevnih.Location = new System.Drawing.Point(641, 3);
            this.lblBrojDnevnih.Name = "lblBrojDnevnih";
            this.lblBrojDnevnih.Size = new System.Drawing.Size(30, 31);
            this.lblBrojDnevnih.TabIndex = 77;
            this.lblBrojDnevnih.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(295, 13);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 20);
            this.label5.TabIndex = 78;
            this.label5.Text = "Kartice:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(432, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 20);
            this.label6.TabIndex = 79;
            this.label6.Text = "Tiketi:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(560, 13);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 20);
            this.label7.TabIndex = 80;
            this.label7.Text = "Dnevne:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(710, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 20);
            this.label4.TabIndex = 81;
            this.label4.Text = "UKUPNO:";
            // 
            // lblUkupno
            // 
            this.lblUkupno.AutoSize = true;
            this.lblUkupno.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblUkupno.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblUkupno.Location = new System.Drawing.Point(803, 3);
            this.lblUkupno.Name = "lblUkupno";
            this.lblUkupno.Size = new System.Drawing.Size(32, 33);
            this.lblUkupno.TabIndex = 82;
            this.lblUkupno.Text = "0";
            // 
            // lblGodina
            // 
            this.lblGodina.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGodina.AutoSize = true;
            this.lblGodina.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblGodina.Location = new System.Drawing.Point(641, 344);
            this.lblGodina.Name = "lblGodina";
            this.lblGodina.Size = new System.Drawing.Size(136, 55);
            this.lblGodina.TabIndex = 83;
            this.lblGodina.Text = "2000";
            this.lblGodina.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(423, 346);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(68, 20);
            this.label8.TabIndex = 84;
            this.label8.Text = "IZNOS:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIznos
            // 
            this.lblIznos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblIznos.AutoSize = true;
            this.lblIznos.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblIznos.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblIznos.Location = new System.Drawing.Point(423, 366);
            this.lblIznos.Name = "lblIznos";
            this.lblIznos.Size = new System.Drawing.Size(75, 33);
            this.lblIznos.TabIndex = 85;
            this.lblIznos.Text = "0.00";
            this.lblIznos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKorisnik
            // 
            this.lblKorisnik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKorisnik.AutoSize = true;
            this.lblKorisnik.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblKorisnik.Location = new System.Drawing.Point(562, 346);
            this.lblKorisnik.Name = "lblKorisnik";
            this.lblKorisnik.Size = new System.Drawing.Size(69, 20);
            this.lblKorisnik.TabIndex = 86;
            this.lblKorisnik.Text = "KORIS:";
            this.lblKorisnik.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIznosKorisnik
            // 
            this.lblIznosKorisnik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIznosKorisnik.AutoSize = true;
            this.lblIznosKorisnik.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblIznosKorisnik.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblIznosKorisnik.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblIznosKorisnik.Location = new System.Drawing.Point(560, 366);
            this.lblIznosKorisnik.Name = "lblIznosKorisnik";
            this.lblIznosKorisnik.Size = new System.Drawing.Size(75, 33);
            this.lblIznosKorisnik.TabIndex = 87;
            this.lblIznosKorisnik.Text = "0.00";
            this.lblIznosKorisnik.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1006, 432);
            this.ControlBox = false;
            this.Controls.Add(this.lblIznosKorisnik);
            this.Controls.Add(this.lblKorisnik);
            this.Controls.Add(this.lblIznos);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblGodina);
            this.Controls.Add(this.lblUkupno);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblBrojDnevnih);
            this.Controls.Add(this.lblBrojTiketa);
            this.Controls.Add(this.lblBrojKartica);
            this.Controls.Add(this.btnPOSracun);
            this.Controls.Add(this.btnKomentar);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnStorno);
            this.Controls.Add(this.btnFiskaliziraj);
            this.Controls.Add(this.btnNoviRacun);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.toolStripMenu);
            this.Controls.Add(this.dgvRacuni);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Parking System v3.1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Main_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Main_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRacun_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRacuni)).EndInit();
            this.toolStripMenu.ResumeLayout(false);
            this.toolStripMenu.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvRacuni;
        private System.Windows.Forms.ToolStrip toolStripMenu;
        private System.Windows.Forms.ToolStripButton tsbtnExit;
        private System.Windows.Forms.ToolStripButton tsbtnInfo;
        private System.Windows.Forms.ToolStripDropDownButton tsbtnIzvjestaj;
        private System.Windows.Forms.ToolStripMenuItem računiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem evidencijaRadaToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dtpDo;
        private System.Windows.Forms.DateTimePicker dtpOd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ToolStripDropDownButton tsbtnFiskalni;
        private System.Windows.Forms.ToolStripMenuItem infoToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem statusToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem resetToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem nefiskalniToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem dnevniIzvještajZToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem presijekStanjaXToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem periodičniIzvještajToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem uplataDepozitaToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem duplikatToolStripMenuItem1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtBrojRac;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnTraziRacun;
        private System.Windows.Forms.RadioButton rbBarkod;
        private System.Windows.Forms.RadioButton rbFiskalniBroj;
        private System.Windows.Forms.RadioButton rbRacunBroj;
        private System.Windows.Forms.Button btnNoviRacun;
        private System.Windows.Forms.Button btnFiskaliziraj;
        private System.Windows.Forms.Button btnStorno;
        private System.Windows.Forms.TextBox txtZatvoriRacun;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnKomentar;
        private System.Windows.Forms.ToolStripDropDownButton tsbtnBlagajna;
        private System.Windows.Forms.ToolStripMenuItem zaključenjeDanaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mjesečneKarticeToolStripMenuItem;
        private System.Windows.Forms.ToolStripDropDownButton tsbtnAdmin;
        private System.Windows.Forms.ToolStripMenuItem konfiguracijaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dodajKarticuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem brišiKarticuToolStripMenuItem;
        private System.Windows.Forms.Button btnPOSracun;
        private System.Windows.Forms.ToolStripMenuItem statusPOSPrinteraToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem autoCijenaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem autobusCijenaToolStripMenuItem;
        private System.Windows.Forms.Label lblBrojKartica;
        private System.Windows.Forms.Label lblBrojTiketa;
        private System.Windows.Forms.Label lblBrojDnevnih;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblUkupno;
        private System.Windows.Forms.Label lblGodina;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblIznos;
        private System.Windows.Forms.Label lblKorisnik;
        private System.Windows.Forms.Label lblIznosKorisnik;
        private System.Windows.Forms.ToolStripMenuItem karticeVažeDanaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem prometToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem prometA4ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pregledOtvaranjaRampeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem korisniciToolStripMenuItem;
    }
}