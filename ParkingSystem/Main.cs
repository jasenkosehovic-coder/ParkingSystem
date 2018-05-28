using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.PointOfService;
using System.IO;
using System.Reflection;
using System.Globalization;
using jp.co.epson.uposcommon;

namespace ParkingSystem
{
    public partial class Main : Form
    {
        private Racun noviRacun = null;
        private DataTable dt = null;
        private DataTable dt2 = null;
        private DataTable dt3 = null;
        private DataTable dt4 = null;
        string BarkodDate = "";
        //string BarkodFilename = "";
        //private List<Racun> racuni = null;
        //barkod printer
        PosPrinter m_Printer = null;
        //PosCommon m_PosCommon = null;
        
        const int MAX_LINE_WIDTHS = 4;

        public Main()
        {
            InitializeComponent();
            txtZatvoriRacun.Focus();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            if (MySql_class.korisnikAdmin != 1)
            {
                konfiguracijaToolStripMenuItem.Enabled = false;
                dodajKarticuToolStripMenuItem.Enabled = false;
                brišiKarticuToolStripMenuItem.Enabled = false;
                evidencijaRadaToolStripMenuItem.Enabled = false;
                pregledOtvaranjaRampeToolStripMenuItem.Enabled = false;
                korisniciToolStripMenuItem.Enabled = false;
            }
            else
                this.Text += " - Administrator";

            lblGodina.Text = MySql_class.Instance.Konfiguracija["Godina"];
            RefreshTable();
            statusPOSPrinteraToolStripMenuItem_Click(sender, e);
            txtZatvoriRacun.Focus();
        }

        private void RefreshTable()
        {
            try
            {
                dt = new DataTable();
                dt2 = new DataTable();
                dt3 = new DataTable();
                dt4 = new DataTable();
                MySql_class.FillDataTableByDate(dt, dtpOd, dtpDo, "sp_PregledRacuna");
                MySql_class.FillDataTable(dt2, "sp_OtvorenoUlaza");
                prebrojBrojUlaza(dt2);
                MySql_class.FillDataTableByDate(dt3, dtpOd, dtpDo, "sp_Promet");
                if (dt3.Rows[0][0].ToString() == "")
                    lblIznos.Text = "0.00";
                else
                    lblIznos.Text = dt3.Rows[0][0].ToString();

                MySql_class.FillPOSpromet("sp_PregledPrometaPOS", dt4, dtpOd.Value, dtpDo.Value);
                if (dt4.Rows.Count == 0)
                {
                    lblIznosKorisnik.Text = "0.00";
                    lblKorisnik.Text = "n/a";
                }
                else
                {
                    lblIznosKorisnik.Text = dt4.Rows[0][0].ToString();
                    lblKorisnik.Text = dt4.Rows[0][4].ToString();
                }

                dgvRacuni.DataSource = null;
                dgvRacuni.DataSource = dt;
                dgvRacuni.Refresh();
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
            }
            catch (Exception)
            {
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                throw;
            }
        }

