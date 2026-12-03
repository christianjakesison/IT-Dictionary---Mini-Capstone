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
            string since = user != null ? user.CreatedAt.ToLocalTime().ToString("MMMM d, yyyy") : "-";

            var results = Database.QuizResults.Find(r => r.Username == username)
                .SortByDescending(r => r.TakenAt).ToList();
            int taken = results.Count;
            string best = taken > 0 ? $"{results.Max(r => r.Score)}/{results.First().Total}" : "-";
            string average = taken > 0 ? $"{results.Average(r => r.Score * 100.0 / Math.Max(1, r.Total)):0}%" : "-";

            var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40, 25, 40, 25), BackColor = Bg };
            Controls.Add(content);
            Controls.Add(BuildTopBar());

            content.Controls.Add(BuildBottom(results, user?.Favorites ?? new List<string>()));
            content.Controls.Add(Spacer(20));
            content.Controls.Add(BuildStats(favorites, recent, taken, best, average));
            content.Controls.Add(Spacer(20));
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
                Height = 200,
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

            var btnChange = new Button
            {
                Text = "Change Password",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.RoyalBlue,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(220, 48),
                Cursor = Cursors.Hand
            };
            btnChange.FlatAppearance.BorderSize = 0;
            btnChange.Click += (s, e) => ChangePassword();

            card.Controls.AddRange(new Control[] { avatar, name, role, member, btnChange });
            card.Resize += (s, e) => btnChange.Location = new Point(card.Width - btnChange.Width - 40, (card.Height - btnChange.Height) / 2);
            return card;
        }

        private Control BuildStats(int favorites, int recent, int taken, string best, string average)
        {
            var grid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 150, ColumnCount = 5, RowCount = 1, BackColor = Bg };
            for (int i = 0; i < 5; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            grid.Controls.Add(StatCard(favorites.ToString(), "Favorite terms", Color.FromArgb(230, 170, 30)), 0, 0);
            grid.Controls.Add(StatCard(recent.ToString(), "Recently viewed", Color.FromArgb(40, 170, 140)), 1, 0);
            grid.Controls.Add(StatCard(taken.ToString(), "Quizzes taken", Color.FromArgb(170, 90, 230)), 2, 0);
            grid.Controls.Add(StatCard(best, "Best quiz score", Color.RoyalBlue), 3, 0);
            grid.Controls.Add(StatCard(average, "Average score", Color.SeaGreen), 4, 0);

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

            var bar = new Panel { BackColor = accent, Location = new Point(24, 28), Size = new Size(6, 90) };
            var lblValue = new Label { Text = value, Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = TitleColor, BackColor = Color.Transparent, AutoSize = true, Location = new Point(42, 18) };
            var lblCaption = new Label { Text = caption, Font = new Font("Segoe UI", 11.5f), ForeColor = TextColor, BackColor = Color.Transparent, AutoSize = true, Location = new Point(47, 92) };

            card.Controls.AddRange(new Control[] { bar, lblValue, lblCaption });
            return card;
        }

        private Control BuildBottom(List<QuizResult> results, List<string> favoriteIds)
        {
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Bg };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var history = CreateTable("Date Taken", "Score", "Percent", "Result");
            foreach (var r in results)
            {
                double percent = r.Score * 100.0 / Math.Max(1, r.Total);
                string remark = percent == 100 ? "Perfect" : percent >= 80 ? "Excellent" : percent >= 50 ? "Good" : "Keep learning";
                int row = history.Rows.Add(r.TakenAt.ToLocalTime().ToString("MMM d, yyyy  h:mm tt"), $"{r.Score}/{r.Total}", $"{percent:0}%", remark);
                history.Rows[row].Cells[3].Style.ForeColor = percent >= 80 ? Color.SeaGreen : percent >= 50 ? Color.DarkGoldenrod : Color.Crimson;
                history.Rows[row].Cells[3].Style.SelectionForeColor = history.Rows[row].Cells[3].Style.ForeColor;
            }

            var favorites = CreateTable("Word", "Category");
            if (favoriteIds.Count > 0)
            {
                var terms = Database.Terms.Find(Builders<Term>.Filter.In(t => t.Id, favoriteIds)).ToList()
                    .OrderBy(t => t.Word, StringComparer.OrdinalIgnoreCase);
                foreach (var t in terms)
                    favorites.Rows.Add(t.Word, t.Category);
            }

            grid.Controls.Add(CreateTableCard("Quiz History", results.Count == 0 ? "No quizzes yet. Open the Quiz module to start." : $"{results.Count} quiz(zes) taken", history, new Padding(0, 0, 10, 0)), 0, 0);
            grid.Controls.Add(CreateTableCard("My Favorite Terms", favoriteIds.Count == 0 ? "No favorites yet." : $"{favorites.Rows.Count} saved term(s)", favorites, new Padding(10, 0, 0, 0)), 1, 0);

            return grid;
        }

        private Control CreateTableCard(string title, string subtitle, DataGridView table, Padding margin)
        {
            var card = new GradientPanel
            {
                Dock = DockStyle.Fill,
                Margin = margin,
                Padding = new Padding(22, 78, 22, 22),
                TopColor = Color.White,
                BottomColor = Color.White,
                Border = Color.FromArgb(190, 205, 230),
                Radius = 16,
                BackColor = Bg
            };

            card.Controls.Add(table);
            card.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = TitleColor, BackColor = Color.Transparent, AutoSize = true, Location = new Point(20, 14) });
            card.Controls.Add(new Label { Text = subtitle, Font = new Font("Segoe UI", 10.5f), ForeColor = TextColor, BackColor = Color.Transparent, AutoSize = true, Location = new Point(23, 46) });

            return card;
        }

        private static DataGridView CreateTable(params string[] columns)
        {
            var table = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeColumns = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ScrollBars = ScrollBars.Vertical,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(225, 232, 242),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            };

            table.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 241, 252);
            table.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(15, 30, 80);
            table.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            table.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 241, 252);
            table.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            table.DefaultCellStyle.ForeColor = Color.FromArgb(40, 50, 70);
            table.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 245, 252);
            table.DefaultCellStyle.SelectionForeColor = Color.Black;
            table.RowTemplate.Height = 34;

            foreach (var c in columns)
                table.Columns.Add(c.Replace(" ", ""), c);
            foreach (DataGridViewColumn column in table.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;

            return table;
        }

        private static Control Spacer(int height) => new Panel { Dock = DockStyle.Top, Height = height, BackColor = Bg };

        private void ChangePassword()
        {
            using var form = new ChangePasswordForm(username);
            form.ShowDialog(this);
        }
    }
}