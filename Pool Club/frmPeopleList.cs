using PoolClubBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PresintationLayer;

namespace Pool_Club
{
    public partial class frmPeopleList : Form
    {
        public frmPeopleList()
        {
            InitializeComponent();
        }

        private string FilterColumn = "";
        DataView dv = new DataView();
        private void RefreshdgvPeople()
        {
            dv = clsPerson.GetAllPeople().DefaultView.ToTable(false, "PersonID", "NationalNo", "FirstName",
                "SecondName", "THirdName", "LastName", "DateOfBirth", "Gendor", "Address",
                "Phone", "Email", "CountryName").DefaultView;
            if (dv != null)
            {
                dgvPeopleList.DataSource = dv;
                lbRecordsCount.Text = dgvPeopleList.Rows.Count.ToString();
            }


        }



      

    

      



       

        

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
            frm.ShowDialog();
            RefreshdgvPeople();
        }

        //private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmPersonDetails frm = new frmPersonDetails((int)dgvPeopleList.CurrentRow.Cells[0].Value);
        //    frm.ShowDialog();
        //}

       

        private void frmPeopleList_Load_1(object sender, EventArgs e)
        {

            RefreshdgvPeople();
            if (dgvPeopleList.Rows.Count > 0)
            {

                dgvPeopleList.Columns[0].HeaderText = "Person ID";
                dgvPeopleList.Columns[0].Width = 50;

                dgvPeopleList.Columns[1].HeaderText = "National No";
                dgvPeopleList.Columns[1].Width = 70;

                dgvPeopleList.Columns[2].HeaderText = "First Name";
                dgvPeopleList.Columns[2].Width = 70;

                dgvPeopleList.Columns[3].HeaderText = "Second Name";
                dgvPeopleList.Columns[3].Width = 100;

                dgvPeopleList.Columns[4].HeaderText = "Third Name";
                dgvPeopleList.Columns[4].Width = 100;

                dgvPeopleList.Columns[5].HeaderText = "Last Name";
                dgvPeopleList.Columns[5].Width = 100;

                dgvPeopleList.Columns[6].HeaderText = "Date Of Birth";
                dgvPeopleList.Columns[6].Width = 100;

                dgvPeopleList.Columns[7].HeaderText = "Gender";
                dgvPeopleList.Columns[7].Width = 50;

                dgvPeopleList.Columns[8].HeaderText = "Address";
                dgvPeopleList.Columns[8].Width = 100;

                dgvPeopleList.Columns[9].HeaderText = "Phone";
                dgvPeopleList.Columns[9].Width = 100;

                dgvPeopleList.Columns[10].HeaderText = "Email";
                dgvPeopleList.Columns[10].Width = 100;

                dgvPeopleList.Columns[11].HeaderText = "Country";
                dgvPeopleList.Columns[11].Width = 80;

            }
            cbFilterBy.SelectedIndex = 0;

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
            { tbFilter.Visible = false; }
            else
            {

                tbFilter.Visible = true;
                tbFilter.Text = "";
                tbFilter.Focus();
            }
            switch (cbFilterBy.Text)
            {
                case "First Name":
                    FilterColumn = "FirstName";
                    break;
                case "Second Name":
                    FilterColumn = "SecondName";
                    break;
                case "Third Name":
                    FilterColumn = "ThirdName";
                    break;
                case "Last Name":
                    FilterColumn = "LastName";
                    break;

                case "Gender":
                    FilterColumn = "GendorCaption";
                    break;

                case "Phone":
                    FilterColumn = "Phone";
                    break;
                case "Email":
                    FilterColumn = "Email";
                    break;
                case "Country":
                    FilterColumn = "CountryName";
                    break;
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;

            }
        }

        private void tbFilter_TextChanged_1(object sender, EventArgs e)
        {
            if (tbFilter.Text.Trim() == "")
            {
                RefreshdgvPeople();
                return;
            }


            if (FilterColumn == "PersonID")
            {

                dv.RowFilter = string.Format("[{0}] =  {1}", FilterColumn, tbFilter.Text.Trim());
            }
            else
            {
                dv.RowFilter = string.Format("[{0}] LIKE  '{1}%'", FilterColumn, tbFilter.Text.Trim());
            }
            dgvPeopleList.DataSource = dv;
            lbRecordsCount.Text = dgvPeopleList.Rows.Count.ToString();
        }

        private void tbFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (FilterColumn == "PersonID" || FilterColumn == "Phone")
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != (char)Keys.Enter)
                {
                    e.Handled = true;
                }
            }
            else if (FilterColumn != "NationalNo")
            {
                if (!char.IsLetter(e.KeyChar) && (e.KeyChar != (char)Keys.Back))
                {
                    e.Handled = true;
                }
            }
            else
            {
                if (!char.IsLetterOrDigit(e.KeyChar) && (e.KeyChar != (char)Keys.Back))
                {
                    e.Handled = true;
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            frmAddEditPerson frmAddEditPerson = new frmAddEditPerson();
            frmAddEditPerson.ShowDialog();
            RefreshdgvPeople();
        }

        private void deleteToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (clsPerson.DeletePerson((int)dgvPeopleList.CurrentRow.Cells[0].Value))
            {
                MessageBox.Show("Person Deleted Successfully", "Person Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshdgvPeople();
            }
            else
            {
                MessageBox.Show("Error Deleting Person Cause there is Data Depending on this Record", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void perToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson((int)dgvPeopleList.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshdgvPeople();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
