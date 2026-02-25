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

namespace Pool_Club
{
    public partial class frmUsersList : Form
    {
        public frmUsersList()
        {
            InitializeComponent();
            cbActive.Visible = false;
        }


        private string FilterColumn = "";
        DataView dv = new DataView();
        private void RefreshdgvUsers()
        {
            dv = clsUser.GetAllUsers().DefaultView.ToTable(false, "UserID", "FullName",
                "UserName", "IsActive").DefaultView;
            if (dv != null)
            {
                dgvUsersList.DataSource = dv;
                lbRecordsCount.Text = dgvUsersList.Rows.Count.ToString();
            }


        }


      


        

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            if (tbFilter.Text.Trim() == "")
            {
                RefreshdgvUsers();
                return;
            }


            if (FilterColumn == "UserID" || FilterColumn == "PersonID")
            {

                dv.RowFilter = string.Format("[{0}] =  {1}", FilterColumn, tbFilter.Text.Trim());
            }

            else
            {
                dv.RowFilter = string.Format("[{0}] LIKE  '{1}%'", FilterColumn, tbFilter.Text.Trim());
            }
            dgvUsersList.DataSource = dv;
            lbRecordsCount.Text = dgvUsersList.Rows.Count.ToString();
        }

        private void tbFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (FilterColumn == "UserID" || FilterColumn == "PersonID")
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != (char)Keys.Enter)
                {
                    e.Handled = true;
                }
            }
            else if (FilterColumn != "UserName")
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


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        //private void button1_Click(object sender, EventArgs e)
        //{
        //    frmAddEditUser frm = new frmAddEditUser();
        //    frm.ShowDialog();
        //    RefreshdgvUsers();

        //}

        //private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmAddEditUser frm = new frmAddEditUser();
        //    frm.ShowDialog();
        //    RefreshdgvUsers();
        //}

        //private void editToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmAddEditUser frm = new frmAddEditUser((int)dgvUsersList.CurrentRow.Cells[0].Value);
        //    frm.ShowDialog();
        //    RefreshdgvUsers();
        //}

        //private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmUserDetails frm = new frmUserDetails((int)dgvUsersList.CurrentRow.Cells[1].Value);
        //    frm.ShowDialog();
        //}

        //private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmChangePassword frm = new frmChangePassword((int)dgvUsersList.CurrentRow.Cells[0].Value);
        //    frm.ShowDialog();
        //}

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this user?", "Delete User", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            if (clsUser.DeleteUser((int)dgvUsersList.CurrentRow.Cells[0].Value))
            {
                MessageBox.Show("User deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshdgvUsers();
            }
            else
            {
                MessageBox.Show("Error deleting user", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmUsersList_Load(object sender, EventArgs e)
        {
            RefreshdgvUsers();
            if (dgvUsersList.Rows.Count > 0)
            {

                dgvUsersList.Columns[0].HeaderText = "User ID";
                dgvUsersList.Columns[0].Width = 50;


                dgvUsersList.Columns[1].HeaderText = "Full Name";
                dgvUsersList.Columns[1].Width = 300;

                dgvUsersList.Columns[2].HeaderText = "Username";
                dgvUsersList.Columns[2].Width = 150;

                dgvUsersList.Columns[3].HeaderText = "Is Active";
                dgvUsersList.Columns[3].Width = 80;



            }
            cbFilterBy.SelectedIndex = 0;
        }

        private void cbActive_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbActive.SelectedIndex == 0)
            {
                dv.RowFilter = string.Format("[{0}] =  1 ", FilterColumn, tbFilter.Text.Trim());
            }
            else
            {
                dv.RowFilter = string.Format("[{0}] =  0 ", FilterColumn, tbFilter.Text.Trim());
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
            {
                tbFilter.Visible = false;
                cbActive.Visible = false;
            }
            else if (cbFilterBy.SelectedIndex == 5)
            {
                tbFilter.Visible = false;
                cbActive.Visible = true;
            }
            else
            {
                cbActive.Visible = false;
                tbFilter.Visible = true;
                tbFilter.Text = "";
                tbFilter.Focus();
            }
            switch (cbFilterBy.Text)
            {
                case "User ID":
                    FilterColumn = "UserID";
                    break;
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Username":
                    FilterColumn = "UserName";
                    break;

                case "Is Active":
                    FilterColumn = "IsActive";
                    break;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

