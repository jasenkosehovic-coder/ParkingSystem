using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ParkingSystem.Reports;
using CrystalLibrary;
using Microsoft.PointOfService;

namespace ParkingSystem
{
    public partial class frmPeriod : Form
    {
        string vrstaRpt;
        private CrystalHelper _crystalHelper;
        PosPrinter m_Printer = null;

        public frmPeriod()
        {
            InitializeComponent();
            _crystalHelper = new CrystalLibrary.CrystalHelper();
        }
        public frmPeriod(string uslov)
        {
            vrstaRpt = uslov;
            InitializeComponent();
            _crystalHelper = new CrystalLibrary.CrystalHelper();
        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DateTime datumOd = dtpOd.Value;
            DateTime datumDo = dtpDo.Value;
            DataSetReports dsReports = null;
            _crystalHelper.ServerName = MySql_class.serverName;
            _crystalHelper.DatabaseName = MySql_class.dataBase;
            _crystalHelper.UserId = MySql_class.user;
            _crystalHelper.Password = MySql_class.password;


            if (vrstaRpt == "racuni")
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    dsReports = new DataSetReports();

                    Dictionary<string, object> dc = new Dictionary<string, object>();
                    dc.Add("odDatuma", datumOd);
                    dc.Add("doDatuma", datumDo);

                    MySql_class.FillDSreport("sp_PregledPrometaByRacun", dsReports.Racuni, datumOd, datumDo);

                    _crystalHelper.SetParameter("NazivUstanove", MySql_class.Instance.Konfiguracija["NazivUstanove"]);
                    _crystalHelper.SetParameter("AdresaUstanove", MySql_class.Instance.Konfiguracija["AdresaUstanove"]);
                    _crystalHelper.SetParameter("odDatuma", dtpOd.Value.ToShortDateString());
                    _crystalHelper.SetParameter("doDatuma", dtpDo.Value.ToShortDateString());

                    Reports.Racuni report = new Reports.Racuni();

                    _crystalHelper.ReportSource = report;

                    _crystalHelper.DataSource = dsReports;

                    _crystalHelper.Open();

                    frmReports previewForm = new frmReports(_crystalHelper);
                    previewForm.ShowDialog();

                    this.Cursor = Cursors.Default;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Greška!", MessageBoxButtons.OK);
                }
                finally
                {
                    this.Close();
                    this.Cursor = Cursors.Default;
                }
            }


            if (vrstaRpt == "promet")
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    dsReports = new DataSetReports();

                    Dictionary<string, object> dc = new Dictionary<string, object>();
                    dc.Add("odDatuma", datumOd);
                    dc.Add("doDatuma", datumDo);

                    MySql_class.FillDSreport("sp_PregledPrometa", dsReports.Promet, datumOd, datumDo);//treba proslijediti dc

                    _crystalHelper.SetParameter("NazivUstanove", MySql_class.Instance.Konfiguracija["NazivUstanove"]);
                    _crystalHelper.SetParameter("AdresaUstanove", MySql_class.Instance.Konfiguracija["AdresaUstanove"]);
                    _crystalHelper.SetParameter("odDatuma", dtpOd.Value.ToShortDateString());
                    _crystalHelper.SetParameter("doDatuma", dtpDo.Value.ToShortDateString());

                    Reports.Promet report = new Reports.Promet();

                    _crystalHelper.ReportSource = report;

                    _crystalHelper.DataSource = dsReports;

                    _crystalHelper.Open();

                    frmReports previewForm = new frmReports(_crystalHelper);
                    previewForm.ShowDialog();

