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
    using System;
    using System.Security.Cryptography;
    using System.Windows.Forms;
        public partial class SurveyForm : Form
        {
            public int[] Answers { get; private set; } = new int[5];
            private int currentStep = 0;
            private readonly string[] questions = new string[]
            {
            "Чувствую себя эмоционально опустошенным из-за своей работы.",
            "К концу рабочего дня: Я - выжатый лимон.",
            "Ощущаю усталость уже утром, когда нужно идти на работу.",
            "Работа с текущими задачами требует от меня слишком больших усилий.",
            "Чувствую сильное переутомление и истощение от своих обязанностей."
            };

            public SurveyForm()
            {
                InitializeComponent(); 
                UpdateStep();          

            }

            private void UpdateStep()
            {
                lblStepCounter.Text = $"Шаг {currentStep + 1} из 5";
                lblQuest.Text = questions[currentStep];

                rb3.Checked = true;

                if (currentStep == 4)
                {
                    btnNext.Text = "Завершить тест";
                    btnNext.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
                }
            }

            private void btnNext_Click(object sender, EventArgs e)
            {
                int selectedScore = 3;
                if (rb1.Checked) selectedScore = 1;
                else if (rb2.Checked) selectedScore = 2;
                else if (rb3.Checked) selectedScore = 3;
                else if (rb4.Checked) selectedScore = 4;
                else if (rb5.Checked) selectedScore = 5;

                Answers[currentStep] = selectedScore;

                if (currentStep < 4)
                {
                    currentStep++;
                    UpdateStep(); 
                }
                else
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
}
