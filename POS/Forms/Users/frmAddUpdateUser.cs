using POS.Helpers;
using POS_Business.Interfaces;
using POS_Business.Security.Users;
using POS_Business.Services;
using POS_Business.Validations;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace POS.Forms
{
    public partial class frmAddUpdateUser : Form
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        public enum enMode { AddNew = 0, Update = 1 };
        public int userID = -1;
        public UserDto _user;
        public enMode Mode;

        public frmAddUpdateUser(IUserService userService,
            IRoleService roleService)
        {
            InitializeComponent();
            _userService = userService;
            _roleService = roleService;
            Mode = enMode.AddNew;
        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            _FillRolesInComoboBox();
            cmbRole.SelectedIndex = 1;
            llRemoveImage.Visible = false;

            if (Mode == enMode.Update)
                _FillUserInof();

        }

        private void _FillRolesInComoboBox()
        {
            DataTable dtRoles = _roleService.GetAllRoles();

            foreach (DataRow row in dtRoles.Rows)
            {
                cmbRole.Items.Add(row["RoleName"]);
            }

        }

        private void _FillUserInof()
        {
            _user = _userService.GetUserByID(userID);

            if (_user == null)
            {
                MessageBox.Show("لا يوجد مستخدم بالرقم = " + userID, "المستخدم غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            this.Text = "تعديل بيانات المستخدم";
            //the following code will not be executed if the user was not found
            txtFullName.Text = _user.FullName;
            txtUserName.Text = _user.Username;
            txtPhone.Text = _user.Phone;
            txtEmail.Text = _user.Email;
            txtAddress.Text = _user.Address;
            txtEmail.Text = _user.Email;
            cmbRole.SelectedIndex = cmbRole.FindString(_user.Role.RoleName);
            checkbIsActive.Checked = _user.IsActive;

            txtPassword.Text = "0000";
            txtPassword.Enabled = false;
            txtConfirmPassword.Text = "0000";
            txtConfirmPassword.Enabled = false;

            //load user image incase it was set.
            if (!string.IsNullOrEmpty(_user.ImagePath))
            {
                pbUserImage.ImageLocation = _user.ImagePath;
                pbUserImage.Image = Image.FromFile(pbUserImage.ImageLocation);
            }
            //hide/show the remove linke incase there is no image for the user.
            llRemoveImage.Visible = (_user.ImagePath != null);

        }

        private bool _HandleUserImage()
        {

            //this procedure will handle the user image,
            //it will take care of deleting the old image from the folder
            //in case the image changed. and it will rename the new image with guid and 
            // place it in the images folder.


            //_user.ImagePath contains the old Image, we check if it changed then we copy the new image
            if (_user.ImagePath != pbUserImage.ImageLocation)
            {
                if (!string.IsNullOrEmpty(_user.ImagePath))
                {
                    //first we delete the old image from the folder in case there is any.

                    try
                    {
                        File.Delete(_user.ImagePath);
                    }
                    catch (IOException)
                    {
                        // We could not delete the file.
                        //log it later   
                    }
                }

                if (pbUserImage.ImageLocation != null)
                {
                    //then we copy the new image to the image folder after we rename it
                    string SourceImageFile = pbUserImage.ImageLocation.ToString();

                    if (Util.CopyUserImage(ref SourceImageFile))
                    {
                        pbUserImage.ImageLocation = SourceImageFile;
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

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("بعض الحقول غير صالحة! ضع مؤشر الفأرة فوق الأيقونة الحمراء",
                    "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_HandleUserImage())
                return;


            CreateUserDto createUserDto = new CreateUserDto
            {
                UserID = _user.UserID,
                FullName = txtFullName.Text.Trim(),
                Username = txtUserName.Text.Trim(),
                Password = txtPassword.Text,
                Phone = txtPhone.Text,
                Email = txtEmail.Text,
                Address = txtAddress.Text.Trim(),
                ImagePath = pbUserImage.ImageLocation,
                IsActive = checkbIsActive.Checked,
                RoleID = _roleService.GetByRoleName(cmbRole.Text).RoleID
            };

            try
            {
                bool success = false;
                if (Mode == enMode.Update)
                    success = _userService.UpdateUser(createUserDto);
                else
                    success = _userService.AddUser(createUserDto);


                if (success)
                {
                    btnSave.Enabled = false;
                    MessageBox.Show("تم حفظ البيانات بنجاح.", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("خطأ: لم يتم حفظ البيانات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (ValidationException ex)
            {
                MessageBox.Show(string.Join("\n", ex.Errors), "خطأ في البيانات");
            }


        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            //no need to validate the email incase it's empty.
            if (txtEmail.Text.Trim() == "")
                return;

            //validate email format
            if (!Validatoin.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "صيغة البريد الإلكتروني غير صحيحة!");
            }
            else
            {
                errorProvider1.SetError(txtEmail, null);
            }

        }

        private void ValidateEmptyTestBox(object sender, CancelEventArgs e)
        {

            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "هذا الحقل مطلوب!");
            }
            else
            {
                errorProvider1.SetError(Temp, null);
            }

        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "كلمة المرور لا يمكن أن تكون فارغة");
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);
            }

        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {

            if (txtPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "تأكيد كلمة المرور لا يطابق كلمة المرور!");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, null);
            }

        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            llRemoveImage.Visible = false;
            pbUserImage.ImageLocation = null;

        }

        private void llOpenFileDialog_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "ملفات الصور|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                pbUserImage.Load(selectedFilePath);
                llRemoveImage.Visible = true;
                // ...
            }

        }


    }
}
