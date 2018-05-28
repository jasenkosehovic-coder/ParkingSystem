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
    public partial class frmKomentar : Form
    {
        int RacunID;
        public frmKomentar(int _RacunID)
        {
            InitializeComponent();
            RacunID = _RacunID;
            txtKomentar.Focus();
        }
        public frmKomentar()
        {
            InitializeComponent();
            txtKomentar.Focus();
        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!MySql_class.SaveKomentar(txtKomentar.Text.Trim(), RacunID))
            {
                MessageBox.Show("Komentar nije spašen!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
            }
            else
                this.DialogResult = DialogResult.OK;

            this.Close();
        }

        private void frmKomentar_Load(object sender, EventArgs e)
        {
            txtKomentar.Focus();
        }
    }
}
