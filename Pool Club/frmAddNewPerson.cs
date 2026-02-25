using businessLayer;
using GeneralClassesLibrary1;
using Pool_Club.Properties;
using PoolClubBusinessLayer;
using PoolClubDataAcces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pool_Club
{
    public partial class frmAddEditPerson : Form
    {
        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;
        enum enMode { AddNew = 1, Edit = 2 }
        enMode Mode = enMode.AddNew;
        int _PersonID = -1;
        clsPerson person = new clsPerson();
        public frmAddEditPerson()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }

        public frmAddEditPerson(int PersonID)
        {
            InitializeComponent();
            this._PersonID = PersonID;
            Mode = enMode.Edit;
            Text = "Edit Person";
            lbFormTitle.Text = "Edit Person : " + PersonID.ToString();


        }
        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {

        }
        private void HandelImage()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pbPersonalImage.ImageLocation = ofd.FileName;
                lbRemoveImage.Visible = true;
                lbSetImage.Visible = false;
            }
        }
        private void LoadPersonInfo()
        {

            dtpDatePfBirth.MaxDate = DateTime.Now.AddYears(-18);
            if (Mode == enMode.AddNew)
            {
                Text = "Add New Person";
                rbMale.Checked = true;
                pbPersonalImage.Image = Resources.Male_512;
                cbNationality.Text = "Jordan";
                return;
            }

            Text = "Edit Person";
            person = clsPerson.Find(this._PersonID);
            if (person == null)
            {
                MessageBox.Show("Person not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
            lbPersonID.Text = person.PersonID.ToString();
            tbNationalNo.Text = person.NationalNO;
            tbFirstName.Text = person.FirstName;
            tbSecondName.Text = person.SecondName;
            tbThirdName.Text = person.ThirdName;
            tbLastName.Text = person.LastName;
            dtpDatePfBirth.Text = person.DateOfBirth.ToShortDateString();
            rtbAdress.Text = person.Adress;
            tbPhone.Text = person.Phone;
            tbEmail.Text = person.Email;

            rbMale.Checked = person.Gender == 0;
            if (!rbMale.Checked)
            {
                rbFemale.Checked = true;
            }
            cbNationality.SelectedIndex = person.CountryInfo.CountryID - 1;

            if (File.Exists(person.ImagePath))
            {

                pbPersonalImage.Image = Image.FromFile(person.ImagePath);
            }

            lbRemoveImage.Visible = (!clsValidation.IsEmptyOrNull(person.ImagePath));
            lbSetImage.Visible = (clsValidation.IsEmptyOrNull(person.ImagePath));
            btnSave.Enabled = true;















        }
        private void FillNationalities()
        {
            DataTable dt = clsCountry.GetAllCountries();
            if (dt == null)
            {
                MessageBox.Show("Error in loading countries", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            cbNationality.DataSource = dt;
            cbNationality.DisplayMember = "CountryName";
            cbNationality.ValueMember = "CountryID";
            cbNationality.SelectedIndex =0;
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

      

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

  

      

        private void tbNationalNo_Leave(object sender, EventArgs e)
        {

        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            pbPersonalImage.Image = Resources.Male_512;
        }

      

        private void tbEmail_TextChanged(object sender, EventArgs e)
        {

        }



       

        private void lbSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            HandelImage();
        }

        private void FillPersonObject()
        {

            person.FirstName = tbFirstName.Text;
            person.SecondName = tbSecondName.Text;
            person.ThirdName = tbThirdName.Text;
            person.LastName = tbLastName.Text;
            person.NationalNO = tbNationalNo.Text;
            person.Phone = tbPhone.Text;
            person.Email = tbEmail.Text;
            person.Adress = rtbAdress.Text;
            person.DateOfBirth = dtpDatePfBirth.Value;
            person.Gender = Convert.ToSByte((rbMale.Checked) ? 0 : 1);
            person.NationalityCountryID = cbNationality.SelectedIndex + 1;




        }





        private bool _HandlePersonImage()
        {

            //this procedure will handle the person image,
            //it will take care of deleting the old image from the folder
            //in case the image changed. and it will rename the new image with guid and 
            // place it in the images folder.


            //_Person.ImagePath contains the old Image, we check if it changed then we copy the new image
            if (person.ImagePath != pbPersonalImage.ImageLocation)
            {
                if (person.ImagePath != "")
                {
                    //first we delete the old image from the folder in case there is any.

                    try
                    {
                        File.Delete(person.ImagePath);
                    }
                    catch (IOException)
                    {
                        // We could not delete the file.
                        //log it later   
                    }
                }

                if (pbPersonalImage.ImageLocation != null)
                {
                    //then we copy the new image to the image folder after we rename it
                    string SourceImageFile = pbPersonalImage.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile, "C:\\PoolClub-Personal-Images\\\""))
                    {
                        pbPersonalImage.ImageLocation = SourceImageFile;
                        person.ImagePath = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }


            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Please Fill All Required Fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillPersonObject();
            _HandlePersonImage();
            if (person.Save())
            {
                lbPersonID.Text = person.PersonID.ToString();
                MessageBox.Show("Person Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Text = "Edit Person ";
                lbFormTitle.Text = "Edit Person : " + person.PersonID.ToString();
                Mode = enMode.Edit;
                DataBack?.Invoke(this, person.PersonID);
            }


        }

     
        private void frmAddEditPerson_Load_2(object sender, EventArgs e)
        {
            FillNationalities();
            LoadPersonInfo();
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            pbPersonalImage.Image = Resources.Female_512;
        }

        private void rbMale_CheckedChanged_1(object sender, EventArgs e)
        {
            pbPersonalImage.Image = Resources.Male_512;
            pbPersonalImage.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void tbFirstName_Validating_1(object sender, CancelEventArgs e)
        {
            if (tbFirstName.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbFirstName, "First Name is required");
                e.Cancel = true;

            }
            else
            {
                errorProvider1.SetError(tbFirstName, "");
            }
        }

        private void tbSecondName_Validating_1(object sender, CancelEventArgs e)
        {
            if (tbSecondName.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbSecondName, "Second Name is required");
                e.Cancel = true;

            }
            else
            {
                errorProvider1.SetError(tbSecondName, "");
            }
        }

        private void tbThirdName_Validating_1(object sender, CancelEventArgs e)
        {

            if (tbThirdName.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbThirdName, "Third Name is required");
                e.Cancel = true;

            }
            else
            {
                errorProvider1.SetError(tbThirdName, "");
            }
        }

        private void tbLastName_Validating_1(object sender, CancelEventArgs e)
        {
            if (tbLastName.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbLastName, "Last Name is required");
                e.Cancel = true;

            }
            else
            {
                errorProvider1.SetError(tbLastName, "");
            }
        }

        private void tbNationalNo_Validating_1(object sender, CancelEventArgs e)
        {
            if ((Mode == enMode.AddNew) && (clsPerson.IsPersonExist(tbNationalNo.Text)))
            {
                errorProvider1.SetError(tbNationalNo, "National No Already Used Chose Another One!");
                e.Cancel = true;

            }
            if (tbNationalNo.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbNationalNo, "National No is required!");
                e.Cancel = true;


            }

            else
            {
                errorProvider1.SetError(tbNationalNo, "");
            }
        }

        private void tbEmail_Validating_1(object sender, CancelEventArgs e)
        {
            if (!clsValidation.IsEmpty(tbEmail.Text))
            {

                if (!clsValidation.IsValidEmail(tbEmail.Text))
                {
                    errorProvider1.SetError(tbEmail, "Invalid Email");
                    e.Cancel = true;

                }
                else
                {
                    errorProvider1.SetError(tbEmail, "");
                }
            }
        }

        private void tbPhone_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back;
        }

        private void tbPhone_Validating_1(object sender, CancelEventArgs e)
        {
            if (clsValidation.IsEmpty(tbPhone.Text))
            {
                errorProvider1.SetError(tbPhone, "Phone is required");
                e.Cancel = true;

            }
            else
            {

                errorProvider1.SetError(tbPhone, "");
            }
        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void tbLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbNationality_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lbSetImage_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            HandelImage();
        }

        private void lbRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonalImage.Image = null;
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Please Fill All Required Fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillPersonObject();
            _HandlePersonImage();
            if (person.Save())
            {
                lbPersonID.Text = person.PersonID.ToString();
                MessageBox.Show("Person Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Text = "Edit Person ";
                lbFormTitle.Text = "Edit Person : " + person.PersonID.ToString();
                Mode = enMode.Edit;
                DataBack?.Invoke(this, person.PersonID);
            }

        }

        private void dtpDatePfBirth_ValueChanged(object sender, EventArgs e)
        {
            person.DateOfBirth = Convert.ToDateTime( dtpDatePfBirth.Value.ToShortDateString());
        }
    }
}
