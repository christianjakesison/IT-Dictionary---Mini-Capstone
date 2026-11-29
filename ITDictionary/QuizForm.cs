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

        public QuizForm()
        {
            InitializeComponent();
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