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
    public partial class frmWaitMessage : Form
    {
        string poruka = "";

        public frmWaitMessage()
        {
            InitializeComponent();
        }
        public frmWaitMessage(string _poruka)
        {
            poruka = _poruka;
            InitializeComponent();
        }
        
        private void frmWaitMessage_Load(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            label1.Text = poruka;
            NativeMethods.BlockInput(true);
            timer1.Interval = int.Parse(MySql_class.Instance.Konfiguracija["RampaVrijeme"].ToString());
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            NativeMethods.BlockInput(false);
            this.Cursor = Cursors.Default;
            this.Close();
        }

        public partial class NativeMethods
        {

            /// Return Type: BOOL->int
            ///fBlockIt: BOOL->int
            [System.Runtime.InteropServices.DllImportAttribute("user32.dll", EntryPoint = "BlockInput")]
            [return: System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.Bool)]
            public static extern bool BlockInput([System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.Bool)] bool fBlockIt);

        }
    }
}
