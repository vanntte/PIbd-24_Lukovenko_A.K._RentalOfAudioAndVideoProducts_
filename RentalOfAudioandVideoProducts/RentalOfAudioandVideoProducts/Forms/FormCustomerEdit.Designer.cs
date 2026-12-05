namespace RentalOfAudioandVideoProducts.Forms
{
    partial class FormCustomerEdit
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            textBoxName = new TextBox();
            textBoxPhone = new TextBox();
            dateTimePickerRegistration = new DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 37);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 0;
            label1.Text = "ФИО клиента";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 114);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 1;
            label2.Text = "Телефон";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(64, 194);
            label3.Name = "label3";
            label3.Size = new Size(134, 20);
            label3.TabIndex = 2;
            label3.Text = "Дата регистрации";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(51, 304);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(159, 58);
            buttonSave.TabIndex = 3;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(267, 304);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(152, 58);
            buttonCancel.TabIndex = 4;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(244, 34);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(213, 27);
            textBoxName.TabIndex = 5;
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(244, 111);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(213, 27);
            textBoxPhone.TabIndex = 6;
            // 
            // dateTimePickerRegistration
            // 
            dateTimePickerRegistration.Location = new Point(244, 194);
            dateTimePickerRegistration.Name = "dateTimePickerRegistration";
            dateTimePickerRegistration.Size = new Size(213, 27);
            dateTimePickerRegistration.TabIndex = 7;
            // 
            // FormCustomerEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dateTimePickerRegistration);
            Controls.Add(textBoxPhone);
            Controls.Add(textBoxName);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormCustomerEdit";
            Text = "Клиент";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button buttonSave;
        private Button buttonCancel;
        private TextBox textBoxName;
        private TextBox textBoxPhone;
        private DateTimePicker dateTimePickerRegistration;
    }
}