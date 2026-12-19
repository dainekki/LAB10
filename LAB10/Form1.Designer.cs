namespace LAB10
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxName = new TextBox();
            textBoxAge = new TextBox();
            comboBoxEvent = new ComboBox();
            radioButtonInPerson = new RadioButton();
            radioButtonOnline = new RadioButton();
            checkBoxNotify = new CheckBox();
            btnSubmit = new Button();
            labelResult = new Label();
            btnClear = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(453, 25);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(197, 27);
            textBoxName.TabIndex = 0;
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(453, 74);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(197, 27);
            textBoxAge.TabIndex = 1;
            // 
            // comboBoxEvent
            // 
            comboBoxEvent.FormattingEnabled = true;
            comboBoxEvent.Items.AddRange(new object[] { "Научно-практическая конференция", "Семинар с приглашённым преподавателем", "Круглый стол с начальником Минздрава" });
            comboBoxEvent.Location = new Point(453, 151);
            comboBoxEvent.Name = "comboBoxEvent";
            comboBoxEvent.Size = new Size(314, 28);
            comboBoxEvent.TabIndex = 2;
            // 
            // radioButtonInPerson
            // 
            radioButtonInPerson.AutoSize = true;
            radioButtonInPerson.Location = new Point(453, 229);
            radioButtonInPerson.Name = "radioButtonInPerson";
            radioButtonInPerson.Size = new Size(65, 24);
            radioButtonInPerson.TabIndex = 3;
            radioButtonInPerson.TabStop = true;
            radioButtonInPerson.Text = "очно";
            radioButtonInPerson.UseVisualStyleBackColor = true;
            // 
            // radioButtonOnline
            // 
            radioButtonOnline.AutoSize = true;
            radioButtonOnline.Location = new Point(453, 270);
            radioButtonOnline.Name = "radioButtonOnline";
            radioButtonOnline.Size = new Size(82, 24);
            radioButtonOnline.TabIndex = 4;
            radioButtonOnline.TabStop = true;
            radioButtonOnline.Text = "онлайн";
            radioButtonOnline.UseVisualStyleBackColor = true;
            // 
            // checkBoxNotify
            // 
            checkBoxNotify.AutoSize = true;
            checkBoxNotify.Location = new Point(453, 338);
            checkBoxNotify.Name = "checkBoxNotify";
            checkBoxNotify.Size = new Size(259, 24);
            checkBoxNotify.TabIndex = 5;
            checkBoxNotify.Text = "Согласие получать уведомления";
            checkBoxNotify.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(453, 398);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(175, 29);
            btnSubmit.TabIndex = 6;
            btnSubmit.Text = "Отправка анкеты";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += button1_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(453, 465);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(0, 20);
            labelResult.TabIndex = 7;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(673, 397);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 8;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(337, 28);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 9;
            label1.Text = "Введите имя";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(311, 74);
            label2.Name = "label2";
            label2.Size = new Size(123, 20);
            label2.TabIndex = 10;
            label2.Text = "Введите возраст";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(257, 154);
            label3.Name = "label3";
            label3.Size = new Size(177, 20);
            label3.TabIndex = 11;
            label3.Text = "Выберите мероприятие";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(242, 249);
            label4.Name = "label4";
            label4.Size = new Size(192, 20);
            label4.TabIndex = 12;
            label4.Text = "Выберите формат участия";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1016, 617);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(labelResult);
            Controls.Add(btnSubmit);
            Controls.Add(checkBoxNotify);
            Controls.Add(radioButtonOnline);
            Controls.Add(radioButtonInPerson);
            Controls.Add(comboBoxEvent);
            Controls.Add(textBoxAge);
            Controls.Add(textBoxName);
            Name = "Form1";
            Text = "Анкета участника мероприятия";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxName;
        private TextBox textBoxAge;
        private ComboBox comboBoxEvent;
        private RadioButton radioButtonInPerson;
        private RadioButton radioButtonOnline;
        private CheckBox checkBoxNotify;
        private Button btnSubmit;
        private Label labelResult;
        private Button btnClear;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
