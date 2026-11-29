namespace ITDictionary
{
    partial class QuizForm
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
            lblProgress = new Label();
            lblScore = new Label();
            label1 = new Label();
            lblQuestion = new Label();
            btnA = new Button();
            btnB = new Button();
            btnC = new Button();
            btnD = new Button();
            lblFeedback = new Label();
            btnNext = new Button();
            SuspendLayout();
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProgress.ForeColor = Color.RoyalBlue;
            lblProgress.Location = new Point(30, 20);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(171, 28);
            lblProgress.TabIndex = 0;
            lblProgress.Text = "Question 1 of 10";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScore.ForeColor = Color.SeaGreen;
            lblScore.Location = new Point(760, 20);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(87, 28);
            lblScore.TabIndex = 1;
            lblScore.Text = "Score: 0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(30, 70);
            label1.Name = "label1";
            label1.Size = new Size(471, 35);
            label1.TabIndex = 2;
            label1.Text = "Which IT term matches this definition?";
            // 
            // lblQuestion
            // 
            lblQuestion.BackColor = Color.AliceBlue;
            lblQuestion.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuestion.ForeColor = Color.Black;
            lblQuestion.Location = new Point(30, 115);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Padding = new Padding(15);
            lblQuestion.Size = new Size(840, 110);
            lblQuestion.TabIndex = 3;
            lblQuestion.Text = "Definition will appear here.";
            // 
            // btnA
            // 
            btnA.Location = new Point(30, 245);
            btnA.Name = "btnA";
            btnA.Size = new Size(410, 62);
            btnA.TabIndex = 4;
            btnA.Text = "A";
            btnA.UseVisualStyleBackColor = true;
            // 
            // btnB
            // 
            btnB.Location = new Point(460, 245);
            btnB.Name = "btnB";
            btnB.Size = new Size(410, 62);
            btnB.TabIndex = 5;
            btnB.Text = "B";
            btnB.UseVisualStyleBackColor = true;
            // 
            // btnC
            // 
            btnC.Location = new Point(30, 325);
            btnC.Name = "btnC";
            btnC.Size = new Size(410, 62);
            btnC.TabIndex = 6;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            // 
            // btnD
            // 
            btnD.Location = new Point(460, 325);
            btnD.Name = "btnD";
            btnD.Size = new Size(410, 62);
            btnD.TabIndex = 7;
            btnD.Text = "D";
            btnD.UseVisualStyleBackColor = true;
            // 
            // lblFeedback
            // 
            lblFeedback.AutoSize = true;
            lblFeedback.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFeedback.Location = new Point(30, 410);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(114, 31);
            lblFeedback.TabIndex = 8;
            lblFeedback.Text = "Feedback";
            // 
            // btnNext
            // 
            btnNext.Location = new Point(660, 555);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(210, 50);
            btnNext.TabIndex = 9;
            btnNext.Text = "Next →";
            btnNext.UseVisualStyleBackColor = true;
            // 
            // QuizForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(902, 633);
            Controls.Add(btnNext);
            Controls.Add(lblFeedback);
            Controls.Add(btnD);
            Controls.Add(btnC);
            Controls.Add(btnB);
            Controls.Add(btnA);
            Controls.Add(lblQuestion);
            Controls.Add(label1);
            Controls.Add(lblScore);
            Controls.Add(lblProgress);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "QuizForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quiz - IT Dictionary";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProgress;
        private Label lblScore;
        private Label label1;
        private Label lblQuestion;
        private Button btnA;
        private Button btnB;
        private Button btnC;
        private Button btnD;
        private Label lblFeedback;
        private Button btnNext;
    }
}