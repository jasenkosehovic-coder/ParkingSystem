using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ParkingSystem.Reports;
using CrystalDecisions.CrystalReports.Engine;
using CrystalLibrary;
using CrystalDecisions.Shared;

namespace ParkingSystem
{
    public partial class frmReports : Form
    {
        //Promet report = new Promet();//dinamički report kreirati
        CrystalHelper _crystalHelper = null;
        ReportDocument rpt = new ReportDocument();

        public frmReports()
        {
            InitializeComponent();
        }
        public frmReports(DataSetReports dsReports)
        {
            InitializeComponent();
            this.Cursor = Cursors.WaitCursor;
            //report.SetDataSource(dsReports.Tables["Promet"]);//dinamički promet poslati
        }
        public frmReports(CrystalHelper ch)
        {
            InitializeComponent();
            crystalReportViewer1.ReportSource = ch.ReportSource;
            _crystalHelper = ch;
            rpt = ch.ReportSource;
        }

        private void frmReports_Load(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
            //crystalReportViewer1.ReportSource = report;
            //crystalReportViewer1.Refresh();
        }

        private void frmReports_FormClosed(object sender, FormClosedEventArgs e)
        {
            _crystalHelper.Close();
        }

        private void frmReports_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4 && _crystalHelper != null)
                _crystalHelper.Print();
            else if (e.KeyCode == Keys.Escape)
                this.Close();
        }
    }
}
