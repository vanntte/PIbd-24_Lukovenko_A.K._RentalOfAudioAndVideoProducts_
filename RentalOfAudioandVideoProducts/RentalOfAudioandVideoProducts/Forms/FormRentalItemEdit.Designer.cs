namespace RentalOfAudioandVideoProducts.Forms
{
    partial class FormRentalItemEdit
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
            buttonSave = new Button();
            buttonCancel = new Button();
            comboBoxRental = new ComboBox();
            comboBoxProduct = new ComboBox();
            numericUpDownQuantity = new NumericUpDown();
            numericUpDownPrice = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 45);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Аренда";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 111);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 1;
            label2.Text = "Диск";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 191);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 2;
            label3.Text = "Количество";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 259);
            label4.Name = "label4";
            label4.Size = new Size(45, 20);
            label4.TabIndex = 3;
            label4.Text = "Цена";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(59, 338);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(139, 62);
            buttonSave.TabIndex = 4;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(238, 338);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(134, 62);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // comboBoxRental
            // 
            comboBoxRental.FormattingEnabled = true;
            comboBoxRental.Location = new Point(272, 42);
            comboBoxRental.Name = "comboBoxRental";
            comboBoxRental.Size = new Size(151, 28);
            comboBoxRental.TabIndex = 6;
            // 
            // comboBoxProduct
            // 
            comboBoxProduct.FormattingEnabled = true;
            comboBoxProduct.Location = new Point(272, 103);
            comboBoxProduct.Name = "comboBoxProduct";
            comboBoxProduct.Size = new Size(155, 28);
            comboBoxProduct.TabIndex = 7;
            // 
            // numericUpDownQuantity
            // 
            numericUpDownQuantity.Location = new Point(277, 184);
            numericUpDownQuantity.Name = "numericUpDownQuantity";
            numericUpDownQuantity.Size = new Size(150, 27);
            numericUpDownQuantity.TabIndex = 8;
            // 
            // numericUpDownPrice
            // 
            numericUpDownPrice.DecimalPlaces = 2;
            numericUpDownPrice.Location = new Point(277, 257);
            numericUpDownPrice.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownPrice.Name = "numericUpDownPrice";
            numericUpDownPrice.Size = new Size(157, 27);
            numericUpDownPrice.TabIndex = 9;
            // 
            // FormRentalItemEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(numericUpDownPrice);
            Controls.Add(numericUpDownQuantity);
            Controls.Add(comboBoxProduct);
            Controls.Add(comboBoxRental);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormRentalItemEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Аренда (чек)";
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button buttonSave;
        private Button buttonCancel;
        private ComboBox comboBoxRental;
        private ComboBox comboBoxProduct;
        private NumericUpDown numericUpDownQuantity;
        private NumericUpDown numericUpDownPrice;
    }
}