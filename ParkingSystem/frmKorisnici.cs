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
    public partial class frmKorisnici : Form
    {
        private DataTable dt = null;

        public frmKorisnici()
        {
            InitializeComponent();
        }

        private void btnNoviUnos_Click(object sender, EventArgs e)
        {
            txtIme.Text = "";
            txtPrezime.Text = "";
            txtKorisnik.Text = "";
            txtLozinka.Text = "";
            txtIme.Focus();
            cbAktivan.Checked = true;
            btnUnesi.Enabled = true;
            lblID.Visible = false;
            btnIzmjeni.Enabled = false;
            lblID.Text = "";
            txtKorisnik.Enabled = true;
            txtLozinka.Enabled = true;
            lblStara.Visible = false;
            lblNova.Visible = false;
            txtLozinkaStara.Visible = false;
            txtLozinkaNova.Visible = false;
            txtLozinka.Enabled = true;
        }

        private void btnUnesi_Click(object sender, EventArgs e)
        {
            lblID.Visible = false;
            lblID.Text = "";
            if (txtIme.Text == "" || txtPrezime.Text == "" || txtKorisnik.Text == "" || txtLozinka.Text == "")
            {
                MessageBox.Show("Niste upisali sve potrebne podatke!", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (MySql_class.InsertKorisnik(txtIme.Text.Trim(), txtPrezime.Text.Trim(), txtKorisnik.Text.Trim(), txtLozinka.Text.Trim(), cbAdmin.Checked, cbAktivan.Checked))
                    MessageBox.Show("Korisnik je uspješno spašen!", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Korisnik nije spašen!", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);

                RefreshTable();
                txtIme.Text = "";
                txtPrezime.Text = "";
                txtKorisnik.Text = "";
                txtLozinka.Text = "";
                cbAktivan.Checked = false;
                btnUnesi.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private void btnIzmjeni_Click(object sender, EventArgs e)
        {
            btnUnesi.Enabled = false;
            if (txtIme.Text == "" || txtPrezime.Text == "" || txtKorisnik.Text == "" || txtLozinkaNova.Text == "" || txtLozinkaStara.Text == "")
            {
                MessageBox.Show("Niste upisali sve potrebne podatke!", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtLozinka.Text != txtLozinkaStara.Text)
            {
                MessageBox.Show("Lozinka stara nije ispravna!", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int id = int.Parse(lblID.Text);
                if(id<=0)
                {
                    MessageBox.Show("Nije označen korisnik za izmjenu!", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if(MySql_class.UpdateKorisnik(id, txtIme.Text.Trim(), txtPrezime.Text.Trim(), txtKorisnik.Text.Trim(), txtLozinkaNova.Text.Trim(), cbAdmin.Checked, cbAktivan.Checked))
                    MessageBox.Show("Korisnik je uspješno izmjenjen!", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Izmjene nisu spašene!", "Upozorenje!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);

                lblID.Visible = false;
                lblID.Text = "";
                btnIzmjeni.Enabled = false;
                lblStara.Visible = false;
                lblNova.Visible = false;
                txtLozinkaStara.Visible = false;
                txtLozinkaNova.Visible = false;
                txtLozinkaStara.Text = "";
                txtLozinkaNova.Text = "";
                RefreshTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private void dgvKorisnici_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            btnUnesi.Enabled = false;
            lblID.Visible = true;
            btnIzmjeni.Enabled = true;
            txtKorisnik.Enabled = false;
            lblStara.Visible = true;
            lblNova.Visible = true;
            txtLozinkaStara.Visible = true;
            txtLozinkaNova.Visible = true;
            txtLozinka.Enabled = false;

            try
            {
                txtIme.Text = dgvKorisnici.CurrentRow.Cells["Ime"].Value.ToString();
                txtPrezime.Text = dgvKorisnici.CurrentRow.Cells["Prezime"].Value.ToString();
                txtKorisnik.Text = dgvKorisnici.CurrentRow.Cells["Korisnik"].Value.ToString();
                txtLozinka.Text = dgvKorisnici.CurrentRow.Cells["Lozinka"].Value.ToString();
                txtLozinkaStara.Text = txtLozinka.Text;
                txtLozinkaNova.Text = txtLozinka.Text;
                txtLozinkaStara.Enabled = false;
                lblID.Text = dgvKorisnici.CurrentRow.Cells["ID"].Value.ToString();
                
                if (dgvKorisnici.CurrentRow.Cells["Admin"].Value.ToString() == "1")
                    cbAdmin.Checked = true;
                else
                    cbAdmin.Checked = false;

                if (dgvKorisnici.CurrentRow.Cells["Aktivan"].Value.ToString() == "1")
                    cbAktivan.Checked = true;
                else
                    cbAktivan.Checked = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }

        }

        private void frmKorisnici_Load(object sender, EventArgs e)
        {          
            lblID.Visible = false;
            RefreshTable();
        }

        private void RefreshTable()
        {
            try
            {
                dt = new DataTable();
                MySql_class.FillDataTable(dt, "sp_PregledKorisnika");
                dgvKorisnici.DataSource = null;
                dgvKorisnici.DataSource = dt;
                dgvKorisnici.Columns["Lozinka"].Visible = false;
                dgvKorisnici.Columns["ID"].Visible = false;
                dgvKorisnici.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private void txtLozinkaNova_Enter(object sender, EventArgs e)
        {
            txtLozinkaStara.Enabled = true;
            txtLozinkaStara.Text = "";
            txtLozinkaNova.Text = "";
        }
    }
}
