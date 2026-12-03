using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace ITDictionary
{
    public partial class AdminForm : Form
    {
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
            dgvTerms.DefaultCellStyle.Font = new Font("Segoe UI", 11);
            dgvTerms.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvTerms.RowTemplate.Height = 32;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            WindowState = FormWindowState.Maximized;

            cmbTermCategory.Items.AddRange(SeedData.Categories);

            dgvTerms.ReadOnly = true;
            dgvTerms.AllowUserToAddRows = false;
            dgvTerms.AllowUserToDeleteRows = false;
            dgvTerms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTerms.MultiSelect = false;
            dgvTerms.RowHeadersVisible = false;
            dgvTerms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTerms.AutoGenerateColumns = false;
            dgvTerms.Columns.Clear();
            dgvTerms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Word", DataPropertyName = "Word", FillWeight = 30 });
            dgvTerms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Category", DataPropertyName = "Category", FillWeight = 30 });
            dgvTerms.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Definition", DataPropertyName = "Definition", FillWeight = 40 });

            txtAdminSearch.TextChanged += (s, e) => LoadTerms();
            dgvTerms.SelectionChanged += (s, e) => ShowSelected();

            btnAdd.Click += (s, e) => AddTerm();
            btnUpdate.Click += (s, e) => UpdateTerm();
            btnDelete.Click += (s, e) => DeleteTerm();
            btnClear.Click += (s, e) => ClearFields();
            btnLogout.Click += (s, e) => Logout();
            btnStats.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStats.Click += (s, e) =>
            {
                using var stats = new AdminStatsForm();
                stats.ShowDialog(this);
            };

            LoadTerms();
            ClearFields();
            Shown += (s, e) => ClearFields();
        }

        private void LoadTerms()
        {
            var filter = Builders<Term>.Filter.Empty;
            string keyword = txtAdminSearch.Text.Trim();
            if (keyword != "")
                filter = Builders<Term>.Filter.Regex(t => t.Word,
                    new BsonRegularExpression(Regex.Escape(keyword), "i"));

            dgvTerms.DataSource = Database.Terms.Find(filter).SortBy(t => t.Word).ToList();
            dgvTerms.ClearSelection();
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
                MessageBox.Show("Please fill in Word, Category, Definition, and Example.", "Admin Panel",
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
            LoadTerms();
            ClearFields();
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

            var update = Builders<Term>.Update
                .Set(t => t.Word, term.Word)
                .Set(t => t.Category, term.Category)
                .Set(t => t.Definition, term.Definition)
                .Set(t => t.Example, term.Example);

            Database.Terms.UpdateOne(t => t.Id == selectedId, update);
            MessageBox.Show($"\"{term.Word}\" was updated successfully.", "Admin Panel",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadTerms();
            ClearFields();
        }

        private void DeleteTerm()
        {
            if (selectedId == null) return;

            var answer = MessageBox.Show($"Are you sure you want to delete \"{txtWord.Text}\"?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            Database.Terms.DeleteOne(t => t.Id == selectedId);
            MessageBox.Show("Term deleted.", "Admin Panel",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadTerms();
            ClearFields();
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


