namespace RentalOfAudioandVideoProducts.Forms
{
    partial class FormProductEdit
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
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBoxTitle = new TextBox();
            comboBoxType = new ComboBox();
            checkedListBoxFormat = new CheckedListBox();
            comboBoxGenre = new ComboBox();
            numericUpDownPrice = new NumericUpDown();
            numericUpDownQuantity = new NumericUpDown();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 26);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 0;
            label1.Text = "Название";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 82);
            label2.Name = "label2";
            label2.Size = new Size(35, 20);
            label2.TabIndex = 1;
            label2.Text = "Тип";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 150);
            label3.Name = "label3";
            label3.Size = new Size(146, 20);
            label3.TabIndex = 2;
            label3.Text = "Носитель (CD/DVD)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 212);
            label4.Name = "label4";
            label4.Size = new Size(48, 20);
            label4.TabIndex = 3;
            label4.Text = "Жанр";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 266);
            label5.Name = "label5";
            label5.Size = new Size(104, 20);
            label5.TabIndex = 4;
            label5.Text = "Цена за сутки";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 323);
            label6.Name = "label6";
            label6.Size = new Size(161, 20);
            label6.TabIndex = 5;
            label6.Text = "Количество на складе";
            // 
            // textBoxTitle
            // 
            textBoxTitle.Location = new Point(229, 23);
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new Size(193, 27);
            textBoxTitle.TabIndex = 6;
            // 
            // comboBoxType
            // 
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Location = new Point(229, 74);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(193, 28);
            comboBoxType.TabIndex = 7;
            // 
            // checkedListBoxFormat
            // 
            checkedListBoxFormat.FormattingEnabled = true;
            checkedListBoxFormat.Items.AddRange(new object[] { "None", "CD", "DVD" });
            checkedListBoxFormat.Location = new Point(229, 124);
            checkedListBoxFormat.Name = "checkedListBoxFormat";
            checkedListBoxFormat.Size = new Size(193, 70);
            checkedListBoxFormat.TabIndex = 8;
            // 
            // comboBoxGenre
            // 
            comboBoxGenre.FormattingEnabled = true;
            comboBoxGenre.Location = new Point(229, 212);
            comboBoxGenre.Name = "comboBoxGenre";
            comboBoxGenre.Size = new Size(193, 28);
            comboBoxGenre.TabIndex = 9;
            // 
            // numericUpDownPrice
            // 
            numericUpDownPrice.Location = new Point(229, 259);
            numericUpDownPrice.Name = "numericUpDownPrice";
            numericUpDownPrice.Size = new Size(193, 27);
            numericUpDownPrice.TabIndex = 10;
            // 
            // numericUpDownQuantity
            // 
            numericUpDownQuantity.Location = new Point(229, 316);
            numericUpDownQuantity.Name = "numericUpDownQuantity";
            numericUpDownQuantity.Size = new Size(193, 27);
            numericUpDownQuantity.TabIndex = 11;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(50, 366);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(124, 54);
            buttonSave.TabIndex = 16;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(245, 366);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(128, 54);
            buttonCancel.TabIndex = 17;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormProductEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(numericUpDownQuantity);
            Controls.Add(numericUpDownPrice);
            Controls.Add(comboBoxGenre);
            Controls.Add(checkedListBoxFormat);
            Controls.Add(comboBoxType);
            Controls.Add(textBoxTitle);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormProductEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Продукция";
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBoxTitle;
        private ComboBox comboBoxType;
        private CheckedListBox checkedListBoxFormat;
        private ComboBox comboBoxGenre;
        private NumericUpDown numericUpDownPrice;
        private NumericUpDown numericUpDownQuantity;
        private Button buttonSave;
        private Button buttonCancel;
    }
}