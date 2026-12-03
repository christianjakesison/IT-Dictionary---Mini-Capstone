namespace ITDictionary
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (!Database.CanConnect())
            {
                var answer = MessageBox.Show(
                    "Cannot connect to the database.\n\nPlease make sure MongoDB is running, then click Retry.",
                    "IT Dictionary", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (answer == DialogResult.Cancel)
                    return;
            }

            Database.EnsureDefaultAdmin();

            while (true)
            {
                using var login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK)
                    return;

                bool loggedOut;

                if (login.IsAdmin)
                {
                    using var admin = new AdminForm(login.LoggedInUsername);
                    Application.Run(admin);
                    loggedOut = admin.LoggedOut;
                }
                else
                {
                    using var home = new HomeForm(login.LoggedInUsername);
                    Application.Run(home);
                    loggedOut = home.LoggedOut;
                }

                if (!loggedOut)
                    return;
            }
        }
    }
}