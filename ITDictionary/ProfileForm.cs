using MongoDB.Driver;
using System.Drawing.Drawing2D;

namespace ITDictionary
{
    public class ProfileForm : Form
    {
        private static readonly Color Bg = Color.FromArgb(232, 241, 252);
        private static readonly Color BarColor = Color.FromArgb(12, 45, 100);
        private static readonly Color TitleColor = Color.FromArgb(15, 30, 80);
        private static readonly Color TextColor = Color.FromArgb(90, 100, 120);
        private static readonly Color OnBlue = Color.FromArgb(200, 220, 250);

        private readonly string username;

        public ProfileForm(string username)
        {
            this.username = username;

            Text = "IT Dictionary - My Profile";
            BackColor = Bg;
            Font = new Font("Segoe UI", 9);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1000, 700);
            WindowState = FormWindowState.Maximized;

            var user = Database.Users.Find(u => u.Username == username).FirstOrDefault();
            int favorites = user?.Favorites.Count ?? 0;
            int recent = user?.RecentlyViewed.Count ?? 0;
            long totalTerms = Database.Terms.CountDocuments(FilterDefinition<Term>.Empty);
            string since = user != null ? user.CreatedAt.ToLocalTime().ToString("MMMM d, yyyy") : "-";

            var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40, 30, 40, 30), BackColor = Bg };
            Controls.Add(content);
            Controls.Add(BuildTopBar());

            content.Controls.Add(BuildActions());
            content.Controls.Add(Spacer(25));
            content.Controls.Add(BuildStats(favorites, recent, totalTerms));
            content.Controls.Add(Spacer(25));
            content.Controls.Add(BuildProfileCard(since));
        }

        private Control BuildTopBar()
        {
            var bar = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = BarColor };

            var btnBack = new Button
            {
                Text = "← Back to Home",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.RoyalBlue,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 40),
                Location = new Point(30, 15),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => Close();

            var title = new Label
            {
                Text = "MY PROFILE",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(255, 18)
            };

            bar.Controls.AddRange(new Control[] { btnBack, title });
            return bar;
        }

        private Control BuildProfileCard(string since)
        {
            var card = new GradientPanel
            {
                Dock = DockStyle.Top,
                Height = 210,
                TopColor = Color.FromArgb(10, 45, 105),
                BottomColor = Color.FromArgb(0, 105, 190),
                Border = Color.FromArgb(0, 90, 170),
                Radius = 18,
                BackColor = Bg
            };

            var avatar = new Label
            {
                Text = username.Length > 0 ? username.Substring(0, 1).ToUpper() : "?",
                Font = new Font("Segoe UI", 34, FontStyle.Bold),
                ForeColor = Color.RoyalBlue,
                BackColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(130, 130),
                Location = new Point(40, 40)
            };
            var circle = new GraphicsPath();
            circle.AddEllipse(0, 0, 130, 130);
            avatar.Region = new Region(circle);

            var name = new Label { Text = username, Font = new Font("Segoe UI", 26, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, AutoSize = true, Location = new Point(195, 38) };
            var role = new Label { Text = "USER ACCOUNT", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.SeaGreen, AutoSize = true, Padding = new Padding(8, 4, 8, 4), Location = new Point(200, 112) };
            var member = new Label { Text = "Member since " + since, Font = new Font("Segoe UI", 12), ForeColor = OnBlue, BackColor = Color.Transparent, AutoSize = true, Location = new Point(200, 150) };

            card.Controls.AddRange(new Control[] { avatar, name, role, member });
            return card;
        }

        private Control BuildStats(int favorites, int recent, long totalTerms)
        {
            var grid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 170, ColumnCount = 3, RowCount = 1, BackColor = Bg };
            for (int i = 0; i < 3; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            grid.Controls.Add(StatCard(favorites.ToString(), "Favorite terms", Color.FromArgb(230, 170, 30)), 0, 0);
            grid.Controls.Add(StatCard(recent.ToString(), "Recently viewed terms", Color.FromArgb(40, 170, 140)), 1, 0);
            grid.Controls.Add(StatCard(totalTerms.ToString(), "IT terms available", Color.RoyalBlue), 2, 0);

            return grid;
        }

        private Control StatCard(string value, string caption, Color accent)
        {
            var card = new GradientPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 20, 0),
                TopColor = Color.White,
                BottomColor = Color.FromArgb(246, 249, 255),
                Border = Color.FromArgb(190, 205, 230),
                Radius = 16,
                BackColor = Bg
            };

            var bar = new Panel { BackColor = accent, Location = new Point(28, 30), Size = new Size(6, 100) };
            var lblValue = new Label { Text = value, Font = new Font("Segoe UI", 32, FontStyle.Bold), ForeColor = TitleColor, BackColor = Color.Transparent, AutoSize = true, Location = new Point(50, 18) };
            var lblCaption = new Label { Text = caption, Font = new Font("Segoe UI", 12), ForeColor = TextColor, BackColor = Color.Transparent, AutoSize = true, Location = new Point(55, 105) };

            card.Controls.AddRange(new Control[] { bar, lblValue, lblCaption });
            return card;
        }

        private Control BuildActions()
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Bg };

            var btnChange = new Button
            {
                Text = "Change Password",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.RoyalBlue,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(250, 50),
                Location = new Point(0, 10),
                Cursor = Cursors.Hand
            };
            btnChange.FlatAppearance.BorderSize = 0;
            btnChange.Click += (s, e) => ChangePassword();

            panel.Controls.Add(btnChange);
            return panel;
        }

        private static Control Spacer(int height) => new Panel { Dock = DockStyle.Top, Height = height, BackColor = Bg };

        private void ChangePassword()
        {
            using var form = new ChangePasswordForm(username);
            form.ShowDialog(this);
        }
    }
}