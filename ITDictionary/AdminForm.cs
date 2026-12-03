using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace ITDictionary
{
    public partial class AdminForm : Form
    {
        private const int MaxWord = 50;
        private const int MaxDefinition = 300;
        private const int MaxExample = 300;

        private string? selectedId = null;

        public bool LoggedOut { get; private set; }

        public AdminForm(string username)
        {
            InitializeComponent();

            Text = $"Admin Panel - IT Dictionary  (Logged in as: {username})";

            txtAdminSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvTerms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStats.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            WindowState = FormWindowState.Maximized;

            txtWord.MaxLength = MaxWord;
            txtDefinition.MaxLength = MaxDefinition;
            txtExample.MaxLength = MaxExample;

            cmbTermCategory.Items.AddRange(SeedData.Categories);

            dgvTerms.ReadOnly = true;
            dgvTerms.AllowUserToAddRows = false;
            dgvTerms.AllowUserToDeleteRows = false;
            dgvTerms.AllowUserToResizeColumns = false;
            dgvTerms.AllowUserToResizeRows = false;
            dgvTerms.AllowUserToOrderColumns = false;
            dgvTerms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTerms.ColumnHeadersHeight = 36;
            dgvTerms.ScrollBars = ScrollBars.Vertical;
            dgvTerms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTerms.MultiSelect = false;
            dgvTerms.RowHeadersVisible = false;
            dgvTerms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTerms.AutoGenerateColumns = false;
            dgvTerms.DefaultCellStyle.Font = new Font("Segoe UI", 11);
            dgvTerms.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvTerms.RowTemplate.Height = 32;
            dgvTerms.Columns.Clear();
            dgvTerms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Word", DataPropertyName = "Word", FillWeight = 30 });
            dgvTerms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Category", DataPropertyName = "Category", FillWeight = 30 });
            dgvTerms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Definition", DataPropertyName = "Definition", FillWeight = 40 });
            foreach (DataGridViewColumn column in dgvTerms.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;

            txtAdminSearch.TextChanged += (s, e) => LoadTerms();
            dgvTerms.SelectionChanged += (s, e) => ShowSelected();

            btnAdd.Click += (s, e) => AddTerm();
            btnUpdate.Click += (s, e) => UpdateTerm();
            btnDelete.Click += (s, e) => DeleteTerm();
            btnClear.Click += (s, e) => ClearFields();
            btnLogout.Click += (s, e) => Logout();
            btnStats.Click += (s, e) =>
            {
                using var stats = new AdminStatsForm();
                stats.ShowDialog(this);
            };

            LoadTerms();
            ClearFields();
            Shown += (s, e) => ClearFields();
        }

        private void LoadTerms(string? selectId = null)
        {
            var filter = Builders<Term>.Filter.Empty;
            string keyword = txtAdminSearch.Text.Trim();
            if (keyword != "")
                filter = Builders<Term>.Filter.Regex(t => t.Word,
                    new BsonRegularExpression(Regex.Escape(keyword), "i"));

            var terms = Database.Terms.Find(filter).ToList()
                .OrderBy(t => t.Word, StringComparer.OrdinalIgnoreCase)
                .ToList();

            dgvTerms.DataSource = terms;
            dgvTerms.ClearSelection();

            if (selectId == null) return;

            int index = terms.FindIndex(t => t.Id == selectId);
            if (index < 0) return;

            dgvTerms.CurrentCell = dgvTerms.Rows[index].Cells[0];
            dgvTerms.Rows[index].Selected = true;
            dgvTerms.FirstDisplayedScrollingRowIndex = Math.Max(0, index - 3);
        }

        private void ShowSelected()
        {
            if (dgvTerms.CurrentRow?.DataBoundItem is Term t && dgvTerms.SelectedRows.Count > 0)
            {
                selectedId = t.Id;
                txtWord.Text = t.Word;
                cmbTermCategory.SelectedItem = t.Category;
                txtDefinition.Text = t.Definition;
                txtExample.Text = t.Example;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
                btnAdd.Enabled = false;
            }
        }

        private bool ValidateFields()
        {
            if (txtWord.Text.Trim() == "" || cmbTermCategory.SelectedItem == null ||
                txtDefinition.Text.Trim() == "" || txtExample.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all fields (Word, Category, Definition, and Example).", "Admin Panel",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private Term ReadFields() => new Term
        {
            Word = txtWord.Text.Trim(),
            Category = cmbTermCategory.SelectedItem?.ToString() ?? "",
            Definition = txtDefinition.Text.Trim(),
            Example = txtExample.Text.Trim()
        };

        private bool WordExists(string word, string? exceptId)
        {
            var f = Builders<Term>.Filter;
            var filter = f.Regex(t => t.Word, new BsonRegularExpression("^" + Regex.Escape(word) + "$", "i"));
            if (exceptId != null)
                filter &= f.Ne(t => t.Id, exceptId);
            return Database.Terms.Find(filter).Any();
        }

        private void AddTerm()
        {
            if (!ValidateFields()) return;
            var term = ReadFields();

            if (WordExists(term.Word, null))
            {
                MessageBox.Show($"\"{term.Word}\" already exists.", "Admin Panel",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Database.Terms.InsertOne(term);
            MessageBox.Show($"\"{term.Word}\" was added successfully.", "Admin Panel",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            txtAdminSearch.Clear();
            LoadTerms(term.Id);
        }

        private void UpdateTerm()
        {
            if (selectedId == null) return;
            if (!ValidateFields()) return;
            var term = ReadFields();

            if (WordExists(term.Word, selectedId))
            {
                MessageBox.Show($"Another term named \"{term.Word}\" already exists.", "Admin Panel",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = selectedId;
            var update = Builders<Term>.Update
                .Set(t => t.Word, term.Word)
                .Set(t => t.Category, term.Category)
                .Set(t => t.Definition, term.Definition)
                .Set(t => t.Example, term.Example);

            Database.Terms.UpdateOne(t => t.Id == id, update);
            MessageBox.Show($"\"{term.Word}\" was updated successfully.", "Admin Panel",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            LoadTerms(id);
        }

        private void DeleteTerm()
        {
            if (selectedId == null) return;

            var answer = MessageBox.Show($"Are you sure you want to delete \"{txtWord.Text}\"?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            string id = selectedId;
            var term = Database.Terms.Find(t => t.Id == id).FirstOrDefault();
            if (term == null) return;

            term.DeletedAt = DateTime.Now;
            Database.DeletedTerms.ReplaceOne(t => t.Id == id, term, new ReplaceOptions { IsUpsert = true });
            Database.Terms.DeleteOne(t => t.Id == id);

            MessageBox.Show($"\"{term.Word}\" was removed from the dictionary.\n\nA backup copy is kept in the database.",
                "Admin Panel", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            LoadTerms();
        }

        private void ClearFields()
        {
            selectedId = null;
            txtWord.Clear();
            cmbTermCategory.SelectedIndex = -1;
            txtDefinition.Clear();
            txtExample.Clear();
            dgvTerms.ClearSelection();
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            txtWord.Focus();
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
    }
}