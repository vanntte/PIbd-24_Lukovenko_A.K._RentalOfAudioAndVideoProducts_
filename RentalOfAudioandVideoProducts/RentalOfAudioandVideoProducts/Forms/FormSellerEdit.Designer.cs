namespace RentalOfAudioandVideoProducts.Forms
{
    partial class FormSellerEdit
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
            TextBoxName = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 46);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 0;
            label1.Text = "ФИО продавца";
            // 
            // TextBoxName
            // 
            TextBoxName.Location = new Point(264, 46);
            TextBoxName.Name = "TextBoxName";
            TextBoxName.Size = new Size(165, 27);
            TextBoxName.TabIndex = 1;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(57, 144);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(133, 53);
            buttonSave.TabIndex = 2;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(264, 144);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(125, 53);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormSellerEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(TextBoxName);
            Controls.Add(label1);
            Name = "FormSellerEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Продавец";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox TextBoxName;
        private Button buttonSave;
        private Button buttonCancel;
    }
}