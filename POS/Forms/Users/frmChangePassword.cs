using POS_Business.Security.Users;
using POS_Business.Services;
using POS_Business.Validations;
using System;
using System.Windows.Forms;

namespace POS.Users
{
    public partial class frmChangePassword : Form
    {
        private UserDto _user;
        public int userID = -1;
        private IUserService _userService;

        public frmChangePassword(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {

            _user = _userService.GetUserByID(userID);
            if (_user == null)
            {
                this.userID = -1;
                ResetUserInfo();
                MessageBox.Show("لا يوجد مستخدم برقم المستخدم = " + _user.UserID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
                _FillUserInfo();

        }

        private void _FillUserInfo()
        {
            userID = _user.UserID;
            lblUserID.Text = _user.UserID.ToString();
            lblFullName.Text = _user.FullName;
            lblUsername.Text = _user.Username;
            lblPhone.Text = _user.Phone;
            lblEmail.Text = _user.Email;

            lblAddress.Text = _user.Address;
            lblRoleName.Text = _user.Role.RoleName;

        }

        public void ResetUserInfo()
        {
            userID = -1;
            lblUserID.Text = "N/A";
            lblFullName.Text = "[????]";
            lblUsername.Text = "[????]";
            lblPhone.Text = "[????]";
            lblEmail.Text = "[????]";
            lblAddress.Text = "[????]";
            lblRoleName.Text = "[????]";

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


            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("كلمة المرور ولا تمطابق حاول مجددا",
                   "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                bool success = _userService.ChangePassword(userID, txtCrruentPassword.Text, txtNewPassword.Text);

                if (success)
                {
                    btnSave.Enabled = false;
                    MessageBox.Show("تم حفظ كلمة المرور بنجاح.", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("خطأ: لم يتم حفظ البيانات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            catch (ValidationException ex)
            {
                MessageBox.Show(string.Join("\n", ex.Errors), "خطأ في البيانات");
            }
        }

        private void txtCrruentPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
           
            if (string.IsNullOrEmpty(txtCrruentPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCrruentPassword, "كلمة المرور لا يمكن أن تكون فارغة");
            }
            else
                errorProvider1.SetError(txtCrruentPassword, null);

        }

        private void txtNewPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNewPassword, "كلمة المرور لا يمكن أن تكون فارغة");
            }
            else
                errorProvider1.SetError(txtNewPassword, null);

        }

        private void txtConfirmPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "كلمة المرور لا يمكن أن تكون فارغة");
            }
            else
                errorProvider1.SetError(txtConfirmPassword, null);
        }
    }
}
