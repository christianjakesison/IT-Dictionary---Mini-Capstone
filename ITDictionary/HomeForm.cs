using MongoDB.Driver;
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ITDictionary
{
    public class HomeForm : Form
    {
        private static readonly Color Bg = Color.FromArgb(11, 18, 38);
        private static readonly Color BarColor = Color.FromArgb(16, 26, 52);
        private static readonly Color CardBorder = Color.FromArgb(55, 80, 150);
        private static readonly Color Accent = Color.FromArgb(120, 170, 255);
        private static readonly Color Muted = Color.FromArgb(170, 190, 230);

        private readonly string username;
        private readonly Label lblWord = new Label();
        private readonly Label lblWordDef = new Label();

        public bool LoggedOut { get; private set; }

        public HomeForm(string username)
        {
            this.username = username;

            Text = "IT Dictionary - Home";
            BackColor = Bg;
            Font = new Font("Segoe UI", 9);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1150, 780);
            WindowState = FormWindowState.Maximized;
            DoubleBuffered = true;

            SeedData.Run();

            var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 25, 30, 20), BackColor = Bg };
            Controls.Add(content);
            Controls.Add(BuildTopBar());

            content.Controls.Add(BuildModules());
            content.Controls.Add(BuildSectionTitle());
            content.Controls.Add(BuildHero());

            LoadWordOfTheDay();
        }

        private Control BuildTopBar()
        {
            var bar = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = BarColor };

            var logo = new Label
            {
                Text = "</>",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 90, 200),
                BackColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(60, 40),
                Location = new Point(30, 15)
            };
            logo.Region = new Region(Round(new Rectangle(0, 0, logo.Width, logo.Height), 10));

            var title = new Label { Text = "IT DICTIONARY", Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(95, 10) };
            var subtitle = new Label { Text = "Beginner's guide to IT terms", Font = new Font("Segoe UI", 9), ForeColor = Muted, AutoSize = true, Location = new Point(97, 40) };

            var btnLogout = new Button
            {
                Text = "Logout",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Crimson,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 36),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => Logout();

            var chip = new Label
            {
                Text = username,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(28, 42, 80),
                AutoSize = true,
                Padding = new Padding(44, 8, 16, 8)
            };

            var avatar = new Label
            {
                Text = username.Length > 0 ? username.Substring(0, 1).ToUpper() : "?",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.RoyalBlue,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(28, 28)
            };
            var circle = new GraphicsPath();
            circle.AddEllipse(0, 0, 28, 28);
            avatar.Region = new Region(circle);

            bar.Controls.AddRange(new Control[] { logo, title, subtitle, btnLogout, chip, avatar });
            avatar.BringToFront();

            bar.Resize += (s, e) =>
            {
                btnLogout.Location = new Point(bar.Width - btnLogout.Width - 30, 17);
                chip.Location = new Point(btnLogout.Left - chip.Width - 20, (bar.Height - chip.Height) / 2);
                avatar.Location = new Point(chip.Left + 8, chip.Top + (chip.Height - avatar.Height) / 2);
            };

            return bar;
        }

        private Control BuildHero()
        {
            var hero = new GradientPanel
            {
                Dock = DockStyle.Top,
                Height = 200,
                TopColor = Color.FromArgb(25, 40, 110),
                BottomColor = Color.FromArgb(10, 25, 70),
                Border = Color.FromArgb(60, 90, 170),
                Radius = 18,
                BackColor = Bg
            };

            int hour = DateTime.Now.Hour;
            string greet = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";

            var date = new Label { Text = DateTime.Now.ToString("dddd, MMMM d").ToUpper(), Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = Color.FromArgb(110, 160, 255), BackColor = Color.Transparent, AutoSize = true, Location = new Point(40, 32) };
            var hello = new Label { Text = $"{greet}, {username}.", Font = new Font("Segoe UI", 30, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, AutoSize = true, Location = new Point(34, 58) };
            var sub = new Label { Text = "Ready to learn something new? Choose a module to get started.", Font = new Font("Segoe UI", 13), ForeColor = Color.FromArgb(190, 210, 245), BackColor = Color.Transparent, AutoSize = true, Location = new Point(40, 132) };

            var wordBox = new GradientPanel
            {
                Size = new Size(420, 130),
                TopColor = Color.FromArgb(40, 62, 140),
                BottomColor = Color.FromArgb(30, 48, 115),
                Border = Color.FromArgb(110, 160, 255),
                Radius = 14,
                BackColor = Color.FromArgb(18, 32, 90)
            };

            var wotd = new Label { Text = "WORD OF THE DAY", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(120, 220, 170), BackColor = Color.Transparent, AutoSize = true, Location = new Point(22, 16) };

            lblWord.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblWord.ForeColor = Color.White;
            lblWord.BackColor = Color.Transparent;
            lblWord.AutoSize = true;
            lblWord.Location = new Point(19, 38);

            lblWordDef.Font = new Font("Segoe UI", 10);
            lblWordDef.ForeColor = Muted;
            lblWordDef.BackColor = Color.Transparent;
            lblWordDef.AutoSize = false;
            lblWordDef.AutoEllipsis = true;
            lblWordDef.Size = new Size(380, 40);
            lblWordDef.Location = new Point(22, 82);

            wordBox.Controls.AddRange(new Control[] { wotd, lblWord, lblWordDef });
            hero.Controls.AddRange(new Control[] { date, hello, sub, wordBox });

            hero.Resize += (s, e) =>
            {
                wordBox.Location = new Point(hero.Width - wordBox.Width - 40, 35);
                wordBox.Visible = hero.Width > 1150;
            };

            return hero;
        }

        private Control BuildSectionTitle()
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = 95, BackColor = Bg };
            panel.Controls.Add(new Label { Text = "Modules", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(5, 25) });
            panel.Controls.Add(new Label { Text = "Everything you can do in IT Dictionary", Font = new Font("Segoe UI", 10.5f), ForeColor = Color.FromArgb(140, 160, 200), AutoSize = true, Location = new Point(7, 62) });
            return panel;
        }

        private Control BuildModules()
        {
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, BackColor = Bg };
            for (int i = 0; i < 3; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            for (int i = 0; i < 2; i++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            grid.Controls.Add(CreateCard("01", "", Color.RoyalBlue, "IT Dictionary",
                "Search and browse beginner IT terms in 8 categories.", null, OpenDictionary), 0, 0);
            grid.Controls.Add(CreateCard("02", "", Color.FromArgb(230, 170, 30), "Favorites",
                "Your saved terms, marked with a star, in one place.", null, OpenFavorites), 1, 0);
            grid.Controls.Add(CreateCard("03", "", Color.FromArgb(40, 170, 140), "Recently Viewed",
                "Quickly go back to the terms you opened last.", null, OpenRecent), 2, 0);
            grid.Controls.Add(CreateCard("04", "", Color.FromArgb(170, 90, 230), "Quiz",
                "Test what you learned with multiple-choice questions.", null, OpenQuiz), 0, 1);
            grid.Controls.Add(CreateCard("05", "", Color.FromArgb(30, 150, 220), "My Profile",
                "View your account, stats, and change your password.", null, OpenProfile), 1, 1);
            grid.Controls.Add(CreateCard("06", "", Color.FromArgb(220, 60, 80), "Admin Panel",
                "Add, edit, and delete IT terms in the dictionary.", "ADMIN ONLY", OpenAdmin), 2, 1);

            return grid;
        }

        private Control CreateCard(string number, string icon, Color color, string title, string description, string? badge, Action onOpen)
        {
            var card = new GradientPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                TopColor = Color.FromArgb(22, 34, 78),
                BottomColor = Color.FromArgb(14, 22, 52),
                Border = CardBorder,
                Radius = 16,
                BackColor = Bg
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe MDL2 Assets", 24),
                ForeColor = Color.White,
                BackColor = color,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(64, 64),
                Location = new Point(28, 24)
            };
            lblIcon.Region = new Region(Round(new Rectangle(0, 0, 64, 64), 14));

            var lblNum = new Label { Text = number, Font = new Font("Segoe UI", 36, FontStyle.Bold), ForeColor = Color.FromArgb(35, 52, 105), BackColor = Color.Transparent, AutoSize = true };
            var lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, AutoSize = true, Location = new Point(26, 105) };
            var lblDesc = new Label { Text = description, Font = new Font("Segoe UI", 10.5f), ForeColor = Muted, BackColor = Color.Transparent, AutoSize = false, Location = new Point(28, 145) };
            var line = new Panel { BackColor = Color.FromArgb(50, 72, 135), Height = 1 };
            var lblOpen = new Label { Text = "Open module", Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = Accent, BackColor = Color.Transparent, AutoSize = true };
            var lblArrow = new Label { Text = "→", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Accent, BackColor = Color.Transparent, AutoSize = true };

            card.Controls.AddRange(new Control[] { lblIcon, lblNum, lblTitle, lblDesc, line, lblOpen, lblArrow });

            Label? lblBadge = null;
            if (badge != null)
            {
                lblBadge = new Label
                {
                    Text = badge,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(255, 220, 120),
                    BackColor = Color.FromArgb(120, 90, 20),
                    AutoSize = true,
                    Padding = new Padding(8, 4, 8, 4)
                };
                card.Controls.Add(lblBadge);
            }

            card.Resize += (s, e) =>
            {
                lblNum.Location = new Point(card.Width - lblNum.Width - 18, 12);
                if (lblBadge != null)
                    lblBadge.Location = new Point(lblNum.Left - lblBadge.Width - 12, 30);
                lblDesc.Size = new Size(Math.Max(50, card.Width - 56), 44);
                line.Bounds = new Rectangle(28, card.Height - 58, Math.Max(10, card.Width - 56), 1);
                lblOpen.Location = new Point(28, card.Height - 46);
                lblArrow.Location = new Point(card.Width - lblArrow.Width - 26, card.Height - 50);
            };

            void Hover(bool on)
            {
                card.Border = on ? Accent : CardBorder;
                card.Invalidate();
            }

            var all = card.Controls.Cast<Control>().ToList();
            all.Add(card);
            foreach (var c in all)
            {
                c.Cursor = Cursors.Hand;
                c.Click += (s, e) => onOpen();
                c.MouseEnter += (s, e) => Hover(true);
                c.MouseLeave += (s, e) =>
                {
                    if (!card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)))
                        Hover(false);
                };
            }

            return card;
        }

        private void LoadWordOfTheDay()
        {
            var all = Database.Terms.Find(FilterDefinition<Term>.Empty).ToList();
            if (all.Count == 0)
            {
                lblWord.Text = "-";
                lblWordDef.Text = "";
                return;
            }

            var today = all[DateTime.Today.DayOfYear % all.Count];
            lblWord.Text = today.Word;
            lblWordDef.Text = today.Definition;
        }

        private void OpenDictionary()
        {
            using var dictionary = new Form1(username);
            dictionary.ShowDialog(this);
            LoadWordOfTheDay();
        }

        private void OpenFavorites()
        {
            using var favorites = new Form1(username, "favorites");
            favorites.ShowDialog(this);
        }

        private void OpenRecent()
        {
            using var recent = new Form1(username, "recent");
            recent.ShowDialog(this);
        }
        private void OpenQuiz()
        {
            using var quiz = new QuizForm();
            quiz.ShowDialog(this);
        }

        private void OpenProfile()
        {
            using var profile = new ProfileForm(username);
            profile.ShowDialog(this);
        }

        private void OpenAdmin()
        {
            using var login = new LoginForm(true);
            if (login.ShowDialog(this) == DialogResult.OK)
            {
                using var admin = new AdminForm(login.LoggedInUsername);
                admin.ShowDialog(this);
                LoadWordOfTheDay();
            }
        }

        private void ComingSoon()
        {
            MessageBox.Show("This module is coming soon!", "IT Dictionary",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Logout()
        {
            var answer = MessageBox.Show("Are you sure you want to log out?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                LoggedOut = true;
                Close();
            }
        }

        public static GraphicsPath Round(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class GradientPanel : Panel
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Color TopColor { get; set; } = Color.FromArgb(22, 34, 78);

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Color BottomColor { get; set; } = Color.FromArgb(14, 22, 52);

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Color Border { get; set; } = Color.FromArgb(55, 80, 150);

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Radius { get; set; } = 16;
        public GradientPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Color.Black);
            if (Width < 4 || Height < 4) return;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = HomeForm.Round(rect, Radius);
            using var brush = new LinearGradientBrush(rect, TopColor, BottomColor, LinearGradientMode.Vertical);
            g.FillPath(brush, path);
            using var pen = new Pen(Border, 2);
            g.DrawPath(pen, path);
        }
    }
}