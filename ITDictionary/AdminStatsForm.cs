using MongoDB.Driver;

namespace ITDictionary
{
    public class AdminStatsForm : Form
    {
        private static readonly Color Bg = Color.FromArgb(232, 241, 252);
        private static readonly Color BarColor = Color.FromArgb(12, 45, 100);
        private static readonly Color TitleColor = Color.FromArgb(15, 30, 80);
        private static readonly Color TextColor = Color.FromArgb(90, 100, 120);

        private static readonly Color[] Palette =
        {
            Color.RoyalBlue, Color.FromArgb(40, 170, 140), Color.FromArgb(230, 170, 30), Color.FromArgb(170, 90, 230),
            Color.FromArgb(30, 150, 220), Color.FromArgb(220, 60, 80), Color.FromArgb(46, 139, 87), Color.FromArgb(255, 140, 0)
        };

        public AdminStatsForm()
        {
            Text = "IT Dictionary - Admin Dashboard";
            BackColor = Bg;
            Font = new Font("Segoe UI", 9);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 750);
            WindowState = FormWindowState.Maximized;

            var terms = Database.Terms.Find(FilterDefinition<Term>.Empty).ToList();
            long users = Database.Users.CountDocuments(FilterDefinition<Admin>.Empty);
            int totalViews = terms.Sum(t => t.Views);

            var perCategory = terms.GroupBy(t => t.Category)
                .Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
                .OrderByDescending(x => x.Value)
                .ToList();

            var userList = Database.Users.Find(FilterDefinition<Admin>.Empty).ToList()
                .OrderByDescending(u => u.CreatedAt)
                .ToList();
            var mostViewed = terms.Where(t => t.Views > 0)
                .OrderByDescending(t => t.Views)
                .ThenBy(t => t.Word)
                .Take(10)
                .ToList();

