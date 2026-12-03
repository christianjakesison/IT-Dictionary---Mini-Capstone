using MongoDB.Driver;

namespace ITDictionary
{
    public partial class ChangePasswordForm : Form
    {
        private readonly string username;

        public ChangePasswordForm(string username)
        {
            InitializeComponent();
            this.username = username;
            FullScreenHelper.MakeFullScreen(this);

            txtCurrentPassword.MaxLength = PasswordHelper.MaxPassword;
            txtNewPassword.MaxLength = PasswordHelper.MaxPassword;
            txtConfirmPassword.MaxLength = PasswordHelper.MaxPassword;

            txtNewPassword.TextChanged += (s, e) => UpdateChecks();
            txtConfirmPassword.TextChanged += (s, e) => UpdateChecks();
            txtCurrentPassword.TextChanged += (s, e) => UpdateSaveButton();

            chkShowPassword.CheckedChanged += (s, e) =>
            {
                bool hide = !chkShowPassword.Checked;
                txtCurrentPassword.UseSystemPasswordChar = hide;
                txtNewPassword.UseSystemPasswordChar = hide;
                txtConfirmPassword.UseSystemPasswordChar = hide;
            };

            btnSave.Click += (s, e) => SavePassword();
            btnCancel.Click += (s, e) => Close();
            AcceptButton = btnSave;

            UpdateChecks();
        }

        private void UpdateChecks()
        {
            string p = txtNewPassword.Text;
            string nl = Environment.NewLine;
            int score = PasswordHelper.Score(p);

            string strength = score == 5 ? "Strong" : score >= 3 ? "Medium" : "Weak";

            lblRequirements.Visible = p != "";
            lblRequirements.Text =
                "Strength: " + strength + nl +
                Check(PasswordHelper.HasMinLength(p)) + "8 to 20 characters" + nl +
                Check(PasswordHelper.HasUpper(p)) + "Uppercase letter (A-Z)" + nl +
                Check(PasswordHelper.HasLower(p)) + "Lowercase letter (a-z)" + nl +
                Check(PasswordHelper.HasNumber(p)) + "Number (0-9)" + nl +
                Check(PasswordHelper.HasSpecial(p)) + "Special character (!@#$%)";
            lblRequirements.ForeColor = score == 5 ? Color.SeaGreen : score >= 3 ? Color.DarkOrange : Color.Crimson;

            if (txtConfirmPassword.Text == "")
            {
                lblMatch.Text = "";
            }
            else if (txtConfirmPassword.Text == p)
            {
                lblMatch.Text = "✔ Passwords match";
                lblMatch.ForeColor = Color.SeaGreen;
            }
            else
            {
                lblMatch.Text = "✖ Passwords do not match";
                lblMatch.ForeColor = Color.Crimson;
            }

            UpdateSaveButton();
        }

        private static string Check(bool ok) => ok ? "✔  " : "✖  ";

        private void UpdateSaveButton()
        {
            bool ready = txtCurrentPassword.Text != ""
                && PasswordHelper.IsStrong(txtNewPassword.Text)
                && txtNewPassword.Text == txtConfirmPassword.Text;

            btnSave.Enabled = ready;
            btnSave.BackColor = ready ? Color.SeaGreen : Color.DarkGray;
        }

        private void SavePassword()
        {
            var user = Database.Users.Find(u => u.Username == username).FirstOrDefault();
            if (user == null)
            {
                MessageBox.Show("Account not found.", "Change Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!PasswordHelper.Verify(txtCurrentPassword.Text, user.Salt, user.PasswordHash))
            {
                MessageBox.Show("Your current password is incorrect.", "Change Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCurrentPassword.Clear();
                txtCurrentPassword.Focus();
                return;
            }

            if (txtNewPassword.Text == txtCurrentPassword.Text)
            {
                MessageBox.Show("Your new password must be different from your current password.", "Change Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string salt = PasswordHelper.CreateSalt();
            Database.Users.UpdateOne(u => u.Username == username,
                Builders<Admin>.Update
                    .Set(u => u.Salt, salt)
                    .Set(u => u.PasswordHash, PasswordHelper.Hash(txtNewPassword.Text, salt)));

            MessageBox.Show("Your password has been changed successfully!", "Change Password",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}