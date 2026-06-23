using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace otchet
{
    public partial class Form1 : Form
    {
        // Создаем экземпляр
        private IntegrationFacade burnoutFacade;

        public Form1()
        {
            InitializeComponent();
            burnoutFacade = new IntegrationFacade();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMissed.Text) ||
                    string.IsNullOrWhiteSpace(txtNorm.Text) ||
                    string.IsNullOrWhiteSpace(txtCompeled.Text) ||
                    string.IsNullOrWhiteSpace(txtPlan.Text) ||
                    string.IsNullOrWhiteSpace(txtQ1.Text) ||
                    string.IsNullOrWhiteSpace(txtQ2.Text) ||
                    string.IsNullOrWhiteSpace(txtQ3.Text) ||
                    string.IsNullOrWhiteSpace(txtQ4.Text) ||
                    string.IsNullOrWhiteSpace(txtQ5.Text))
                {
                    MessageBox.Show("Ошибка: Все поля обязательны для заполнения. Пожалуйста, введите данные или пройдите тест.", "Пустые поля", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int missedDays = int.Parse(txtMissed.Text);
                int normDays = int.Parse(txtNorm.Text);
                int completedTasks = int.Parse(txtCompeled.Text);
                int plannedTasks = int.Parse(txtPlan.Text);

                int[] qs = new int[5];
                qs[0] = int.Parse(txtQ1.Text);
                qs[1] = int.Parse(txtQ2.Text);
                qs[2] = int.Parse(txtQ3.Text);
                qs[3] = int.Parse(txtQ4.Text);
                qs[4] = int.Parse(txtQ5.Text);

                string finalReport = burnoutFacade.ProcessData(missedDays, normDays, completedTasks, plannedTasks, qs);

                txtResult.Text = finalReport;
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка: В числовых полях обнаружены буквы или недопустимые знаки. Допускаются только цифры.", "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnOpenSurvey_Click(object sender, EventArgs e)
        {
            using (SurveyForm survey = new SurveyForm())
            {
                if (survey.ShowDialog() == DialogResult.OK)
                {

                    // вытаскиваем ответы из массива и раскидываем по твоим текстовым ячейкам:
                    txtQ1.Text = survey.Answers[0].ToString();
                    txtQ2.Text = survey.Answers[1].ToString();
                    txtQ3.Text = survey.Answers[2].ToString();
                    txtQ4.Text = survey.Answers[3].ToString();
                    txtQ5.Text = survey.Answers[4].ToString();

                    btnOpenSurvey.Text = "✅ Тест пройден";
                    btnOpenSurvey.BackColor = System.Drawing.Color.FromArgb(212, 239, 223);
                }
            }
        }
    }
}
