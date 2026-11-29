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

            while (true)
            {
                using var login = new LoginForm(false);
                if (login.ShowDialog() != DialogResult.OK)
                    return;

                using var home = new HomeForm(login.LoggedInUsername);
                Application.Run(home);

                if (!home.LoggedOut)
                    return;
            }
        }
    }
}