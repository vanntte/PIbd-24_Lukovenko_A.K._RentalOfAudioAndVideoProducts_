namespace RentalOfAudioandVideoProducts.Forms
{
    partial class FormRentalEdit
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
            comboBoxCustomer = new ComboBox();
            comboBoxSeller = new ComboBox();
            dateTimePickerReturnPlan = new DateTimePicker();
            dataGridViewItems = new DataGridView();
            ColumnProduct = new DataGridViewComboBoxColumn();
            ColumnQuantity = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 38);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 0;
            label1.Text = "Клиент";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 98);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 1;
            label2.Text = "Продавец";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 168);
            label3.Name = "label3";
            label3.Size = new Size(108, 20);
            label3.TabIndex = 2;
            label3.Text = "Дата возврата";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 239);
            label4.Name = "label4";
            label4.Size = new Size(108, 20);
            label4.TabIndex = 3;
            label4.Text = "Диск в аренде";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(43, 373);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(132, 55);
            buttonSave.TabIndex = 4;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(231, 373);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(133, 55);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // comboBoxCustomer
            // 
            comboBoxCustomer.FormattingEnabled = true;
            comboBoxCustomer.Location = new Point(231, 30);
            comboBoxCustomer.Name = "comboBoxCustomer";
            comboBoxCustomer.Size = new Size(167, 28);
            comboBoxCustomer.TabIndex = 6;
            // 
            // comboBoxSeller
            // 
            comboBoxSeller.FormattingEnabled = true;
            comboBoxSeller.Location = new Point(231, 90);
            comboBoxSeller.Name = "comboBoxSeller";
            comboBoxSeller.Size = new Size(167, 28);
            comboBoxSeller.TabIndex = 7;
            // 
            // dateTimePickerReturnPlan
            // 
            dateTimePickerReturnPlan.Location = new Point(231, 168);
            dateTimePickerReturnPlan.Name = "dateTimePickerReturnPlan";
            dateTimePickerReturnPlan.Size = new Size(167, 27);
            dateTimePickerReturnPlan.TabIndex = 8;
            // 
            // dataGridViewItems
            // 
            dataGridViewItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewItems.Columns.AddRange(new DataGridViewColumn[] { ColumnProduct, ColumnQuantity });
            dataGridViewItems.Location = new Point(231, 218);
            dataGridViewItems.Name = "dataGridViewItems";
            dataGridViewItems.RowHeadersWidth = 51;
            dataGridViewItems.Size = new Size(300, 120);
            dataGridViewItems.TabIndex = 9;
            // 
            // ColumnProduct
            // 
            ColumnProduct.HeaderText = "Диск";
            ColumnProduct.MinimumWidth = 6;
            ColumnProduct.Name = "ColumnProduct";
            ColumnProduct.Resizable = DataGridViewTriState.True;
            ColumnProduct.SortMode = DataGridViewColumnSortMode.Automatic;
            ColumnProduct.Width = 125;
            // 
            // ColumnQuantity
            // 
            ColumnQuantity.HeaderText = "Количество";
            ColumnQuantity.MinimumWidth = 6;
            ColumnQuantity.Name = "ColumnQuantity";
            ColumnQuantity.Width = 125;
            // 
            // FormRentalEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewItems);
            Controls.Add(dateTimePickerReturnPlan);
            Controls.Add(comboBoxSeller);
            Controls.Add(comboBoxCustomer);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormRentalEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Аренда";
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems).EndInit();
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
        private ComboBox comboBoxCustomer;
        private ComboBox comboBoxSeller;
        private DateTimePicker dateTimePickerReturnPlan;
        private DataGridView dataGridViewItems;
        private DataGridViewComboBoxColumn ColumnProduct;
        private DataGridViewTextBoxColumn ColumnQuantity;
    }
}