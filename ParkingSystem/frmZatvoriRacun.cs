using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.PointOfService;

namespace ParkingSystem
{
    public partial class frmZatvoriRacun : Form
    {
        Racun racun = null;
        decimal naplatiti;
        int brojSati;
        TimeSpan ukupno;
        TimeSpan sati;
        DateTime hsSati;
        PosPrinter m_Printer = null;

        public frmZatvoriRacun()
        {
            InitializeComponent();
            btnIzlaz.Focus();
        }
        public frmZatvoriRacun(ref Racun _racun)
        {
            racun = _racun;
            InitializeComponent();
            btnIzlaz.Focus();
        }

        private void frmZatvoriRacun_Load(object sender, EventArgs e)
        {
            try
            {
                naplatiti = 0;
                brojSati = 0;
                btnIzlaz.Focus();
                lblRacunBroj.Text = racun.ID.ToString();
                lblBarkod.Text = racun.Barkod;
                lblVrijemeUlaska.Text = racun.DatumUlaza.ToString();
                lblVrijemIzlaska.Text = DateTime.Now.ToString();

                ukupno = DateTime.Now - racun.DatumUlaza;
                lblDana.Text = ukupno.Days.ToString();
                brojSati = (int)ukupno.TotalHours;
                sati = ukupno - TimeSpan.Parse(ukupno.Days.ToString());
                hsSati = DateTime.Parse(sati.ToString());
                lblSati.Text = hsSati.ToLongTimeString();
                naplatiti += ukupno.Days * decimal.Parse(MySql_class.Instance.Konfiguracija["DnevnaKarta"].Replace('.',','));
                naplatiti += sati.Hours * decimal.Parse(MySql_class.Instance.Konfiguracija["CijenaSata"].Replace('.', ','));
                if (sati.Minutes > int.Parse(MySql_class.Instance.Konfiguracija["Tolerancija"]))
                {
                    brojSati += 1;
                    naplatiti += decimal.Parse(MySql_class.Instance.Konfiguracija["CijenaSata"].Replace('.', ','));
                }
                lblNaplatiti.Text = naplatiti.ToString() + "  " + MySql_class.Instance.Konfiguracija["Valuta"];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message);
            }
        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                racun.DatumIzlaza = DateTime.Parse(lblVrijemIzlaska.Text);
                racun.Zakljucen = true;
                racun.ModifikatorID = int.Parse(MySql_class.korisnikID);
                racun.VrijemeModifikacije = DateTime.Now;
                racun.Isprintan = false;
                decimal stopaPDV = decimal.Parse(MySql_class.Instance.Konfiguracija["StopaPDV"].Replace('.', ','));
                racun.StopaPDV = stopaPDV;
                
                if (cbGubitakTiketa.Checked == true)
                {
                    racun.BrojSati = 24;
                    racun.Iznos = decimal.Parse(MySql_class.Instance.Konfiguracija["DnevnaKarta"].Replace('.', ','));
                    racun.Cijena = decimal.Parse(MySql_class.Instance.Konfiguracija["DnevnaKarta"].Replace('.', ','));
                    racun.IznosPDV = Math.Round((racun.Iznos * stopaPDV / (100 + stopaPDV)), 2);
                }
                else
                {
                    racun.BrojSati = brojSati;
                    racun.Iznos = naplatiti;
                    racun.Cijena = decimal.Parse(MySql_class.Instance.Konfiguracija["CijenaSata"].Replace('.', ','));
                    racun.IznosPDV = Math.Round((racun.Iznos * stopaPDV / (100 + stopaPDV)), 2);
                }
                
                if (MySql_class.ZakljuciRacun(racun))
                {
                    if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                        Racun.OtvoriRampuIzlaz(ref m_Printer);
    
                    System.Threading.Thread.Sleep(500);

                    if (racun.Iznos > 0)
                    {
                        if (!Racun.PrintPOS(racun, ref m_Printer))
                            MessageBox.Show("POS printer nije ukljucen.",
                                "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        if (MySql_class.Instance.Konfiguracija["Rampa"] == "1")
                            if (!Racun.OtvoriRampuIzlaz(ref m_Printer))
                                MessageBox.Show("POS printer nije ukljucen.",
                                    "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    MySql_class.IsprintanSava(racun.ID);
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    this.DialogResult = DialogResult.Cancel;
                    MessageBox.Show("Račun nije zaključen", "Greška!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message);
            }
        }

        private void btnOK_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
            if (e.KeyCode == Keys.Enter)
                btnIzlaz_Click(sender, e);
            if (e.KeyCode == Keys.Space)
                btnOK_Click(sender, e);
        }

        private void cbGubitakTiketa_CheckedChanged(object sender, EventArgs e)
        {
            if (cbGubitakTiketa.Checked == true)
            {
                lblDana.Text = "1";
                lblSati.Text = "0";
                lblNaplatiti.Text = MySql_class.Instance.Konfiguracija["DnevnaKarta"].Replace('.', ',') + "  " + MySql_class.Instance.Konfiguracija["Valuta"].Replace('.', ',');
            }
            if (cbGubitakTiketa.Checked == false)
            {
                lblDana.Text = ukupno.Days.ToString();
                lblSati.Text = hsSati.ToLongTimeString();
                lblNaplatiti.Text = naplatiti.ToString() + "  " + MySql_class.Instance.Konfiguracija["Valuta"];
            }
        }
    }
}
