using MongoDB.Driver;
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ITDictionary
{
    public class HomeForm : Form
    {
        private static readonly Color Bg = Color.FromArgb(232, 241, 252);
        private static readonly Color BarColor = Color.FromArgb(12, 45, 100);
        private static readonly Color CardBorder = Color.FromArgb(190, 205, 230);
        private static readonly Color Accent = Color.RoyalBlue;
        private static readonly Color TitleColor = Color.FromArgb(15, 30, 80);
        private static readonly Color TextColor = Color.FromArgb(90, 100, 120);
        private static readonly Color OnBlue = Color.FromArgb(200, 220, 250);

        private static readonly Color SideBg = Color.White;
        private static readonly Color SideActive = Color.FromArgb(225, 235, 252);

        private readonly string username;
        private readonly Label lblWord = new Label();
        private readonly Label lblWordDef = new Label();
        private readonly Panel center = new Panel();
        private readonly Panel homeView = new Panel();
        private readonly Dictionary<string, (Panel item, Label icon, Label text, Panel bar)> menu = new();
        private readonly Label lblTotal = new Label();
        private readonly Label lblFavCount = new Label();
        private readonly Label lblViewCount = new Label();
        private Form? current;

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

            center.Dock = DockStyle.Fill;
            center.BackColor = Bg;

            homeView.Dock = DockStyle.Fill;
            homeView.Padding = new Padding(30, 25, 30, 20);
            homeView.BackColor = Bg;
            homeView.AutoScroll = true;
            homeView.Controls.Add(BuildTip());
            homeView.Controls.Add(BuildStats());
            homeView.Controls.Add(BuildSectionTitle());
            homeView.Controls.Add(BuildHero());
            center.Controls.Add(homeView);

            Controls.Add(center);
            Controls.Add(BuildSidebar());
            Controls.Add(BuildTopBar());

            ShowHome();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        private Control BuildSidebar()
        {
            var side = new Panel { Dock = DockStyle.Left, Width = 260, BackColor = SideBg, Padding = new Padding(0, 20, 0, 20) };
            var items = new (string key, string icon, Color color, string text, Action open)[]
            {
                ("home", "\uE80F", Color.FromArgb(12, 45, 100), "Home", new Action(ShowHome)),
                ("dictionary", "\uE8F1", Color.RoyalBlue, "IT Dictionary", new Action(OpenDictionary)),
                ("favorites", "\uE735", Color.FromArgb(230, 170, 30), "Favorites", new Action(OpenFavorites)),
                ("recent", "\uE81C", Color.FromArgb(40, 170, 140), "Recently Viewed", new Action(OpenRecent)),
                ("quiz", "\uE897", Color.FromArgb(170, 90, 230), "Quiz", new Action(OpenQuiz)),
                ("profile", "\uE77B", Color.FromArgb(30, 150, 220), "My Profile", new Action(OpenProfile))
            };

            for (int i = items.Length - 1; i >= 0; i--)
                side.Controls.Add(CreateMenuItem(items[i].key, items[i].icon, items[i].color, items[i].text, items[i].open));

            side.Controls.Add(new Label
            {
                Text = "MENU",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = TextColor,
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(28, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft
            });

            side.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 1, BackColor = CardBorder });

            return side;
        }

        private Control CreateMenuItem(string key, string icon, Color color, string text, Action onOpen)
        {
            var item = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = SideBg, Cursor = Cursors.Hand };
            var bar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = SideBg };
            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe MDL2 Assets", 15),
                ForeColor = color,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(40, 40),
                Location = new Point(24, 9)
            };
            var lblText = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 12.5f),
                ForeColor = TitleColor,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(72, 16)
            };

            item.Controls.AddRange(new Control[] { bar, lblIcon, lblText });
            menu[key] = (item, lblIcon, lblText, bar);

            foreach (Control c in new Control[] { item, lblIcon, lblText })
            {
                c.Cursor = Cursors.Hand;
                c.Click += (s, e) => onOpen();
                c.MouseEnter += (s, e) => { if (item.BackColor != SideActive) item.BackColor = Color.FromArgb(242, 246, 253); };
                c.MouseLeave += (s, e) =>
                {
                    if (item.BackColor != SideActive && !item.ClientRectangle.Contains(item.PointToClient(Cursor.Position)))
                        item.BackColor = SideBg;
                };
            }

            return item;
        }

        private void SetActive(string key)
        {
            foreach (var pair in menu)
            {
                bool on = pair.Key == key;
                pair.Value.item.BackColor = on ? SideActive : SideBg;
                pair.Value.bar.BackColor = on ? Accent : SideBg;
                pair.Value.text.ForeColor = on ? Accent : TitleColor;
                pair.Value.text.Font = new Font("Segoe UI", 12.5f, on ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_SETREDRAW = 0x000B;

        private void Freeze(bool on)
        {
            if (!center.IsHandleCreated) return;
            SendMessage(center.Handle, WM_SETREDRAW, on ? IntPtr.Zero : (IntPtr)1, IntPtr.Zero);
            if (!on) center.Refresh();
        }

        private void ShowModule(string key, string title, Form form)
        {
            Cursor = Cursors.WaitCursor;
            Freeze(true);
            try
            {
                CloseCurrent();
                SetActive(key);
                Text = "IT Dictionary - " + title;

                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.WindowState = FormWindowState.Normal;
                form.MinimumSize = Size.Empty;
                form.Dock = DockStyle.Fill;
                form.BackgroundImage = null;
                form.FormClosed += (s, e) =>
                {
                    if (current == form)
                    {
                        current = null;
                        ShowHome();
                    }
                };

                current = form;
                homeView.Visible = false;
                center.Controls.Add(form);
                form.Show();
                form.BringToFront();
            }
            finally
            {
                Freeze(false);
                Cursor = Cursors.Default;
            }
        }

        private void CloseCurrent()
        {
            if (current == null) return;
            var old = current;
            current = null;
            center.Controls.Remove(old);
            old.Close();
            old.Dispose();
        }

        private void ShowHome()
        {
            Freeze(true);
            try
            {
                CloseCurrent();
                SetActive("home");
                Text = "IT Dictionary - Home";
                homeView.Visible = true;
                LoadWordOfTheDay();
                LoadStats();
            }
            finally
            {
                Freeze(false);
            }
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
            var subtitle = new Label { Text = "Beginner's guide to IT terms", Font = new Font("Segoe UI", 9), ForeColor = OnBlue, AutoSize = true, Location = new Point(97, 40) };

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
                BackColor = Color.FromArgb(30, 65, 130),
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
                Height = 230,
                TopColor = Color.FromArgb(10, 45, 105),
                BottomColor = Color.FromArgb(0, 105, 190),
                Border = Color.FromArgb(0, 90, 170),
                Radius = 18,
                BackColor = Bg
            };

            int hour = DateTime.Now.Hour;
            string greet = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";

            var date = new Label { Text = DateTime.Now.ToString("dddd, MMMM d").ToUpper(), Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = Color.FromArgb(160, 205, 255), BackColor = Color.Transparent, AutoSize = true, Location = new Point(40, 32) };
            var hello = new Label { Text = $"{greet}, {username}.", Font = new Font("Segoe UI", 30, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, AutoSize = true, Location = new Point(34, 58) };
            var sub = new Label { Text = "Ready to learn something new? Choose a module from the menu on the left.", Font = new Font("Segoe UI", 13), ForeColor = OnBlue, BackColor = Color.Transparent, AutoSize = true, Location = new Point(40, 132) };

            var wordBox = new GradientPanel
            {
                Size = new Size(480, 170),
                TopColor = Color.White,
                BottomColor = Color.FromArgb(238, 245, 255),
                Border = Color.FromArgb(170, 200, 240),
                Radius = 14,
                BackColor = Color.White
            };

            var wotd = new Label { Text = "WORD OF THE DAY", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.SeaGreen, BackColor = Color.Transparent, AutoSize = true, Location = new Point(22, 16) };

            lblWord.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblWord.ForeColor = TitleColor;
            lblWord.BackColor = Color.Transparent;
            lblWord.AutoSize = true;
            lblWord.Location = new Point(19, 38);

            lblWordDef.Font = new Font("Segoe UI", 10);
            lblWordDef.ForeColor = TextColor;
            lblWordDef.BackColor = Color.Transparent;
            lblWordDef.AutoSize = false;
            lblWordDef.AutoEllipsis = true;
            lblWordDef.Size = new Size(440, 85);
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
            panel.Controls.Add(new Label { Text = "Your Progress", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = TitleColor, AutoSize = true, Location = new Point(5, 25) });
            panel.Controls.Add(new Label { Text = "A quick look at your learning so far", Font = new Font("Segoe UI", 10.5f), ForeColor = TextColor, AutoSize = true, Location = new Point(7, 62) });
            return panel;
        }

        private Control BuildStats()
        {
            var grid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 180, ColumnCount = 3, RowCount = 1, BackColor = Bg };
            for (int i = 0; i < 3; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            grid.Controls.Add(CreateStatCard("\uE8F1", Color.RoyalBlue, lblTotal, "Terms in the dictionary"), 0, 0);
            grid.Controls.Add(CreateStatCard("\uE735", Color.FromArgb(230, 170, 30), lblFavCount, "My favorite terms"), 1, 0);
            grid.Controls.Add(CreateStatCard("\uE81C", Color.FromArgb(40, 170, 140), lblViewCount, "Recently viewed terms"), 2, 0);

            return grid;
        }

        private Control CreateStatCard(string icon, Color color, Label value, string caption)
        {
            var card = new GradientPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                TopColor = Color.White,
                BottomColor = Color.FromArgb(246, 249, 255),
                Border = CardBorder,
                Radius = 16,
                BackColor = Bg
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe MDL2 Assets", 22),
                ForeColor = Color.White,
                BackColor = color,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(64, 64),
                Location = new Point(28, 30)
            };
            lblIcon.Region = new Region(Round(new Rectangle(0, 0, 64, 64), 14));

            value.Font = new Font("Segoe UI", 30, FontStyle.Bold);
            value.ForeColor = TitleColor;
            value.BackColor = Color.Transparent;
            value.AutoSize = true;
            value.Location = new Point(110, 18);

            var lblCaption = new Label { Text = caption, Font = new Font("Segoe UI", 12), ForeColor = TextColor, BackColor = Color.Transparent, AutoSize = true, Location = new Point(115, 82) };

            card.Controls.AddRange(new Control[] { lblIcon, value, lblCaption });
            return card;
        }

        private Control BuildTip()
        {
            var tip = new GradientPanel
            {
                Dock = DockStyle.Top,
                Height = 90,
                TopColor = Color.White,
                BottomColor = Color.FromArgb(246, 249, 255),
                Border = CardBorder,
                Radius = 16,
                BackColor = Bg
            };
            tip.Controls.Add(new Label
            {
                Text = "\uE82F",
                Font = new Font("Segoe MDL2 Assets", 20),
                ForeColor = Color.FromArgb(230, 170, 30),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(28, 28)
            });
            tip.Controls.Add(new Label
            {
                Text = "Tip: Click a module in the menu on the left. It will open here in the center of the screen.",
                Font = new Font("Segoe UI", 12),
                ForeColor = TitleColor,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(75, 32)
            });

            var wrap = new Panel { Dock = DockStyle.Top, Height = 110, Padding = new Padding(10, 20, 10, 0), BackColor = Bg };
            wrap.Controls.Add(tip);
            return wrap;
        }

        private void LoadStats()
        {
            lblTotal.Text = Database.Terms.CountDocuments(FilterDefinition<Term>.Empty).ToString();
            var user = Database.Users.Find(Builders<Admin>.Filter.Eq(u => u.Username, username)).FirstOrDefault();
            lblFavCount.Text = (user?.Favorites?.Count ?? 0).ToString();
            lblViewCount.Text = (user?.RecentlyViewed?.Count ?? 0).ToString();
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

        private void OpenDictionary() => ShowModule("dictionary", "Dictionary", new Form1(username));

        private void OpenFavorites() => ShowModule("favorites", "My Favorites", new Form1(username, "favorites"));

        private void OpenRecent() => ShowModule("recent", "Recently Viewed", new Form1(username, "recent"));

        private void OpenQuiz() => ShowModule("quiz", "Quiz", new QuizForm(username));

        private void OpenProfile() => ShowModule("profile", "My Profile", new ProfileForm(username));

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
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color TopColor { get; set; } = Color.FromArgb(22, 34, 78);
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BottomColor { get; set; } = Color.FromArgb(14, 22, 52);
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Border { get; set; } = Color.FromArgb(55, 80, 150);
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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
            if (Parent != null)
            {
                var state = g.Save();
                g.TranslateTransform(-Left, -Top);
                InvokePaintBackground(Parent, new PaintEventArgs(g, Parent.ClientRectangle));
                g.Restore(state);
            }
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