                    this.Cursor = Cursors.Default;   
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Greška!", MessageBoxButtons.OK);
                }
                finally
                {
                    this.Close();
                    this.Cursor = Cursors.Default;
                }
            }
            if (vrstaRpt == "ulazIzlaz")
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    dsReports = new DataSetReports();

                    Dictionary<string, object> dc = new Dictionary<string, object>();
                    dc.Add("odDatuma", datumOd);
                    dc.Add("doDatuma", datumDo);

                    MySql_class.FillDSreport("sp_PregledUlazIzlaz", dsReports.UlazIzlaz, datumOd, datumDo);//treba proslijediti dc

                    _crystalHelper.SetParameter("NazivUstanove", MySql_class.Instance.Konfiguracija["NazivUstanove"]);
                    _crystalHelper.SetParameter("AdresaUstanove", MySql_class.Instance.Konfiguracija["AdresaUstanove"]);
                    _crystalHelper.SetParameter("odDatuma", dtpOd.Value.ToShortDateString());
                    _crystalHelper.SetParameter("doDatuma", dtpDo.Value.ToShortDateString());

                    Reports.UlazIzlaz report = new Reports.UlazIzlaz();

                    _crystalHelper.ReportSource = report;

                    _crystalHelper.DataSource = dsReports;

                    _crystalHelper.Open();

                    frmReports previewForm = new frmReports(_crystalHelper);
                    previewForm.ShowDialog();

                    this.Cursor = Cursors.Default;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Greška!", MessageBoxButtons.OK);
                }
                finally
                {
                    this.Close();
                    this.Cursor = Cursors.Default;
                }
            }

            if (vrstaRpt == "kartice")
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    dsReports = new DataSetReports();

                    Dictionary<string, object> dc = new Dictionary<string, object>();
                    dc.Add("odDatuma", datumOd);
                    dc.Add("doDatuma", datumDo);

                    if (cbAktivneKartice.Checked == true)
                        MySql_class.FillDSreport("sp_PregledKarticaAktivne", dsReports.Kartice, datumOd, datumDo);//treba proslijediti dc
                    else
                        MySql_class.FillDSreport("sp_PregledKartica", dsReports.Kartice, datumOd, datumDo);

                    _crystalHelper.SetParameter("NazivUstanove", MySql_class.Instance.Konfiguracija["NazivUstanove"]);
                    _crystalHelper.SetParameter("AdresaUstanove", MySql_class.Instance.Konfiguracija["AdresaUstanove"]);
                    _crystalHelper.SetParameter("odDatuma", dtpOd.Value.ToShortDateString());
                    _crystalHelper.SetParameter("doDatuma", dtpDo.Value.ToShortDateString());

                    Reports.Kartice report = new Reports.Kartice();

                    _crystalHelper.ReportSource = report;

                    _crystalHelper.DataSource = dsReports;

                    _crystalHelper.Open();

                    frmReports previewForm = new frmReports(_crystalHelper);
                    previewForm.ShowDialog();

                    this.Cursor = Cursors.Default;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Greška!", MessageBoxButtons.OK);
                }
                finally
                {
                    this.Close();
                    this.Cursor = Cursors.Default;
                }
            }

            if (vrstaRpt == "karticeDana")
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    dsReports = new DataSetReports();

                    Dictionary<string, object> dc = new Dictionary<string, object>();
                    dc.Add("odDatuma", datumOd);
                    dc.Add("doDatuma", datumDo);

                    if(cbAktivneKartice.Checked==true)
                        MySql_class.FillDSreport("sp_PregledKarticeDanaAktivne", dsReports.Kartice, datumOd, datumDo);//treba proslijediti dc
                    else
                        MySql_class.FillDSreport("sp_PregledKarticeDana", dsReports.Kartice, datumOd, datumDo);

                    _crystalHelper.SetParameter("NazivUstanove", MySql_class.Instance.Konfiguracija["NazivUstanove"]);
                    _crystalHelper.SetParameter("AdresaUstanove", MySql_class.Instance.Konfiguracija["AdresaUstanove"]);
                    //_crystalHelper.SetParameter("odDatuma", dtpOd.Value.ToShortDateString());
                    //_crystalHelper.SetParameter("doDatuma", dtpDo.Value.ToShortDateString());

                    Reports.KarticeDana report = new Reports.KarticeDana();

                    _crystalHelper.ReportSource = report;

                    _crystalHelper.DataSource = dsReports;

                    _crystalHelper.Open();

                    frmReports previewForm = new frmReports(_crystalHelper);
                    previewForm.ShowDialog();

                    this.Cursor = Cursors.Default;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Greška!", MessageBoxButtons.OK);
                }
                finally
                {
                    this.Close();
                    this.Cursor = Cursors.Default;
                }
            }

            if (vrstaRpt == "evidencija")
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    dsReports = new DataSetReports();

                    Dictionary<string, object> dc = new Dictionary<string, object>();
                    dc.Add("odDatuma", datumOd);
                    dc.Add("doDatuma", datumDo);

                    MySql_class.FillDSreport("sp_PregledEvidencije", dsReports.Evidencija, datumOd, datumDo);//treba proslijediti dc

                    _crystalHelper.SetParameter("NazivUstanove", MySql_class.Instance.Konfiguracija["NazivUstanove"]);
                    _crystalHelper.SetParameter("AdresaUstanove", MySql_class.Instance.Konfiguracija["AdresaUstanove"]);
                    _crystalHelper.SetParameter("odDatuma", dtpOd.Value.ToShortDateString());
                    _crystalHelper.SetParameter("doDatuma", dtpDo.Value.ToShortDateString());

                    Reports.Evidencija report = new Reports.Evidencija();

                    _crystalHelper.ReportSource = report;

                    _crystalHelper.DataSource = dsReports;

                    _crystalHelper.Open();

                    frmReports previewForm = new frmReports(_crystalHelper);
                    previewForm.ShowDialog();

                    this.Cursor = Cursors.Default;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Greška!", MessageBoxButtons.OK);
                }
                finally
                {
                    this.Close();
                    this.Cursor = Cursors.Default;
                }
            }

            if (vrstaRpt == "POSpromet")
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    DataTable dt = new DataTable();

                    if(cbAktivneKartice.Checked==false)
                        MySql_class.FillPOSpromet("sp_PregledPrometaPOS", dt, datumOd, datumDo);
                    else
                        MySql_class.FillPOSpromet("sp_PregledPrometaPOSsve", dt, datumOd, datumDo);

                    if (MySql_class.Instance.Konfiguracija["TermalniPOS"] == "0")
                        if (!Racun.POSpromet(dt, datumOd, datumDo))
                            MessageBox.Show("POS printer nije uključen.",
                            "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    if (MySql_class.Instance.Konfiguracija["TermalniPOS"] == "1")
                        if (!Racun.TermalPromet(dt, datumOd, datumDo, ref m_Printer))
                            MessageBox.Show("Termalni printer nije uključen.",
                            "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    this.Cursor = Cursors.Default;
                }
                catch (Exception ex)
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show(ex.Message, "Greška!", MessageBoxButtons.OK);
                }
                finally
                {
                    this.Close();
                    this.Cursor = Cursors.Default;
                }
            }

        }

        private void frmPeriod_Load(object sender, EventArgs e)
        {
            btnOK.Focus();
            if (vrstaRpt == "kartice")
            {
                dtpOd.Text = "1.1." + MySql_class.Instance.Konfiguracija["Godina"].ToString();
                dtpDo.Text = "31.12." + MySql_class.Instance.Konfiguracija["Godina"].ToString();
                cbAktivneKartice.Visible = true;   
            }
            if (vrstaRpt == "karticeDana")
            {
                dtpDo.Enabled = false;
                dtpOd.Enabled = false;
                cbAktivneKartice.Visible = true;
            }
            if (vrstaRpt == "POSpromet")
            {
                cbAktivneKartice.Text = "Svi operateri";
                cbAktivneKartice.Visible = true;
            }

        }
    }
}
