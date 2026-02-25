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
    public partial class frmReservations : Form
    {
        public frmReservations()
        {
            InitializeComponent();
        }
        private string FilterColumn = "";
        DataView dv = new DataView();
        private void RefreshdgvReservations()
        {
            dv = clsReservation.GetAllReservations().DefaultView.ToTable(false, "ReserveID", "ReserveDate", "ReserveTimeMinutes",
                "Amount", "UserName", "TableNumber", "TableType").DefaultView;
            if (dv != null)
            {
                dgvReservations.DataSource = dv;
                lbRecordsCount.Text = dgvReservations.Rows.Count.ToString();
            }


        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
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
                case "Reserve ID":
                    FilterColumn = "ReserveID";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;






            }


        }

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            if (tbFilter.Text.Trim() == "")
            {
                RefreshdgvReservations();
                return;
            }


            if (FilterColumn == "ReserveID")
            {

                dv.RowFilter = string.Format("[{0}] =  {1}", FilterColumn, tbFilter.Text.Trim());
            }
            else
            {
                dv.RowFilter = string.Format("[{0}] LIKE  '{1}%'", FilterColumn, tbFilter.Text.Trim());
            }
            dgvReservations.DataSource = dv;
            lbRecordsCount.Text = dgvReservations.Rows.Count.ToString();
        }

        private void tbFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (FilterColumn == "ReserveID" || FilterColumn == "Phone")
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





      


        

       

       
        

        private void frmReservations_Load(object sender, EventArgs e)
        {
            RefreshdgvReservations();
            if (dgvReservations.Rows.Count > 0)
            {

                dgvReservations.Columns[0].HeaderText = "Reserve ID";
                dgvReservations.Columns[0].Width = 100;

                dgvReservations.Columns[1].HeaderText = "Reserve Date";
                dgvReservations.Columns[1].Width = 100;

                dgvReservations.Columns[2].HeaderText = "Reserve Time Minutes";
                dgvReservations.Columns[2].Width = 100;

                dgvReservations.Columns[3].HeaderText = "Amount";
                dgvReservations.Columns[3].Width = 100;



                dgvReservations.Columns[4].HeaderText = "User Name";
                dgvReservations.Columns[4].Width = 100;

                dgvReservations.Columns[5].HeaderText = "Table Number";
                dgvReservations.Columns[5].Width = 50;

                dgvReservations.Columns[6].HeaderText = "Table Type";
                dgvReservations.Columns[6].Width = 90;


            }
            //cbFilterBy.SelectedIndex = 0;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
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
                case "Reserve ID":
                    FilterColumn = "ReserveID";
                    break;
                case "Reserve Time":
                    FilterColumn = "ReserveTimeMinutes";
                    break;
                case "Amount":
                    FilterColumn = "Amount";
                    break;
                case "Table Type":
                    FilterColumn = "TableType";
                    break;

                case "Table Number":
                    FilterColumn = "TableNumber";
                    break;

                case "Username":
                    FilterColumn = "Username";
                    break;


            }
        }

        private void tbFilter_TextChanged_1(object sender, EventArgs e)
        {
            if (tbFilter.Text.Trim() == "")
            {
                RefreshdgvReservations();
                return;
            }


            if (FilterColumn == "ReserveID" || FilterColumn == "TableNumber" || FilterColumn == "TableType" || FilterColumn == "ReserveTimeMinutes" || FilterColumn == "Amount")
            {

                dv.RowFilter = string.Format("[{0}] =  {1}", FilterColumn, tbFilter.Text.Trim());
            }
            else
            {
                dv.RowFilter = string.Format("[{0}] LIKE  '{1}%'", FilterColumn, tbFilter.Text.Trim());
            }
            dgvReservations.DataSource = dv;
            lbRecordsCount.Text = dgvReservations.Rows.Count.ToString();
        }

        private void tbFilter_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (FilterColumn == "ReserveID" || FilterColumn == "TableNumber" || FilterColumn == "TableType" || FilterColumn == "ReserveTimeMinutes" || FilterColumn == "Amount")
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != (char)Keys.Enter)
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
    }
}