        private void prebrojBrojUlaza(DataTable dt2)
        {
            try
            {
                if (dt2.Rows.Count == 0)
                {
                    lblBrojDnevnih.Text = "0";
                    lblBrojKartica.Text = "0";
                    lblBrojTiketa.Text = "0";
                    lblUkupno.Text = "0";
                }
                else
                {
                    bool kartica = false;
                    bool dana = false;
                    bool tiket = false;

                    foreach (DataRow row in dt2.Rows)
                    {
                        switch (row[0].ToString())
                        {
                            case "8":
                                lblBrojKartica.Text = row[1].ToString();
                                kartica = true;
                                break;
                            case "10":
                                lblBrojDnevnih.Text = row[1].ToString();
                                dana = true;
                                break;
                            case "12":
                                lblBrojTiketa.Text = row[1].ToString();
                                tiket = true;
                                break;
                            default:
                                if (kartica == false)
                                    lblBrojKartica.Text = "0";
                                if (dana == false)
                                    lblBrojDnevnih.Text = "0";
                                if (tiket == false)
                                    lblBrojTiketa.Text = "0";
                                break;
                        }

                    }
                    if (kartica == false)
                        lblBrojKartica.Text = "0";
                    if (dana == false)
                        lblBrojDnevnih.Text = "0";
                    if (tiket == false)
                        lblBrojTiketa.Text = "0";
                    lblUkupno.Text = (int.Parse(lblBrojDnevnih.Text) + int.Parse(lblBrojKartica.Text) + int.Parse(lblBrojTiketa.Text)).ToString();
                }
            }
            catch (Exception)
            {
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                throw;
            }
        }

        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Jeste li sigurni da želite izaći iz programa?", "Izlaz iz programa",
        MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
                e.Cancel = true;
            else
            {
                try
                {
                    MySql_class.LogOut();
                    if (m_Printer != null)
                    {
                        //Cancel the device
                        m_Printer.DeviceEnabled = false;

                        //Release the device exclusive control right.
                        m_Printer.Release();

                        //Finish using the device.
                        m_Printer.Close();
                    }
                }
                catch (Exception)
                {
                    return;
                }
            }
            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void tsbtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnNoviRacun_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(lblUkupno.Text) > int.Parse(MySql_class.Instance.Konfiguracija["ParkingMjesta"]))
                {
                    NativeMethods.BlockInput(false);
                    MessageBox.Show("Parking je popunjen!\nZauzeto je " + MySql_class.Instance.Konfiguracija["ParkingMjesta"] + " mjesta.", "Parking pun!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }

                noviRacun = new Racun();
                
                BarkodDate = DateTime.Now.ToString().Replace(".", "").Replace(":", "").Trim().Replace(" ", "");
                string BarkodDate1 = BarkodDate.Substring(0, 4);
                string BarkodDate2 = BarkodDate.Substring(7, 7);
                BarkodDate = "1" + BarkodDate1 + BarkodDate2;
                
                //BarkodFilename = "C:\\EPSON\\barkod_" + BarkodDate + ".png";
                //noviRacun.Barkod = noviRacun.GenerateBarkod(BarkodDate, BarkodFilename);

                noviRacun.Barkod = BarkodDate.Substring(0,12);
                noviRacun.DatumUlaza = DateTime.Now;
                noviRacun.Isprintan = false;
                noviRacun.OperaterID = int.Parse(MySql_class.korisnikID);
                noviRacun.Kartica = false;
////////////////skinuti komentar
                //if (!Racun.PrintBarkod(noviRacun, m_Printer))
                //{
                //    NativeMethods.BlockInput(false);
                //    MessageBox.Show("Barkod printer nije priključen", "POSPrinter Greška!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    txtZatvoriRacun.Text = String.Empty;
                //    txtZatvoriRacun.Focus();
                //    return;
                //}

                if (MySql_class.SaveRacun(noviRacun))
                {
                    RefreshTable();
                    System.Threading.Thread.Sleep(600);
                    if (MySql_class.Instance.Konfiguracija["Rampa"]=="1")
                        Racun.OtvoriRampuUlaz(m_Printer);
                }
                this.Cursor = Cursors.WaitCursor;
                //System.Threading.Thread.Sleep(6000);
                MySql_class.InsertOtvaranjeZatvaranje(1, 0, 1, 0);
                frmWaitMessage frm = new frmWaitMessage("Otvaranje ulazne rampe!!!");
                frm.ShowDialog();

                this.Cursor = Cursors.Default;
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                NativeMethods.BlockInput(false);
            }
            catch (Exception)
            {
                NativeMethods.BlockInput(false);
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                throw;
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            RefreshTable();
            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void btnTraziRacun_Click(object sender, EventArgs e)
        {
            if (txtBrojRac.Text == "")
                return;
            
            try
            {
                dt = new DataTable();
                if (rbBarkod.Checked == true)
                    MySql_class.FillDataTable(dt, "sp_PregledRacunaByBarkod", txtBrojRac.Text.Trim());
                if (rbRacunBroj.Checked == true)
                    MySql_class.FillDataTable(dt, "sp_PregledRacunaByRacunBroj", txtBrojRac.Text.Trim());
                if (rbFiskalniBroj.Checked == true)
                    MySql_class.FillDataTable(dt, "sp_PregledRacunaByFiskBroj", txtBrojRac.Text.Trim());

                dgvRacuni.DataSource = null;
                dgvRacuni.DataSource = dt;
                dgvRacuni.Refresh();
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
            }
            catch (Exception)
            {
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                return;
            }
        }

        private void tsbtnInfo_Click(object sender, EventArgs e)
        {
            frmInfo frm = new frmInfo();
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void btnKomentar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvRacuni.RowCount == 0 || dgvRacuni.CurrentRow == null)
                {
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (dgvRacuni.CurrentRow.Cells["ZatvorenDan"].Value.ToString() == "1")
                {
                    MessageBox.Show("Nisu moguće izmjene, dan je zatvoren!", "Zatvoren", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();                
                    return;
                }
                int id = 0;
                int.TryParse(dgvRacuni.CurrentRow.Cells[0].Value.ToString(), out id);

                if (id == 0)
                {
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                frmKomentar frm = new frmKomentar(id);
                DialogResult result = frm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    RefreshTable();
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                }
                else
                    txtZatvoriRacun.Focus();
            }
            catch (Exception)
            {
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                return;
            }
        }

        private void txtZatvoriRacun_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (!String.IsNullOrEmpty(txtZatvoriRacun.Text.Trim()))
                    {
                        //kartice za holiday sa greskom
                        if (txtZatvoriRacun.Text.Contains("20152015"))
                            txtZatvoriRacun.Text = txtZatvoriRacun.Text.Substring(4);
  
                        traziRacun();
                    }
                    else
                    {
                        txtZatvoriRacun.Focus();
                        return;
                    }
                }
                if (e.KeyCode == Keys.F8)
                {
                    NativeMethods.BlockInput(true);
                    btnNoviRacun_Click(sender, e);
                    NativeMethods.BlockInput(false);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (e.KeyCode == Keys.F7)
                {
                    this.Cursor = Cursors.WaitCursor;
                    MySql_class.InsertOtvaranjeZatvaranje(1, 0, 0, 1);

                    frmWaitMessage frm = new frmWaitMessage("Zatvaranje ulazne rampe!!!");
                    frm.ShowDialog();
                    //System.Threading.Thread.Sleep(6000);
                    this.Cursor = Cursors.Default;
                }
                if (e.KeyCode == Keys.F10)
                {
                    this.Cursor = Cursors.WaitCursor;
                    MySql_class.InsertOtvaranjeZatvaranje(0, 1, 1, 0);
    
                    if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                        Racun.OtvoriRampuIzlaz(ref m_Printer);
                    
                    frmWaitMessage frm = new frmWaitMessage("Otvaranje izlazne rampe!!!");
                    frm.ShowDialog();
                    //System.Threading.Thread.Sleep(6000);
                    this.Cursor = Cursors.Default;
                }
                if (e.KeyCode == Keys.F9)
                {
                    this.Cursor = Cursors.WaitCursor;
                    MySql_class.InsertOtvaranjeZatvaranje(0, 1, 0, 1);
                    frmWaitMessage frm = new frmWaitMessage("Zatvaranje izlazne rampe!!!");
                    frm.ShowDialog();
                    //System.Threading.Thread.Sleep(6000);
                    this.Cursor = Cursors.Default;
                }
                if (e.KeyCode == Keys.F6)
                {
                    NativeMethods.BlockInput(true);
                    btnNoviRacun_Click(sender, e);
                    NativeMethods.BlockInput(false);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }

                if (e.KeyCode == Keys.F3)
                {
                    btnFiskaliziraj_Click(sender, e);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (e.KeyCode == Keys.F4)
                {
                    btnPOSracun_Click(sender, e);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (e.KeyCode == Keys.F5)
                {
                    btnKomentar_Click(sender, e);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (e.KeyCode == Keys.Delete)
                {
                    btnStorno_Click(sender, e);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
            }
            catch (Exception)
            {
                NativeMethods.BlockInput(false);
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                return;
            }
        }

        public partial class NativeMethods
        {

            /// Return Type: BOOL->int
            ///fBlockIt: BOOL->int
            [System.Runtime.InteropServices.DllImportAttribute("user32.dll", EntryPoint = "BlockInput")]
            [return: System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.Bool)]
            public static extern bool BlockInput([System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.Bool)] bool fBlockIt);

        }

        private void traziRacun()
        {
            try
            {
                Racun zatvoriRacun = null;
                //trazi karticu koja vazi broj dana
                if (txtZatvoriRacun.Text.Trim().Length == 10)
                {
                    //trazi karticu broj dana
                    if (Racun.FindBarkod(txtZatvoriRacun.Text.Trim()))
                    {
                        //ako je nadjena trazi otvoren racun
                        Racun.FindRacunByBarkod(txtZatvoriRacun.Text.Trim(), ref zatvoriRacun);
                        //ako racun nije otvoren otvori novi
                        if (zatvoriRacun == null)
                        {
                            //otvori novi racun za karticu dana  
                            zatvoriRacun = new Racun();

                            BarkodDate = txtZatvoriRacun.Text.Trim();

                            zatvoriRacun.Barkod = BarkodDate;
                            zatvoriRacun.DatumUlaza = DateTime.Now;
                            zatvoriRacun.Isprintan = false;
                            zatvoriRacun.OperaterID = int.Parse(MySql_class.korisnikID);
                            zatvoriRacun.Kartica = true;
//komentar skinuti****************************************************************************************************
                            if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                                if (!Racun.OtvoriRampuUlaz(m_Printer))
                                {
                                    MessageBox.Show("Barkod printer nije priključen", "POSPrinter Greška!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                            MySql_class.InsertOtvaranjeZatvaranje(1, 0, 1, 0);

                            if (MySql_class.SaveRacun(zatvoriRacun))
                            {
                                RefreshTable();
                                System.Threading.Thread.Sleep(400);
                                if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                                    Racun.OtvoriRampuUlaz(m_Printer);
                            }
                            this.Cursor = Cursors.WaitCursor;
                            //System.Threading.Thread.Sleep(6000);
                            frmWaitMessage frm = new frmWaitMessage("Otvaranje ulazne rampe na karticu dana!!!");
                            frm.ShowDialog();

                            this.Cursor = Cursors.Default;
                            txtZatvoriRacun.Text = String.Empty;
                            txtZatvoriRacun.Focus();
                        }
                        else
                        {
                            //zatvori postojeci racun za karticu
                            zatvoriRacun.DatumIzlaza = DateTime.Now;
                            TimeSpan ukupno = DateTime.Now - zatvoriRacun.DatumUlaza;
                            zatvoriRacun.BrojSati = (int)ukupno.TotalHours;
                            zatvoriRacun.Iznos = 0;
                            zatvoriRacun.Zakljucen = true;
                            zatvoriRacun.ModifikatorID = int.Parse(MySql_class.korisnikID);
                            zatvoriRacun.VrijemeModifikacije = DateTime.Now;
                            zatvoriRacun.Isprintan = false;
                            zatvoriRacun.Cijena = decimal.Parse(MySql_class.Instance.Konfiguracija["CijenaSata"]);
                            decimal stopaPDV = decimal.Parse(MySql_class.Instance.Konfiguracija["StopaPDV"]);
                            zatvoriRacun.StopaPDV = stopaPDV;
                            zatvoriRacun.IznosPDV = 0;

                            if (MySql_class.ZakljuciRacun(zatvoriRacun))
                            {
                                if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                                    if (Racun.OtvoriRampuIzlaz(ref m_Printer))
                                
                                MySql_class.IsprintanSava(zatvoriRacun.ID);
                                System.Threading.Thread.Sleep(1000);
                                if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                                    Racun.OtvoriRampuIzlaz(ref m_Printer);
    
                                frmWaitMessage frm = new frmWaitMessage("Otvaranje izlazne rampe na karticu dana!!!");
                                frm.ShowDialog();
                            }
                            else
                                MessageBox.Show("Račun nije zaključen", "Greška!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                    }
                    else//ako nije nadjena kartica dana, trazi otvoren racun za karticu
                    {
                        //trazi otvoren racun kartica dana
                        Racun.FindRacunByBarkod(txtZatvoriRacun.Text.Trim(), ref zatvoriRacun);
                        //ako racun postoji naplati ga
                        if (zatvoriRacun != null)
                        {
                            //trazi karticu vazi dana koja je istekla
                            if (Racun.FindKardVaziDana(ref zatvoriRacun))
                            {
                                frmZatvoriRacun edit2 = new frmZatvoriRacun(ref zatvoriRacun);
                                DialogResult result2 = edit2.ShowDialog();

                                if (result2 == DialogResult.OK)
                                {                   
                                    MySql_class.InsertOtvaranjeZatvaranje(0, 1, 1, 0);
                                    frmWaitMessage frm = new frmWaitMessage("Zaključenje kartice na dan!!!");
                                    frm.ShowDialog();

                                    RefreshTable();
                                    txtZatvoriRacun.Text = String.Empty;
                                    txtZatvoriRacun.Focus();
                                }
                                else
                                {
                                    txtZatvoriRacun.Text = String.Empty;
                                    txtZatvoriRacun.Focus();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Kartica važi dana nije pronađena", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txtZatvoriRacun.SelectAll();
                                return;
                            }


                        }
 
                    }


                    RefreshTable();
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                // trazi mjesecne kartice
                if (txtZatvoriRacun.Text.Trim().Length == 8)
                {
                    if (Racun.FindBarkod(txtZatvoriRacun.Text.Trim()))
                    {
                        Racun.FindRacunByBarkod(txtZatvoriRacun.Text.Trim(), ref zatvoriRacun);
                        if (zatvoriRacun == null)
                        {
                            //otvori novi racun za karticu   
                            zatvoriRacun = new Racun();

                            BarkodDate = txtZatvoriRacun.Text.Trim();

                            zatvoriRacun.Barkod = BarkodDate;
                            zatvoriRacun.DatumUlaza = DateTime.Now;
                            zatvoriRacun.Isprintan = false;
                            zatvoriRacun.OperaterID = int.Parse(MySql_class.korisnikID);
                            zatvoriRacun.Kartica = true;
////////////////////////////skinuti komentar
                            if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                                if (!Racun.OtvoriRampuUlaz(m_Printer))
                                {
                                    MessageBox.Show("Barkod printer nije priključen", "POSPrinter Greška!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            MySql_class.InsertOtvaranjeZatvaranje(1, 0, 1, 0);

                            if (MySql_class.SaveRacun(zatvoriRacun))
                            {
                                RefreshTable();
                                System.Threading.Thread.Sleep(400);
                                if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                                    Racun.OtvoriRampuUlaz(m_Printer);
                            }
                            this.Cursor = Cursors.WaitCursor;
                            //System.Threading.Thread.Sleep(6000);
                            frmWaitMessage frm = new frmWaitMessage("Otvaranje ulazne rampe na karticu!!!");
                            frm.ShowDialog();

                            this.Cursor = Cursors.Default;
                            txtZatvoriRacun.Text = String.Empty;
                            txtZatvoriRacun.Focus();
                        }
                        else
                        {
                            //zatvori postojeci racun za karticu
                            zatvoriRacun.DatumIzlaza = DateTime.Now;
                            TimeSpan ukupno = DateTime.Now - zatvoriRacun.DatumUlaza;
                            zatvoriRacun.BrojSati = (int)ukupno.TotalHours;
                            zatvoriRacun.Iznos = 0;
                            zatvoriRacun.Zakljucen = true;
                            zatvoriRacun.ModifikatorID = int.Parse(MySql_class.korisnikID);
                            zatvoriRacun.VrijemeModifikacije = DateTime.Now;
                            zatvoriRacun.Isprintan = false;
                            zatvoriRacun.Cijena = decimal.Parse(MySql_class.Instance.Konfiguracija["CijenaSata"]);
                            decimal stopaPDV = decimal.Parse(MySql_class.Instance.Konfiguracija["StopaPDV"]);
                            zatvoriRacun.StopaPDV = stopaPDV;
                            zatvoriRacun.IznosPDV = 0;

                            if (MySql_class.ZakljuciRacun(zatvoriRacun))
                            {
                                if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                                    Racun.OtvoriRampuIzlaz(ref m_Printer);
                                
                                MySql_class.IsprintanSava(zatvoriRacun.ID);
                                System.Threading.Thread.Sleep(1000);
                                if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                                    Racun.OtvoriRampuIzlaz(ref m_Printer);

                                frmWaitMessage frm = new frmWaitMessage("Otvaranje izlazne rampe na karticu!!!");
                                frm.ShowDialog();
                            }
                            else
                                MessageBox.Show("Račun nije zaključen", "Greška!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        RefreshTable();
                        txtZatvoriRacun.Text = String.Empty;
                        txtZatvoriRacun.Focus();
                    }
                    RefreshTable();
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }

                // trazi barkod tiket
                Racun.FindRacunByBarkod(txtZatvoriRacun.Text.Trim(), ref zatvoriRacun);
                if (zatvoriRacun == null)
                    Racun.FindRacunByBroj(txtZatvoriRacun.Text.Trim(), ref zatvoriRacun, "zakljuci");
                // ako tiket nije nadjen
                if (zatvoriRacun == null)
                {
                    txtZatvoriRacun.SelectAll();
                    return;
                }
                frmZatvoriRacun edit = new frmZatvoriRacun(ref zatvoriRacun);
                DialogResult result = edit.ShowDialog();

                if (result == DialogResult.OK)
                {                   
                    MySql_class.InsertOtvaranjeZatvaranje(0, 1, 1, 0);
                    frmWaitMessage frm = new frmWaitMessage("Zaključenje računa!!!");
                    frm.ShowDialog();

                    RefreshTable();
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                }
                else
                {
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                }
            }
            catch (Exception)
            {
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                throw;
            }     
        }

        private void txtZatvoriRacun_Enter(object sender, EventArgs e)
        {
            txtZatvoriRacun.BackColor = Color.Yellow;
        }

        private void txtZatvoriRacun_Leave(object sender, EventArgs e)
        {
            ((Control)sender).BackColor = Color.White;
        }

        private void btnStorno_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvRacuni.RowCount == 0 || dgvRacuni.CurrentRow == null)
                {
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (dgvRacuni.CurrentRow.Cells["Zakljucen"].Value.ToString() == "0")
                {
                    MessageBox.Show("Račun mora biti zatvoren da bi se mogao stornirati!", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (dgvRacuni.CurrentRow.Cells["Storniran"].Value.ToString() == "1")
                {
                    MessageBox.Show("Nije moguće stornirati već stornirani račun!", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                //if (dgvRacuni.CurrentRow.Cells["Kartica"].Value.ToString() == "1")
                //{
                //    MessageBox.Show("Nije moguće stornirati karticu!", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    txtZatvoriRacun.Text = String.Empty;
                //    txtZatvoriRacun.Focus();
                //    return;
                //}
                //if (dgvRacuni.CurrentRow.Cells["ZatvorenDan"].Value.ToString() == "1")
                //{
                //    MessageBox.Show("Nije moguće stornirati račun, jer je dan već zatvoren!", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    txtZatvoriRacun.Text = String.Empty;
                //    txtZatvoriRacun.Focus();
                //    return;
                //}
                if (decimal.Parse(dgvRacuni.CurrentRow.Cells["Iznos"].Value.ToString()) <= 0)
                {
                    MessageBox.Show("Nije moguće stornirati račun koji je manji ili jednak 0", "Greška!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }

                int id = 0;
                int.TryParse(dgvRacuni.CurrentRow.Cells[0].Value.ToString(), out id);

                if (id == 0)
                {
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }

                if (MessageBox.Show("Jeste li sigurni da želite stornirati označeni račun?", "Storniranje!",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }

                Racun racun = null;
                Racun.FindRacunByBroj(dgvRacuni.CurrentRow.Cells[0].Value.ToString(), ref racun, "POSPrint");
                if (racun == null)
                {
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }

                if (MySql_class.StornoSave(racun))
                {
                    MySql_class.StorniranSavaID(int.Parse(dgvRacuni.CurrentRow.Cells[0].Value.ToString()));
                }
                else
                    MessageBox.Show("Račun nije storniran.",
                        "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);

                RefreshTable();
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
            }
            catch (Exception)
            {
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                throw;
            }
        }

        private void btnFiskaliziraj_Click(object sender, EventArgs e)
        {
            try
            {
                // TODO
                //fiskalizacija
                //blagajna fisk
                
                RefreshTable();
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
            }
            catch (Exception)
            {
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                throw;
            }         
        }

        private void konfiguracijaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdmin frm = new frmAdmin();
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void računiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeriod frm = new frmPeriod("racuni");
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void btnPOSracun_Click(object sender, EventArgs e)
        {
            if (dgvRacuni.CurrentRow == null ||
                dgvRacuni.CurrentRow.Cells[0] == null)
            {
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                return;
            }
            if (dgvRacuni.CurrentRow.Cells[0] == null)
            {
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                return;
            }
            int zaklju = 0;
            int.TryParse(dgvRacuni.CurrentRow.Cells["Zakljucen"].Value.ToString(), out zaklju);

            if (zaklju == 0)
            {
                MessageBox.Show("Račun mora biti zaključen da bi se mogao printati.", "Zaključenje računa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                return;
            }

            int isprintan = 0;
            int.TryParse(dgvRacuni.CurrentRow.Cells["Isprintan"].Value.ToString(), out isprintan);

            //if (isprintan == 1)
            //{
            //    MessageBox.Show("Račun je već isprintan.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtZatvoriRacun.Text = String.Empty;
            //    txtZatvoriRacun.Focus();
            //    return;
            //}

            Racun racun = null;
            Racun.FindRacunByBroj(dgvRacuni.CurrentRow.Cells[0].Value.ToString(), ref racun, "POSPrint");
            if (racun == null)
            {
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                return;
            }
            try
            {
                if (Racun.PrintPOS(racun, ref m_Printer))
                {
                    MySql_class.IsprintanSava(int.Parse(dgvRacuni.CurrentRow.Cells[0].Value.ToString()));
                }
                else
                    MessageBox.Show("POS printer nije ukljucen.",
                        "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                RefreshTable();
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
            }
     
        }

        private void statusPOSPrinteraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (m_Printer != null)
                {
                    //Cancel the device
                    m_Printer.DeviceEnabled = false;

                    //Release the device exclusive control right.
                    m_Printer.Release();

                    //Finish using the device.
                    m_Printer.Close();
                }
                //Create PosExplorer
                PosExplorer posExplorer = new PosExplorer();

                DeviceInfo deviceInfo = null;

                //Get DeviceInfo use devicecategory and logicalname.
                deviceInfo = posExplorer.GetDevice(DeviceType.PosPrinter, MySql_class.m_strLogicalName);

                m_Printer = (PosPrinter)posExplorer.CreateInstance(deviceInfo);

                //Open the device
                m_Printer.Open();

                //Get the exclusive control right for the opened device.
                //Then the device is disable from other application.
                m_Printer.Claim(1000);

                //Enable the device.
                m_Printer.DeviceEnabled = true;

                //CheckHealth.
                //m_PosCommon.CheckHealth(Microsoft.PointOfService.HealthCheckLevel.Interactive);

                //Output by the high quality mode
                m_Printer.RecLetterQuality = true;

                //MessageBox.Show("Status barkod printera je uredu!", "Status", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Barkod printer nije uredu!\n\n" + ex.Message, "Greška!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
            }

        }

        private void zaključenjeDanaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Jeste li sigurni da želite zaključiti " + DateTime.Now.ToShortDateString() + " dan?", "Zaključenje dana",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            else
            {
                MySql_class.izvrsiProceduru("sp_ZakljucenjeDana");
                MessageBox.Show("Dan je zaključen.", "Zaključen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshTable();
            }
            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void dodajKarticuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKartice frm = new frmKartice("add");
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void brišiKarticuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKartice frm = new frmKartice("delete");
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void evidencijaRadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeriod frm = new frmPeriod("evidencija");
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void mjesečneKarticeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeriod frm = new frmPeriod("kartice");
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void autoCijenaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MySql_class.izvrsiProceduru("sp_SetAutoCijena");
            System.Threading.Thread.Sleep(500);
            MySql_class.Instance.LoadKonfiguracija();
            System.Threading.Thread.Sleep(500);
            MessageBox.Show("Postavili ste cijenu za auto.", "Auto", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void autobusCijenaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MySql_class.izvrsiProceduru("sp_SetAutobusCijena");
            System.Threading.Thread.Sleep(500);
            MySql_class.Instance.LoadKonfiguracija();
            System.Threading.Thread.Sleep(500);
            MessageBox.Show("Postavili ste cijenu za AUTOBUS.", "AUTOBUS", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void txtRacun_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (!String.IsNullOrEmpty(txtZatvoriRacun.Text.Trim()))
                    {
                        traziRacun();
                    }
                    else
                    {
                        txtZatvoriRacun.Focus();
                        return;
                    }
                }
                if (e.KeyCode == Keys.F8)
                {
                    NativeMethods.BlockInput(true);
                    btnNoviRacun_Click(sender, e);
                    NativeMethods.BlockInput(false);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (e.KeyCode == Keys.F7)
                {
                    this.Cursor = Cursors.WaitCursor;
                    MySql_class.InsertOtvaranjeZatvaranje(1, 0, 0, 1);

                    frmWaitMessage frm = new frmWaitMessage("Zatvaranje ulazne rampe!!!");
                    frm.ShowDialog();
                    //System.Threading.Thread.Sleep(6000);
                    this.Cursor = Cursors.Default;
                }
                if (e.KeyCode == Keys.F10)
                {
                    this.Cursor = Cursors.WaitCursor;
                    MySql_class.InsertOtvaranjeZatvaranje(0, 1, 1, 0);

                    if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                        Racun.OtvoriRampuIzlaz(ref m_Printer);
    
                    frmWaitMessage frm = new frmWaitMessage("Otvaranje izlazne rampe!!!");
                    frm.ShowDialog();
                    //System.Threading.Thread.Sleep(6000);
                    this.Cursor = Cursors.Default;
                }
                if (e.KeyCode == Keys.F9)
                {
                    this.Cursor = Cursors.WaitCursor;
                    MySql_class.InsertOtvaranjeZatvaranje(0, 1, 0, 1);
                    frmWaitMessage frm = new frmWaitMessage("Zatvaranje izlazne rampe!!!");
                    frm.ShowDialog();
                    //System.Threading.Thread.Sleep(6000);
                    this.Cursor = Cursors.Default;
                }
                if (e.KeyCode == Keys.F6)
                {
                    NativeMethods.BlockInput(true);
                    btnNoviRacun_Click(sender, e);
                    NativeMethods.BlockInput(false);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }

                if (e.KeyCode == Keys.F3)
                {
                    btnFiskaliziraj_Click(sender, e);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (e.KeyCode == Keys.F4)
                {
                    btnPOSracun_Click(sender, e);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (e.KeyCode == Keys.F5)
                {
                    btnKomentar_Click(sender, e);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
                if (e.KeyCode == Keys.Delete)
                {
                    btnStorno_Click(sender, e);
                    txtZatvoriRacun.Text = String.Empty;
                    txtZatvoriRacun.Focus();
                    return;
                }
            }
            catch (Exception)
            {
                NativeMethods.BlockInput(false);
                txtZatvoriRacun.Text = String.Empty;
                txtZatvoriRacun.Focus();
                return;
            }
        }

        private void infoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //jasenko dodati fiskalne printere
        }

        private void karticeVažeDanaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeriod frm = new frmPeriod("karticeDana");
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void prometToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmPeriod frm = new frmPeriod("POSpromet");
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void prometA4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeriod frm = new frmPeriod("promet");
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void pregledOtvaranjaRampeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeriod frm = new frmPeriod("ulazIzlaz");
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void korisniciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKorisnici frm = new frmKorisnici();
            frm.ShowDialog();

            txtZatvoriRacun.Text = String.Empty;
            txtZatvoriRacun.Focus();
        }

        private void txtBrojRac_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnTraziRacun_Click(sender, e);
        }

    }
}
