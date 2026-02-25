using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pool_Club
{
    public partial class frmName : Form
    {
        public frmName()
        {
            InitializeComponent();
        }

        public delegate string DataBack(string name);
        public event DataBack SendName;


        private void richTextBox1_Validating(object sender, CancelEventArgs e)
        {
            if(rtbName.Text == "")
            {
                MessageBox.Show("Please enter a name.");
                e.Cancel = true;
            }
        }

        private void btnSetName_Click(object sender, EventArgs e)
        {
            if(!(ValidateChildren()))
            { return; }
            if(SendName != null)
            {
                SendName(rtbName.Text);
                this.Close();
            }

        }
    }
}
