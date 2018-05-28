using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ParkingSystem.parkingDataSetTableAdapters;

namespace ParkingSystem
{
    public partial class frmAdmin : Form
    {
        konfiguracijaTableAdapter data = null;
        parkingDataSet.konfiguracijaDataTable table = null;

        public frmAdmin()
        {
            InitializeComponent();
        }

        private void frmAdmin_Load(object sender, EventArgs e)
        {
            data = new konfiguracijaTableAdapter();
            table = new parkingDataSet.konfiguracijaDataTable();
            bindingSource1.DataSource = data.GetData();
            dgvKonfiguracija.DataSource = bindingSource1;
            //table = (parkingDataSet.konfiguracijaDataTable)bindingSource1.DataSource;
            dgvKonfiguracija.Columns[0].ReadOnly = true;
        }

        private void frmAdmin_FormClosed(object sender, FormClosedEventArgs e)
        {
            //jasenko dodati update tabele
            //table = (parkingDataSet.konfiguracijaDataTable)bindingSource1.DataSource;
            //data.Update(table);
        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in this.dgvKonfiguracija.Rows)
                {
                    MySql_class.UpdateKonfiguracija(row.Cells["Name"].Value.ToString().Trim(), row.Cells["Value"].Value.ToString().Trim());
                }
                MySql_class.Instance.LoadKonfiguracija();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

    }
}
