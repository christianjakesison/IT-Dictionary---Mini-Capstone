using MongoDB.Driver;

namespace ITDictionary
{
    public partial class RegisterForm : Form
    {
        public string CreatedUsername { get; private set; } = "";

        public RegisterForm()
        {
            InitializeComponent();
            FullScreenHelper.MakeFullScreen(this);

            Text = "Create Account - IT Dictionary";
            lblSubtitle.Text = "Register to start using IT Dictionary";

            txtNewUsername.MaxLength = PasswordHelper.MaxUsername;
            txtNewPassword.MaxLength = PasswordHelper.MaxPassword;
            txtConfirmPassword.MaxLength = PasswordHelper.MaxPassword;

            txtNewUsername.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !PasswordHelper.IsUsernameChar(e.KeyChar))
                    e.Handled = true;
            };

            txtNewPassword.TextChanged += (s, e) => UpdatePasswordChecks();
            txtConfirmPassword.TextChanged += (s, e) => UpdatePasswordChecks();
            txtNewUsername.TextChanged += (s, e) => UpdateCreateButton();
            chkAccept.CheckedChanged += (s, e) => UpdateCreateButton();

            chkShowPassword.CheckedChanged += (s, e) =>
            {
                bool hide = !chkShowPassword.Checked;
                txtNewPassword.UseSystemPasswordChar = hide;
                txtConfirmPassword.UseSystemPasswordChar = hide;
            };

            lnkTerms.LinkClicked += (s, e) => ShowTerms();
            btnCreate.Click += (s, e) => CreateAccount();
            btnCancel.Click += (s, e) => Close();

            UpdatePasswordChecks();
        }

        private void UpdatePasswordChecks()
        {
            string p = txtNewPassword.Text;
            string nl = Environment.NewLine;

            bool typing = p != "";
            lblStrengthTitle.Visible = typing;
            pnlStrengthBar.Visible = typing;
            lblStrength.Visible = typing;
            lblRequirements.Visible = typing;

            lblRequirements.Text =
                Check(PasswordHelper.HasMinLength(p)) + "8 to 20 characters" + nl +
                Check(PasswordHelper.HasUpper(p)) + "Uppercase letter (A-Z)" + nl +
                Check(PasswordHelper.HasLower(p)) + "Lowercase letter (a-z)" + nl +
                Check(PasswordHelper.HasNumber(p)) + "Number (0-9)" + nl +
                Check(PasswordHelper.HasSpecial(p)) + "Special character (!@#$%)";

            int score = PasswordHelper.Score(p);
            Color color;

            if (score == 5)
            {
                lblStrength.Text = "Strong";
                color = Color.SeaGreen;
            }
            else if (score >= 3)
            {
                lblStrength.Text = "Medium";
                color = Color.Orange;
            }
            else
            {
                lblStrength.Text = "Weak";
                color = Color.Red;
            }

            lblStrength.ForeColor = color;
            pnlStrengthFill.BackColor = color;
            pnlStrengthFill.Width = Math.Max(1, pnlStrengthBar.Width * score / 5);
            lblRequirements.ForeColor = score == 5 ? Color.SeaGreen : Color.DimGray;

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
                lblMatch.ForeColor = Color.Red;
            }

            UpdateCreateButton();
        }

        private static string Check(bool ok) => ok ? "✔  " : "✖  ";

        private void UpdateCreateButton()
        {
            bool ready = txtNewUsername.Text.Trim() != ""
                && PasswordHelper.IsStrong(txtNewPassword.Text)
                && txtNewPassword.Text == txtConfirmPassword.Text
                && chkAccept.Checked;

            btnCreate.Enabled = ready;
            btnCreate.BackColor = ready ? Color.SeaGreen : Color.DarkGray;
        }

        private void ShowTerms()
        {
            MessageBox.Show(
                "IT Dictionary - Terms and Conditions\n\n" +
                "1. This account is for using the IT Dictionary only.\n" +
                "2. Do not share your username and password with others.\n" +
                "3. Use the system responsibly.\n" +
                "4. Your password is stored securely in hashed form.\n" +
                "5. The developers may remove accounts that misuse the system.",
                "Terms and Conditions", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CreateAccount()
        {
            string username = txtNewUsername.Text.Trim();
            string password = txtNewPassword.Text;

            if (!PasswordHelper.IsValidUsername(username))
            {
                MessageBox.Show(
                    $"Username must be {PasswordHelper.MinUsername} to {PasswordHelper.MaxUsername} characters long " +
                    "and can only contain letters, numbers, and underscore (_).",
                    "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewUsername.Focus();
                return;
            }

            bool taken = Database.Users.Find(u => u.Username == username).Any()
                      || Database.Admins.Find(a => a.Username == username).Any();
            if (taken)
            {
                MessageBox.Show("This username is already taken. Please choose another one.", "Create Account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewUsername.Focus();
                return;
            }

            string salt = PasswordHelper.CreateSalt();
            Database.Users.InsertOne(new Admin
            {
                Username = username,
                Salt = salt,
                PasswordHash = PasswordHelper.Hash(password, salt)
            });

            CreatedUsername = username;
            MessageBox.Show("Account created successfully! Welcome to IT Dictionary.", "Create Account",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}