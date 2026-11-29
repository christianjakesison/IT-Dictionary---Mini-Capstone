using MongoDB.Driver;

namespace ITDictionary
{
    public partial class LoginForm : Form
    {
        private readonly bool forAdmin;

        public string LoggedInUsername { get; private set; } = "";

        private IMongoCollection<Admin> Accounts => forAdmin ? Database.Admins : Database.Users;

        public LoginForm(bool forAdmin)
        {
            InitializeComponent();
            this.forAdmin = forAdmin;
            FullScreenHelper.MakeFullScreen(this);

            if (forAdmin)
            {
                Text = "Admin Login";
                lblSubtitle.Text = "Log in as Admin to manage terms";
                btnBack.Text = "Back to Dictionary";
            }
            else
            {
                Text = "User Login - IT Dictionary";
                lblSubtitle.Text = "Log in to start exploring IT terms";
                btnBack.Text = "Exit";
                StartPosition = FormStartPosition.CenterScreen;
            }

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
                MessageBox.Show("Please enter your username and password.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var account = Accounts.Find(a => a.Username == username).FirstOrDefault();

            if (account == null || !PasswordHelper.Verify(password, account.Salt, account.PasswordHash))
            {
                MessageBox.Show("Invalid username or password.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            LoggedInUsername = account.Username;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void OpenRegister()
        {
            using var register = new RegisterForm(forAdmin);
            register.ShowDialog(this);
            txtPassword.Clear();
            txtUsername.Focus();
        }
    }
}