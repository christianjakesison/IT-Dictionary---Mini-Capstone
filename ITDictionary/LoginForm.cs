using MongoDB.Driver;

namespace ITDictionary
{
    public partial class LoginForm : Form
    {
        public string LoggedInUsername { get; private set; } = "";
        public bool IsAdmin { get; private set; } = false;

        public LoginForm()
        {
            InitializeComponent();
            FullScreenHelper.MakeFullScreen(this);

            Text = "Login - IT Dictionary";
            lblSubtitle.Text = "Log in to start exploring IT terms";
            btnBack.Text = "Exit";

            txtUsername.MaxLength = PasswordHelper.MaxUsername;
            txtPassword.MaxLength = PasswordHelper.MaxPassword;

            chkShowPassword.CheckedChanged += (s, e) =>
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

            btnLogin.Click += (s, e) => Login();
            btnBack.Click += (s, e) => Close();
            lnkCreateAccount.LinkClicked += (s, e) => OpenRegister();

            AcceptButton = btnLogin;
        }

        private void Login()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter your username and password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var admin = Database.Admins.Find(a => a.Username == username).FirstOrDefault();
            var user = admin == null ? Database.Users.Find(u => u.Username == username).FirstOrDefault() : null;
            var account = admin ?? user;

            if (account == null)
            {
                MessageBox.Show("Invalid username.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Focus();
                txtUsername.SelectAll();
                return;
            }

            if (!PasswordHelper.Verify(password, account.Salt, account.PasswordHash))
            {
                MessageBox.Show("Incorrect password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            LoggedInUsername = account.Username;
            IsAdmin = admin != null;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void OpenRegister()
        {
            using var register = new RegisterForm();
            if (register.ShowDialog(this) == DialogResult.OK)
            {
                LoggedInUsername = register.CreatedUsername;
                IsAdmin = false;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            txtPassword.Clear();
            txtUsername.Focus();
        }
    }
}