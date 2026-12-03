using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace ITDictionary
{
    public partial class Form1 : Form
    {
        private readonly RichTextBox rtbDetails = new RichTextBox();
        private readonly ComboBox cmbSort = new ComboBox();
        private readonly string username;
        private readonly string mode;
        private bool ready = false;
        private bool loading = false;

        public Form1(string username, string mode = "all")
        {
            InitializeComponent();
            this.username = username;
            this.mode = mode;

            Text = mode == "favorites" ? "IT Dictionary - My Favorites"
                 : mode == "recent" ? "IT Dictionary - Recently Viewed"
                 : $"IT Dictionary - Welcome, {username}!";

            rtbDetails.Bounds = txtDetails.Bounds;
            rtbDetails.ReadOnly = true;
            rtbDetails.TabStop = false;
            rtbDetails.Cursor = Cursors.Arrow;
            rtbDetails.BackColor = Color.White;
            rtbDetails.BorderStyle = BorderStyle.FixedSingle;
            rtbDetails.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbDetails.Enter += (s, e) => lstTerms.Focus();
            Controls.Add(rtbDetails);
            rtbDetails.BringToFront();
            txtDetails.Visible = false;

            lstTerms.IntegralHeight = false;
            lstTerms.Font = new Font("Segoe UI", 13);

            ArrangeToolbar();

            lstTerms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            rtbDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            WindowState = FormWindowState.Maximized;

            cmbCategory.Items.Add("All");
            cmbCategory.Items.AddRange(SeedData.Categories);
            cmbCategory.SelectedIndex = 0;

            cmbSort.Items.AddRange(new object[] { "A → Z", "Z → A" });
            cmbSort.SelectedIndex = 0;

            SeedData.Run();
            LoadTerms();

            txtSearch.TextChanged += (s, e) => LoadTerms();
            cmbCategory.SelectedIndexChanged += (s, e) => LoadTerms();
            cmbSort.SelectedIndexChanged += (s, e) => LoadTerms();
            lstTerms.SelectedIndexChanged += (s, e) => ShowDetails();
            btnFavorite.Click += (s, e) => ToggleFavorite();
            btnAdmin.Text = "← Back to Home";
            int adminRight = btnAdmin.Right;
            btnAdmin.Width = 190;
            btnAdmin.Left = adminRight - btnAdmin.Width;
            btnAdmin.Click += (s, e) => Close();

            Load += (s, e) => LayoutToolbar();
            Load += (s, e) =>
            {
                lstTerms.ClearSelected();
                ShowIntro();
                ready = true;
            };
        }

        private void ArrangeToolbar()
        {
            var lblCategory = Controls.OfType<Label>()
                .FirstOrDefault(l => l.Text.StartsWith("Category", StringComparison.OrdinalIgnoreCase));

            int gap = txtSearch.Height / 2;
            int y = txtSearch.Top;

            txtSearch.Width = txtSearch.Width * 3 / 4;

            int x = txtSearch.Right + gap * 2;
            if (lblCategory != null)
            {
                lblCategory.Left = x;
                x = lblCategory.Right + gap / 2;
            }
            cmbCategory.Left = x;
            cmbCategory.Top = y;
            x = cmbCategory.Right + gap * 2;

            var lblSort = new Label
            {
                Text = "Sort:",
                Font = lblCategory?.Font ?? Font,
                ForeColor = lblCategory?.ForeColor ?? Color.Black,
                BackColor = Color.Transparent,
                AutoSize = true,
                Visible = mode != "recent"
            };
            Controls.Add(lblSort);
            lblSort.Location = new Point(x, lblCategory?.Top ?? y);
            lblSort.BringToFront();

            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.Font = cmbCategory.Font;
            cmbSort.Width = cmbCategory.Width * 3 / 4;
            cmbSort.Visible = mode != "recent";
            Controls.Add(cmbSort);
            cmbSort.Location = new Point(lblSort.Right + gap / 2, y);
            cmbSort.BringToFront();

            x = mode != "recent" ? cmbSort.Right + gap * 2 : x;

            btnFavorite.AutoSize = true;
            btnFavorite.AutoSizeMode = AutoSizeMode.GrowOnly;
            btnFavorite.Padding = new Padding(gap, 0, gap, 0);
            btnFavorite.Height = cmbCategory.Height + 6;
            btnFavorite.Location = new Point(x, y - 3);
            btnFavorite.FlatStyle = FlatStyle.Flat;
            btnFavorite.FlatAppearance.BorderSize = 0;
            btnFavorite.ForeColor = Color.White;
            btnFavorite.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnFavorite.Cursor = Cursors.Hand;
            btnFavorite.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnFavorite.Text = "☆  Add to Favorites";
            btnFavorite.BringToFront();
            SetFavoriteButton(false, false);
        }

        private void LayoutToolbar()
        {
            var lblCategory = Controls.OfType<Label>()
                .FirstOrDefault(l => l.Text.StartsWith("Category", StringComparison.OrdinalIgnoreCase));
            var lblSort = Controls.OfType<Label>().FirstOrDefault(l => l.Text == "Sort:");

            int gap = txtSearch.Height / 2;
            int y = txtSearch.Top;
            int x = txtSearch.Right + gap * 2;

            if (lblCategory != null)
            {
                lblCategory.Left = x;
                x += lblCategory.PreferredWidth + gap / 2;
            }
            cmbCategory.Location = new Point(x, y);
            x = cmbCategory.Right + gap * 2;

            if (lblSort != null && mode != "recent")
            {
                lblSort.Location = new Point(x, lblCategory?.Top ?? y);
                x += lblSort.PreferredWidth + gap / 2;
                cmbSort.Location = new Point(x, y);
                x = cmbSort.Right + gap * 2;
            }

            btnFavorite.AutoSize = false;
            int textWidth = TextRenderer.MeasureText("★  Remove from Favorites", btnFavorite.Font).Width;
            btnFavorite.Size = new Size(textWidth + gap * 3, cmbCategory.Height + 6);
            btnFavorite.Location = new Point(x, y - 3);
        }
        private void SetFavoriteButton(bool enabled, bool isFavorite)
        {
            btnFavorite.Visible = true;
            btnFavorite.Enabled = enabled;
            btnFavorite.Text = isFavorite ? "★  Remove from Favorites" : "☆  Add to Favorites";
            btnFavorite.BackColor = !enabled ? Color.DarkGray : isFavorite ? Color.Goldenrod : Color.RoyalBlue;
        }

        private Admin? CurrentUser()
        {
            return Database.Users.Find(u => u.Username == username).FirstOrDefault();
        }

        private void LoadTerms()
        {
            loading = true;

            var f = Builders<Term>.Filter;
            var filter = f.Empty;

            string keyword = txtSearch.Text.Trim();
            if (keyword != "")
                filter &= f.Regex(t => t.Word, new BsonRegularExpression(Regex.Escape(keyword), "i"));

            string category = cmbCategory.SelectedItem?.ToString() ?? "All";
            if (category != "All")
                filter &= f.Eq(t => t.Category, category);

            var terms = Database.Terms.Find(filter).ToList();
            bool descending = cmbSort.SelectedIndex == 1;

            if (mode == "recent")
            {
                var recent = CurrentUser()?.RecentlyViewed ?? new List<string>();
                terms = terms.Where(t => t.Id != null && recent.Contains(t.Id))
                             .OrderBy(t => recent.IndexOf(t.Id!)).ToList();
            }
            else
            {
                if (mode == "favorites")
                {
                    var favorites = CurrentUser()?.Favorites ?? new List<string>();
                    terms = terms.Where(t => t.Id != null && favorites.Contains(t.Id)).ToList();
                }

                terms = descending
                    ? terms.OrderByDescending(t => t.Word, StringComparer.OrdinalIgnoreCase).ToList()
                    : terms.OrderBy(t => t.Word, StringComparer.OrdinalIgnoreCase).ToList();
            }

            lstTerms.DataSource = terms;
            lstTerms.DisplayMember = "Word";
            lstTerms.ClearSelected();

            loading = false;

            if (keyword == "" && category == "All")
            {
                ShowIntro();
                return;
            }

            SetFavoriteButton(false, false);
            rtbDetails.Clear();
            if (terms.Count == 0)
            {
                AddText("No terms found.\n", 26, FontStyle.Bold, Color.Navy);
                AddText("Try another keyword or category.", 16, FontStyle.Regular, Color.DimGray);
            }
            else
            {
                string where = category == "All" ? "" : " in " + category;
                string word = terms.Count == 1 ? "term" : "terms";
                AddText($"Found {terms.Count} {word}{where}.\n", 26, FontStyle.Bold, Color.Navy);
                AddText("Click a term on the left to view its meaning and example.", 16, FontStyle.Regular, Color.DimGray);
            }
        }

        private void ShowIntro()
        {
            SetFavoriteButton(false, false);

            if (mode == "all")
            {
                ShowWelcome();
                return;
            }

            int count = lstTerms.Items.Count;
            string word = count == 1 ? "term" : "terms";
            rtbDetails.Clear();

            if (mode == "favorites")
            {
                AddText("My Favorites\n", 30, FontStyle.Bold, Color.DarkGoldenrod);
                if (count == 0)
                {
                    AddText("You have no favorite terms yet.\n\n", 18, FontStyle.Regular, Color.Navy);
                    AddText("Open IT Dictionary, click a term, then click \"Add to Favorites\".", 15, FontStyle.Regular, Color.DimGray);
                }
                else
                {
                    AddText($"You have {count} favorite {word}.\n\n", 18, FontStyle.Regular, Color.Navy);
                    AddText("Click a term on the left to view it.", 15, FontStyle.Regular, Color.DimGray);
                }
            }
            else
            {
                AddText("Recently Viewed\n", 30, FontStyle.Bold, Color.SeaGreen);
                if (count == 0)
                {
                    AddText("You have not viewed any terms yet.\n\n", 18, FontStyle.Regular, Color.Navy);
                    AddText("Open IT Dictionary and click a term to start.", 15, FontStyle.Regular, Color.DimGray);
                }
                else
                {
                    AddText($"Your last {count} viewed {word}, newest first.\n\n", 18, FontStyle.Regular, Color.Navy);
                    AddText("Click a term on the left to view it again.", 15, FontStyle.Regular, Color.DimGray);
                }
            }

            rtbDetails.SelectionStart = 0;
            rtbDetails.ScrollToCaret();
        }

        private void ShowWelcome()
        {
            var all = Database.Terms.Find(FilterDefinition<Term>.Empty).ToList();

            rtbDetails.Clear();
            AddText($"Hi, {username}!\n", 30, FontStyle.Bold, Color.Navy);
            AddText("Let me help you learn IT terms.\n\n", 18, FontStyle.Regular, Color.RoyalBlue);

            AddText("How to use:\n", 18, FontStyle.Bold, Color.Navy);
            AddText("1.  Type a word in the Search box.\n", 15, FontStyle.Regular, Color.Black);
            AddText("2.  Choose a Category and how to Sort the list.\n", 15, FontStyle.Regular, Color.Black);
            AddText("3.  Click any term on the left to see its meaning and example.\n", 15, FontStyle.Regular, Color.Black);
            AddText("4.  Click \"Add to Favorites\" to save a term.\n\n", 15, FontStyle.Regular, Color.Black);

            if (all.Count > 0)
            {
                var today = all[DateTime.Today.DayOfYear % all.Count];
                AddText("Word of the Day: ", 18, FontStyle.Bold, Color.SeaGreen);
                AddText(today.Word + "\n", 18, FontStyle.Bold, Color.Navy);
                AddText(today.Definition + "\n\n", 15, FontStyle.Italic, Color.DimGray);
            }

            int categories = all.Select(t => t.Category).Distinct().Count();
            AddText($"{all.Count} terms  •  {categories} categories", 14, FontStyle.Bold, Color.RoyalBlue);

            rtbDetails.SelectionStart = 0;
            rtbDetails.ScrollToCaret();
        }

        private void ShowDetails()
        {
            if (!ready || loading) return;
            if (lstTerms.SelectedItem is not Term t) return;

            RecordView(t);

            string times = t.Views == 1 ? "time" : "times";

            rtbDetails.Clear();
            AddText(t.Word + "\n", 30, FontStyle.Bold, Color.Navy);
            AddText($"Category: {t.Category}   •   Viewed {t.Views} {times}\n\n", 14, FontStyle.Bold, Color.RoyalBlue);

            AddText("What is " + t.Word + "?\n", 18, FontStyle.Bold, Color.Navy);
            AddText(t.Definition + "\n\n", 16, FontStyle.Regular, Color.Black);

            AddText("Example:\n", 18, FontStyle.Bold, Color.SeaGreen);
            AddText(t.Example, 15, FontStyle.Regular, Color.DimGray, "Consolas");

            rtbDetails.SelectionStart = 0;
            rtbDetails.ScrollToCaret();

            UpdateFavoriteButton(t);
        }

        private void RecordView(Term t)
        {
            if (t.Id == null) return;

            Database.Terms.UpdateOne(x => x.Id == t.Id, Builders<Term>.Update.Inc(x => x.Views, 1));
            t.Views++;

            Database.Users.UpdateOne(u => u.Username == username,
                Builders<Admin>.Update.Pull(u => u.RecentlyViewed, t.Id));
            Database.Users.UpdateOne(u => u.Username == username,
                Builders<Admin>.Update.PushEach(u => u.RecentlyViewed, new[] { t.Id }, 10, 0));
        }

        private void UpdateFavoriteButton(Term t)
        {
            bool isFavorite = t.Id != null && (CurrentUser()?.Favorites.Contains(t.Id) ?? false);
            SetFavoriteButton(true, isFavorite);
        }

        private void ToggleFavorite()
        {
            if (lstTerms.SelectedItem is not Term t || t.Id == null) return;

            bool isFavorite = CurrentUser()?.Favorites.Contains(t.Id) ?? false;

            if (isFavorite)
                Database.Users.UpdateOne(u => u.Username == username,
                    Builders<Admin>.Update.Pull(u => u.Favorites, t.Id));
            else
                Database.Users.UpdateOne(u => u.Username == username,
                    Builders<Admin>.Update.AddToSet(u => u.Favorites, t.Id));

            if (mode == "favorites")
                LoadTerms();
            else
                UpdateFavoriteButton(t);
        }

        private void AddText(string text, float size, FontStyle style, Color color, string font = "Segoe UI")
        {
            rtbDetails.SelectionStart = rtbDetails.TextLength;
            rtbDetails.SelectionLength = 0;
            rtbDetails.SelectionIndent = 25;
            rtbDetails.SelectionRightIndent = 25;
            rtbDetails.SelectionFont = new Font(font, size, style);
            rtbDetails.SelectionColor = color;
            rtbDetails.AppendText(text);
        }
    }
}