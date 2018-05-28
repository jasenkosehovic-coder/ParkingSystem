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
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtKorisnik.Text) || String.IsNullOrEmpty(txtLozinka.Text))
            {
                MessageBox.Show("Podaci nisu ispravno uneseni!", "Upozorenje!",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtKorisnik.Text = "";
                txtLozinka.Text = "";
                txtKorisnik.Focus();
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;
                int Prijavljen = 0;
                int id = 0;
                id = MySql_class.Validate(txtKorisnik.Text, txtLozinka.Text, ref Prijavljen);

                if (id == 0)
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Došlo je do greške prilikom prijavljivanja korisnika!",
                        "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (id == -1)
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Korisnik ne postoji. Pokušajte ponovo!",
                        "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtKorisnik.Text = "";
                    txtLozinka.Text = "";
                    txtKorisnik.Focus();
                    return;
                }
                else if (Prijavljen >= 3)
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Korisnik je već prijavljen na tri mašine,\nne možete se više logovati\nsa istom šifrom!",
                        "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtKorisnik.Text = "";
                    txtLozinka.Text = "";
                    txtKorisnik.Focus();
                    return;
                }
                MySql_class.Instance.LoadKonfiguracija();
                this.Cursor = Cursors.Default;
                this.DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message);
            }    
        }

        private void txtKorisnik_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Application.Exit();
            if (e.KeyCode == Keys.Enter)
                txtLozinka.Focus();
        }

        private void txtLozinka_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnOK_Click(sender, e);
            if (e.KeyCode == Keys.Escape)
                Application.Exit();
        }
    }
}
