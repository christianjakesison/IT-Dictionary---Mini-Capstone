using MongoDB.Driver;

namespace ITDictionary
{
    public partial class QuizForm : Form
    {
        private const int TotalQuestions = 10;

        private static readonly Color OptionColor = Color.FromArgb(245, 247, 252);
        private static readonly Color OptionBorder = Color.FromArgb(170, 185, 215);
        private static readonly Color OptionText = Color.FromArgb(20, 20, 60);

        private readonly Random random = new Random();
        private readonly List<Term> allTerms;
        private List<Term> questions = new();
        private Button[] optionButtons;
        private int current = 0;
        private int score = 0;
        private bool answered = false;

        private readonly string username;

        public QuizForm(string username = "")
        {
            InitializeComponent();
            this.username = username;
            Load += (s, e) => FitQuiz();
            Resize += (s, e) => FitQuiz();
            StartPosition = FormStartPosition.CenterParent;

            optionButtons = new[] { btnA, btnB, btnC, btnD };
            foreach (var b in optionButtons)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = OptionBorder;
                b.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(15, 0, 0, 0);
                b.UseMnemonic = false;
                b.Cursor = Cursors.Hand;
                b.Click += (s, e) => CheckAnswer((Button)s!);
            }


            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.BackColor = Color.RoyalBlue;
            btnNext.ForeColor = Color.White;
            btnNext.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            btnNext.Cursor = Cursors.Hand;
            btnNext.Click += (s, e) => NextQuestion();

            lblQuestion.UseMnemonic = false;
            lblFeedback.UseMnemonic = false;

            allTerms = Database.Terms.Find(FilterDefinition<Term>.Empty).ToList();
            StartQuiz();
        }

        private Panel? quizBox;
        private float quizScale = 1f;
        private Size quizBaseSize;

        private void FitQuiz()
        {
            if (ClientSize.Width < 100 || ClientSize.Height < 100) return;

            if (quizBox == null)
            {
                var items = Controls.Cast<Control>().ToList();
                if (items.Count == 0) return;

                int left = items.Min(c => c.Left);
                int top = items.Min(c => c.Top);
                int right = items.Max(c => c.Right);
                int bottom = items.Max(c => c.Bottom);

                quizBox = new Panel { BackColor = BackColor, Size = new Size(right - left + 20, bottom - top + 20) };

                SuspendLayout();
                foreach (var c in items)
                {
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    c.Dock = DockStyle.None;
                    Controls.Remove(c);
                    c.Location = new Point(c.Left - left + 10, c.Top - top + 10);
                    quizBox.Controls.Add(c);
                }
                Controls.Add(quizBox);
                ResumeLayout();

                quizBaseSize = quizBox.Size;
            }

            float target = Math.Min((ClientSize.Width - 60f) / quizBaseSize.Width,
                                    (ClientSize.Height - 60f) / quizBaseSize.Height);
            target = Math.Max(1f, Math.Min(target, 1.7f));

            if (Math.Abs(target - quizScale) > 0.02f)
            {
                float f = target / quizScale;
                quizBox.Scale(new SizeF(f, f));
                foreach (Control c in quizBox.Controls)
                    c.Font = new Font(c.Font.FontFamily, c.Font.Size * f, c.Font.Style);
                quizScale = target;
            }

            quizBox.Location = new Point(Math.Max(0, (ClientSize.Width - quizBox.Width) / 2),
                                         Math.Max(0, (ClientSize.Height - quizBox.Height) / 3));
        }
        private void StartQuiz()
        {
            if (allTerms.Count < 4)
            {
                lblQuestion.Text = "There are not enough terms to start a quiz.";
                foreach (var b in optionButtons) b.Visible = false;
                btnNext.Visible = false;
                return;
            }

            questions = allTerms.OrderBy(t => random.Next()).Take(TotalQuestions).ToList();
            current = 0;
            score = 0;
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            answered = false;
            var term = questions[current];

            lblProgress.Text = $"Question {current + 1} of {questions.Count}";
            lblScore.Text = $"Score: {score}";
            lblQuestion.Text = term.Definition;
            lblFeedback.Text = "";

            var wrongChoices = allTerms
                .Where(t => t.Id != term.Id)
                .OrderBy(t => t.Category == term.Category ? 0 : 1)
                .ThenBy(t => random.Next())
                .Take(3);

            var choices = wrongChoices.Append(term).OrderBy(t => random.Next()).ToList();
            string[] letters = { "A", "B", "C", "D" };

            for (int i = 0; i < optionButtons.Length; i++)
            {
                var b = optionButtons[i];
                b.Text = $"{letters[i]}.   {choices[i].Word}";
                b.Tag = choices[i];
                b.BackColor = OptionColor;
                b.ForeColor = OptionText;
            }

            btnNext.Text = current == questions.Count - 1 ? "See Result →" : "Next →";
            btnNext.Visible = false;
        }

        private void CheckAnswer(Button clicked)
        {
            if (answered) return;
            answered = true;

            var correct = questions[current];
            var picked = (Term)clicked.Tag!;

            foreach (var b in optionButtons)
            {
                if (((Term)b.Tag!).Id == correct.Id)
                {
                    b.BackColor = Color.SeaGreen;
                    b.ForeColor = Color.White;
                }
            }

            if (picked.Id == correct.Id)
            {
                score++;
                lblFeedback.Text = "✔ Correct! Great job.";
                lblFeedback.ForeColor = Color.SeaGreen;
            }
            else
            {
                clicked.BackColor = Color.Crimson;
                clicked.ForeColor = Color.White;
                lblFeedback.Text = $"✖ Wrong! The correct answer is {correct.Word}.";
                lblFeedback.ForeColor = Color.Crimson;
            }

            lblScore.Text = $"Score: {score}";
            btnNext.Visible = true;
            btnNext.Focus();
        }

        private void NextQuestion()
        {
            if (current < questions.Count - 1)
            {
                current++;
                ShowQuestion();
            }
            else
            {
                ShowResult();
            }
        }

        private void ShowResult()
        {
            int total = questions.Count;
            double percent = score * 100.0 / total;

            if (username != "")
            {
                Database.QuizResults.InsertOne(new QuizResult
                {
                    Username = username,
                    Score = score,
                    Total = total,
                    TakenAt = DateTime.Now
                });
            }

            string message =
                percent == 100 ? "Perfect score! You really know your IT terms!" :
                percent >= 80 ? "Excellent work! Keep it up!" :
                percent >= 50 ? "Good job! Review the terms you missed and try again." :
                "Keep learning! Open the IT Dictionary and try again.";

            var answer = MessageBox.Show(
                $"You scored {score} out of {total}.\n\n{message}\n\nDo you want to try again?",
                "Quiz Result", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (answer == DialogResult.Yes)
                StartQuiz();
            else
                Close();
        }
    }
}