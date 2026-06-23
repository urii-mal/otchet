namespace otchet
{
    partial class SurveyForm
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
            this.lblStepCounter = new System.Windows.Forms.Label();
            this.lblQuest = new System.Windows.Forms.Label();
            this.panelOptions = new System.Windows.Forms.Panel();
            this.rb5 = new System.Windows.Forms.RadioButton();
            this.rb4 = new System.Windows.Forms.RadioButton();
            this.rb3 = new System.Windows.Forms.RadioButton();
            this.rb2 = new System.Windows.Forms.RadioButton();
            this.rb1 = new System.Windows.Forms.RadioButton();
            this.btnNext = new System.Windows.Forms.Button();
            this.panelOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStepCounter
            // 
            this.lblStepCounter.AutoSize = true;
            this.lblStepCounter.Location = new System.Drawing.Point(20, 15);
            this.lblStepCounter.Name = "lblStepCounter";
            this.lblStepCounter.Size = new System.Drawing.Size(71, 16);
            this.lblStepCounter.TabIndex = 0;
            this.lblStepCounter.Text = "Шаг 1 из 5";
            // 
            // lblQuest
            // 
            this.lblQuest.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblQuest.Location = new System.Drawing.Point(25, 40);
            this.lblQuest.Name = "lblQuest";
            this.lblQuest.Size = new System.Drawing.Size(460, 60);
            this.lblQuest.TabIndex = 1;
            this.lblQuest.Text = "Здесь будет текст вопроса...";
            // 
            // panelOptions
            // 
            this.panelOptions.Controls.Add(this.rb5);
            this.panelOptions.Controls.Add(this.rb4);
            this.panelOptions.Controls.Add(this.rb3);
            this.panelOptions.Controls.Add(this.rb2);
            this.panelOptions.Controls.Add(this.rb1);
            this.panelOptions.Location = new System.Drawing.Point(25, 100);
            this.panelOptions.Name = "panelOptions";
            this.panelOptions.Size = new System.Drawing.Size(460, 40);
            this.panelOptions.TabIndex = 2;
            // 
            // rb5
            // 
            this.rb5.Location = new System.Drawing.Point(330, 10);
            this.rb5.Name = "rb5";
            this.rb5.Size = new System.Drawing.Size(110, 25);
            this.rb5.TabIndex = 4;
            this.rb5.TabStop = true;
            this.rb5.Text = "5 (Всегда)";
            this.rb5.UseVisualStyleBackColor = true;
            // 
            // rb4
            // 
            this.rb4.Location = new System.Drawing.Point(260, 10);
            this.rb4.Name = "rb4";
            this.rb4.Size = new System.Drawing.Size(50, 25);
            this.rb4.TabIndex = 3;
            this.rb4.TabStop = true;
            this.rb4.Text = "4";
            this.rb4.UseVisualStyleBackColor = true;
            // 
            // rb3
            // 
            this.rb3.Location = new System.Drawing.Point(190, 10);
            this.rb3.Name = "rb3";
            this.rb3.Size = new System.Drawing.Size(50, 25);
            this.rb3.TabIndex = 2;
            this.rb3.TabStop = true;
            this.rb3.Text = "3";
            this.rb3.UseVisualStyleBackColor = true;
            // 
            // rb2
            // 
            this.rb2.Location = new System.Drawing.Point(120, 10);
            this.rb2.Name = "rb2";
            this.rb2.Size = new System.Drawing.Size(50, 25);
            this.rb2.TabIndex = 1;
            this.rb2.TabStop = true;
            this.rb2.Text = "2";
            this.rb2.UseVisualStyleBackColor = true;
            // 
            // rb1
            // 
            this.rb1.Location = new System.Drawing.Point(9, 10);
            this.rb1.Name = "rb1";
            this.rb1.Size = new System.Drawing.Size(111, 25);
            this.rb1.TabIndex = 0;
            this.rb1.TabStop = true;
            this.rb1.Text = "1 (Никогда)";
            this.rb1.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(25, 160);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(460, 40);
            this.btnNext.TabIndex = 3;
            this.btnNext.Text = "Далее →";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // SurveyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(512, 223);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.panelOptions);
            this.Controls.Add(this.lblQuest);
            this.Controls.Add(this.lblStepCounter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SurveyForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Психологическое тестирование сотрудника";
            this.panelOptions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStepCounter;
        private System.Windows.Forms.Label lblQuest;
        private System.Windows.Forms.Panel panelOptions;
        private System.Windows.Forms.RadioButton rb1;
        private System.Windows.Forms.RadioButton rb2;
        private System.Windows.Forms.RadioButton rb3;
        private System.Windows.Forms.RadioButton rb4;
        private System.Windows.Forms.RadioButton rb5;
        private System.Windows.Forms.Button btnNext;
    }
}