            var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40, 30, 40, 30), BackColor = Bg };
            Controls.Add(content);
            Controls.Add(BuildTopBar());

            content.Controls.Add(BuildBottom(perCategory, mostViewed, userList));
            content.Controls.Add(Spacer(25));
            content.Controls.Add(BuildStats(terms.Count, perCategory.Count, users, totalViews));
        }

        private Control BuildTopBar()
        {
            var bar = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = BarColor };

            var btnBack = new Button
            {
                Text = "← Back to Admin Panel",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.RoyalBlue,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(260, 40),
                Location = new Point(30, 15),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => Close();

            var title = new Label
            {
                Text = "ADMIN DASHBOARD",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(315, 18)
            };

            bar.Controls.AddRange(new Control[] { btnBack, title });
            return bar;
        }

        private Control BuildStats(int totalTerms, int categories, long users, int views)
        {
            var grid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 160, ColumnCount = 4, RowCount = 1, BackColor = Bg };
            for (int i = 0; i < 4; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            grid.Controls.Add(StatCard(totalTerms.ToString(), "Total IT terms", Color.RoyalBlue), 0, 0);
            grid.Controls.Add(StatCard(categories.ToString(), "Categories", Color.FromArgb(170, 90, 230)), 1, 0);
            grid.Controls.Add(StatCard(users.ToString(), "Registered users", Color.FromArgb(40, 170, 140)), 2, 0);
            grid.Controls.Add(StatCard(views.ToString(), "Total term views", Color.FromArgb(230, 170, 30)), 3, 0);

            return grid;
        }

        private GradientPanel Card()
        {
            return new GradientPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 20, 0),
                TopColor = Color.White,
                BottomColor = Color.FromArgb(246, 249, 255),
                Border = Color.FromArgb(190, 205, 230),
                Radius = 16,
                BackColor = Bg
            };
        }

        private Control StatCard(string value, string caption, Color accent)
        {
            var card = Card();

            var bar = new Panel { BackColor = accent, Location = new Point(28, 28), Size = new Size(6, 95) };
            var lblValue = new Label { Text = value, Font = new Font("Segoe UI", 30, FontStyle.Bold), ForeColor = TitleColor, BackColor = Color.Transparent, AutoSize = true, Location = new Point(50, 15) };
            var lblCaption = new Label { Text = caption, Font = new Font("Segoe UI", 12), ForeColor = TextColor, BackColor = Color.Transparent, AutoSize = true, Location = new Point(55, 100) };

            card.Controls.AddRange(new Control[] { bar, lblValue, lblCaption });
            return card;
        }

        private Label CardTitle(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = TitleColor,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(28, 22)
            };
        }

        private Control BuildBottom(List<KeyValuePair<string, int>> perCategory, List<Term> mostViewed, List<Admin> users)
        {
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Bg };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            grid.Controls.Add(BuildCategoryCard(perCategory), 0, 0);
            grid.Controls.Add(BuildMostViewedCard(mostViewed), 1, 0);
            grid.Controls.Add(BuildUsersCard(users), 2, 0);

            return grid;
        }

        private Control BuildUsersCard(List<Admin> users)
        {
            var card = Card();
            card.Controls.Add(CardTitle($"Registered Users ({users.Count})"));

            var table = new DataGridView
            {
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
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 36,
                EnableHeadersVisualStyles = false
            };
            table.RowTemplate.Height = 32;
            table.DefaultCellStyle.Font = new Font("Segoe UI", 11);
            table.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            table.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 241, 252);

            table.Columns.Add("Username", "Username");
            table.Columns.Add("MemberSince", "Member Since");

            foreach (var u in users)
                table.Rows.Add(u.Username, u.CreatedAt.ToLocalTime().ToString("MMM d, yyyy"));

            table.ClearSelection();
            card.Controls.Add(table);

            card.Resize += (s, e) =>
            {
                table.Bounds = new Rectangle(28, 70, Math.Max(50, card.Width - 56), Math.Max(50, card.Height - 95));
            };

            return card;
        }

        private Control BuildCategoryCard(List<KeyValuePair<string, int>> perCategory)
        {
            var card = Card();
            card.Controls.Add(CardTitle("Terms per Category"));

            int max = perCategory.Count > 0 ? perCategory.Max(x => x.Value) : 1;
            var rows = new List<(Label name, Panel bar, Label count, int value)>();

            for (int i = 0; i < perCategory.Count; i++)
            {
                var item = perCategory[i];

                var name = new Label { Text = item.Key, Font = new Font("Segoe UI", 11), ForeColor = TextColor, BackColor = Color.Transparent, AutoSize = false, Size = new Size(170, 28), TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false };
                var bar = new Panel { BackColor = Palette[i % Palette.Length], Height = 18 };
                var count = new Label { Text = item.Value.ToString(), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = TitleColor, BackColor = Color.Transparent, AutoSize = true };

                card.Controls.AddRange(new Control[] { name, bar, count });
                rows.Add((name, bar, count, item.Value));
            }

            card.Resize += (s, e) =>
            {
                int maxWidth = Math.Max(20, card.Width - 210 - 90);
                for (int i = 0; i < rows.Count; i++)
                {
                    int y = 80 + i * 44;
                    rows[i].name.Location = new Point(28, y);
                    rows[i].bar.Bounds = new Rectangle(210, y + 5, Math.Max(4, maxWidth * rows[i].value / max), 18);
                    rows[i].count.Location = new Point(rows[i].bar.Right + 12, y + 1);
                }
            };

            return card;
        }

        private Control BuildMostViewedCard(List<Term> mostViewed)
        {
            var card = Card();
            card.Controls.Add(CardTitle("Most Viewed Terms"));

            if (mostViewed.Count == 0)
            {
                card.Controls.Add(new Label
                {
                    Text = "No views yet. Terms will appear here once users open them.",
                    Font = new Font("Segoe UI", 11),
                    ForeColor = TextColor,
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    Location = new Point(30, 80)
                });
                return card;
            }

            var rows = new List<(Label rank, Label word, Label views)>();

            for (int i = 0; i < mostViewed.Count; i++)
            {
                var t = mostViewed[i];

                var rank = new Label { Text = (i + 1) + ".", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = i < 3 ? Color.DarkGoldenrod : TextColor, BackColor = Color.Transparent, AutoSize = true };
                var word = new Label { Text = t.Word, Font = new Font("Segoe UI", 11), ForeColor = TitleColor, BackColor = Color.Transparent, AutoSize = false, AutoEllipsis = true, UseMnemonic = false, TextAlign = ContentAlignment.MiddleLeft };
                var views = new Label { Text = t.Views + (t.Views == 1 ? " view" : " views"), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.SeaGreen, BackColor = Color.Transparent, AutoSize = true };

                card.Controls.AddRange(new Control[] { rank, word, views });
                rows.Add((rank, word, views));
            }

            card.Resize += (s, e) =>
            {
                for (int i = 0; i < rows.Count; i++)
                {
                    int y = 80 + i * 44;
                    rows[i].rank.Location = new Point(28, y);
                    rows[i].word.Bounds = new Rectangle(75, y - 2, Math.Max(50, card.Width - 75 - 150), 30);
                    rows[i].views.Location = new Point(card.Width - rows[i].views.Width - 30, y);
                }
            };

            return card;
        }

        private static Control Spacer(int height) => new Panel { Dock = DockStyle.Top, Height = height, BackColor = Bg };
    }
}