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
    public partial class frmKartice : Form
    {
        string uslov = "";
        int dana = 0;
        public frmKartice()
        {
            InitializeComponent();            
        }

        public frmKartice(string _uslov)
        {
            uslov = _uslov;
            InitializeComponent();
        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (txtAddBarkod.Text == String.Empty)
            {
                txtAddBarkod.Focus();
                return;
            }
            //kartice za holiday sa greskom
            if (txtAddBarkod.Text.Contains("20152015"))
                txtAddBarkod.Text = txtAddBarkod.Text.Substring(4);
            
            if (uslov == "add")
            if (rbDana.Checked == true)
            {
                if (txtDana.Text == String.Empty)
                {
                    txtDana.Focus();
                    return;
                }
                int.TryParse(txtDana.Text, out dana);

                if (dana <= 0)
                {
                    txtDana.Focus();
                    return;
                }
            }
            try
            {
                if (uslov == "delete")
                {
                    if (!MySql_class.DeleteKartica(txtAddBarkod.Text))
                        MessageBox.Show("Katrica nije izbrisana.", "Greška!!!");
                }
                if (uslov == "add")
                {
                    if(rbDoDatuma.Checked==true)
                        if (!MySql_class.InsertKartica(txtAddBarkod.Text, dtpVaziDo.Value.Date, txtTablice.Text))
                        MessageBox.Show("Katrica nije unesena.", "Greška!!!");
                    if (rbDana.Checked == true)
                    {
                        if (!MySql_class.InsertKarticaDana(txtAddBarkod.Text, dana, txtTablice.Text))
                            MessageBox.Show("Katrica nije unesena.", "Greška!!!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
            
            this.Close();
        }

        private void frmKartice_Load(object sender, EventArgs e)
        {
            txtAddBarkod.Focus();
            if (uslov == "delete")
            {
                lblBarkod.Text = "Brisati barkod kartice:";
                dtpVaziDo.Visible = false;
                lblVaziDo.Visible = false;
                txtTablice.Visible = false;
                lblTablica.Visible = false;
                rbDana.Visible = false;
                rbDoDatuma.Visible = false;
                txtDana.Visible = false;
            }
            if (uslov == "add")
                rbDoDatuma_CheckedChanged(sender, e);
        }

        private void rbDoDatuma_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDoDatuma.Checked == true)
            {
                dtpVaziDo.Enabled = true;
                dtpVaziDo.Focus();
                txtDana.Enabled = false;

            }
            if (rbDana.Checked == true)
            {
                txtDana.Enabled = true;
                txtDana.Focus();
                dtpVaziDo.Enabled = false;
            }
        }

        private void dtpVaziDo_Enter(object sender, EventArgs e)
        {
            dtpVaziDo.Focus();
        }

        private void txtDana_Enter(object sender, EventArgs e)
        {
            txtDana.Focus();
        }
    }
}
