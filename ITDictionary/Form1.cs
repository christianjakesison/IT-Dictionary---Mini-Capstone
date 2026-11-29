using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace ITDictionary
{
    public partial class Form1 : Form
    {
        private readonly RichTextBox rtbDetails = new RichTextBox();
        private readonly string username;

        public Form1(string username)
        {
            InitializeComponent();
            this.username = username;

            Text = $"IT Dictionary - Welcome, {username}!";

            rtbDetails.Bounds = txtDetails.Bounds;
            rtbDetails.ReadOnly = true;
            rtbDetails.BackColor = Color.White;
            rtbDetails.BorderStyle = BorderStyle.FixedSingle;
            rtbDetails.ScrollBars = RichTextBoxScrollBars.Vertical;
            Controls.Add(rtbDetails);
            rtbDetails.BringToFront();
            txtDetails.Visible = false;

            lstTerms.IntegralHeight = false;
            lstTerms.Font = new Font("Segoe UI", 13);

            lstTerms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            rtbDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            WindowState = FormWindowState.Maximized;

            cmbCategory.Items.Add("All");
            cmbCategory.Items.AddRange(SeedData.Categories);
            cmbCategory.SelectedIndex = 0;

            SeedData.Run();
            LoadTerms();

            txtSearch.TextChanged += (s, e) => LoadTerms();
            cmbCategory.SelectedIndexChanged += (s, e) => LoadTerms();
            lstTerms.SelectedIndexChanged += (s, e) => ShowDetails();
            btnAdmin.Text = "← Back to Home";
            btnAdmin.Click += (s, e) => Close();

            Shown += (s, e) =>
            {
                lstTerms.ClearSelected();
                ShowWelcome();
            };
        }

        private void LoadTerms()
        {
            var f = Builders<Term>.Filter;
            var filter = f.Empty;

            string keyword = txtSearch.Text.Trim();
            if (keyword != "")
                filter &= f.Regex(t => t.Word, new BsonRegularExpression(Regex.Escape(keyword), "i"));

            string category = cmbCategory.SelectedItem?.ToString() ?? "All";
            if (category != "All")
                filter &= f.Eq(t => t.Category, category);

            var terms = Database.Terms.Find(filter).SortBy(t => t.Word).ToList();
            lstTerms.DataSource = terms;
            lstTerms.DisplayMember = "Word";
            lstTerms.ClearSelected();

            if (keyword == "" && category == "All")
            {
                ShowWelcome();
                return;
            }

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

        private void ShowWelcome()
        {
            var all = Database.Terms.Find(FilterDefinition<Term>.Empty).ToList();

            rtbDetails.Clear();
            AddText($"Hi, {username}!\n", 30, FontStyle.Bold, Color.Navy);
            AddText("Let me help you learn IT terms.\n\n", 18, FontStyle.Regular, Color.RoyalBlue);

            AddText("How to use:\n", 18, FontStyle.Bold, Color.Navy);
            AddText("1.  Type a word in the Search box.\n", 15, FontStyle.Regular, Color.Black);
            AddText("2.  Choose a Category to filter the list.\n", 15, FontStyle.Regular, Color.Black);
            AddText("3.  Click any term on the left to see its meaning and example.\n\n", 15, FontStyle.Regular, Color.Black);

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
            if (lstTerms.SelectedItem is not Term t) return;

            rtbDetails.Clear();
            AddText(t.Word + "\n", 30, FontStyle.Bold, Color.Navy);
            AddText("Category: " + t.Category + "\n\n", 14, FontStyle.Bold, Color.RoyalBlue);

            AddText("What is " + t.Word + "?\n", 18, FontStyle.Bold, Color.Navy);
            AddText(t.Definition + "\n\n", 16, FontStyle.Regular, Color.Black);

            AddText("Example:\n", 18, FontStyle.Bold, Color.SeaGreen);
            AddText(t.Example, 15, FontStyle.Regular, Color.DimGray, "Consolas");

            rtbDetails.SelectionStart = 0;
            rtbDetails.ScrollToCaret();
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

        private void OpenAdminLogin()
        {
            using var login = new LoginForm(true);
            if (login.ShowDialog(this) == DialogResult.OK)
            {
                using var admin = new AdminForm(login.LoggedInUsername);
                admin.ShowDialog(this);
                LoadTerms();
            }
        }
    }
}