using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ParkingSystem
{
    public partial class frmInfo : Form
    {
        public frmInfo()
        {
            InitializeComponent();
        }

        private void frmInfo_Load(object sender, EventArgs e)
        {
            txtInfo.Text = "Programsko rješenje za informacion podršku naplati parkinga.\n\n\nProgramski kod je u 100%" +
            " vlasništvu IT Team-a i ne smije se bez znanja vlasnika kopirati.\n\n\nIT Team ne preuzima nikakvu " +
            "odgovornost za pogrešne podatke koji su nastali kao posljedica pogrešnih unosa ili pogrešne " +
            "interpretacija programa.";
        }
    }
}
