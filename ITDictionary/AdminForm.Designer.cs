namespace ITDictionary
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            pictureBox1 = new PictureBox();
            btnLogout = new Button();
            label1 = new Label();
            txtAdminSearch = new TextBox();
            dgvTerms = new DataGridView();
            pnlDetails = new Panel();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtExample = new TextBox();
            label6 = new Label();
            txtDefinition = new TextBox();
            label5 = new Label();
            cmbTermCategory = new ComboBox();
            label4 = new Label();
            txtWord = new TextBox();
            label3 = new Label();
            label2 = new Label();
            btnStats = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTerms).BeginInit();
            pnlDetails.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1082, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Crimson;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(940, 30);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(120, 30);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 120);
            label1.Name = "label1";
            label1.Size = new Size(68, 23);
            label1.TabIndex = 2;
            label1.Text = "Search:";
            // 
            // txtAdminSearch
            // 
            txtAdminSearch.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAdminSearch.Location = new Point(95, 117);
            txtAdminSearch.Name = "txtAdminSearch";
            txtAdminSearch.Size = new Size(440, 31);
            txtAdminSearch.TabIndex = 3;
            // 
            // dgvTerms
            // 
            dgvTerms.AllowUserToAddRows = false;
            dgvTerms.AllowUserToDeleteRows = false;
            dgvTerms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTerms.BackgroundColor = Color.White;
            dgvTerms.ColumnHeadersHeight = 29;
            dgvTerms.Location = new Point(20, 160);
            dgvTerms.MultiSelect = false;
            dgvTerms.Name = "dgvTerms";
            dgvTerms.ReadOnly = true;
            dgvTerms.RowHeadersVisible = false;
            dgvTerms.RowHeadersWidth = 51;
            dgvTerms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTerms.Size = new Size(515, 495);
            dgvTerms.TabIndex = 4;
            // 
            // pnlDetails
            // 
            pnlDetails.BackColor = Color.White;
            pnlDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlDetails.Controls.Add(btnClear);
            pnlDetails.Controls.Add(btnDelete);
            pnlDetails.Controls.Add(btnUpdate);
            pnlDetails.Controls.Add(btnAdd);
            pnlDetails.Controls.Add(txtExample);
            pnlDetails.Controls.Add(label6);
            pnlDetails.Controls.Add(txtDefinition);
            pnlDetails.Controls.Add(label5);
            pnlDetails.Controls.Add(cmbTermCategory);
            pnlDetails.Controls.Add(label4);
            pnlDetails.Controls.Add(txtWord);
            pnlDetails.Controls.Add(label3);
            pnlDetails.Controls.Add(label2);
            pnlDetails.Location = new Point(560, 115);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(505, 540);
            pnlDetails.TabIndex = 5;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.SlateGray;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(374, 450);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(105, 40);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Crimson;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(256, 450);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(105, 40);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete ";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.RoyalBlue;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(138, 450);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(105, 40);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.SeaGreen;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(20, 450);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(105, 40);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // txtExample
            // 
            txtExample.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtExample.Location = new Point(20, 348);
            txtExample.Multiline = true;
            txtExample.Name = "txtExample";
            txtExample.ScrollBars = ScrollBars.Vertical;
            txtExample.Size = new Size(460, 80);
            txtExample.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(20, 325);
            label6.Name = "label6";
            label6.Size = new Size(83, 23);
            label6.TabIndex = 7;
            label6.Text = "Example:";
            // 
            // txtDefinition
            // 
            txtDefinition.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDefinition.Location = new Point(20, 213);
            txtDefinition.Multiline = true;
            txtDefinition.Name = "txtDefinition";
            txtDefinition.ScrollBars = ScrollBars.Vertical;
            txtDefinition.Size = new Size(460, 100);
            txtDefinition.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(20, 190);
            label5.Name = "label5";
            label5.Size = new Size(102, 25);
            label5.TabIndex = 5;
            label5.Text = "Definition:";
            // 
            // cmbTermCategory
            // 
            cmbTermCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTermCategory.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTermCategory.FormattingEnabled = true;
            cmbTermCategory.Location = new Point(20, 148);
            cmbTermCategory.Name = "cmbTermCategory";
            cmbTermCategory.Size = new Size(460, 33);
            cmbTermCategory.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(20, 125);
            label4.Name = "label4";
            label4.Size = new Size(89, 23);
            label4.TabIndex = 3;
            label4.Text = "Category:";
            // 
            // txtWord
            // 
            txtWord.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtWord.Location = new Point(20, 83);
            txtWord.Name = "txtWord";
            txtWord.Size = new Size(460, 31);
            txtWord.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(20, 60);
            label3.Name = "label3";
            label3.Size = new Size(60, 23);
            label3.TabIndex = 1;
            label3.Text = "Word:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(20, 15);
            label2.Name = "label2";
            label2.Size = new Size(157, 31);
            label2.TabIndex = 0;
            label2.Text = "Terms Details";
            // 
            // btnStats
            // 
            btnStats.BackColor = Color.SeaGreen;
            btnStats.FlatStyle = FlatStyle.Flat;
            btnStats.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStats.ForeColor = Color.White;
            btnStats.Location = new Point(790, 30);
            btnStats.Name = "btnStats";
            btnStats.Size = new Size(120, 30);
            btnStats.TabIndex = 6;
            btnStats.Text = "Dashboard";
            btnStats.UseVisualStyleBackColor = false;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1082, 673);
            Controls.Add(btnStats);
            Controls.Add(pnlDetails);
            Controls.Add(dgvTerms);
            Controls.Add(txtAdminSearch);
            Controls.Add(label1);
            Controls.Add(btnLogout);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Admin Panel - IT Dictionary";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTerms).EndInit();
            pnlDetails.ResumeLayout(false);
            pnlDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnLogout;
        private Label label1;
        private TextBox txtAdminSearch;
        private DataGridView dgvTerms;
        private Panel pnlDetails;
        private Label label2;
        private TextBox txtWord;
        private Label label3;
        private ComboBox cmbTermCategory;
        private Label label4;
        private Label label5;
        private TextBox txtDefinition;
        private Label label6;
        private TextBox txtExample;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnClear;
        private Button btnDelete;
        private Button btnStats;
    }
}