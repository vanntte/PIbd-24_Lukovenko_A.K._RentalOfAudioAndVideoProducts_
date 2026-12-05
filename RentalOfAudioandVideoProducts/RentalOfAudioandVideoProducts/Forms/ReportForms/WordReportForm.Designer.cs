namespace RentalOfAudioandVideoProducts.Forms.ReportForms
{
    partial class WordReportForm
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
            checkBoxGenres = new CheckBox();
            checkBoxActors = new CheckBox();
            checkBoxPerformers = new CheckBox();
            checkBoxSellers = new CheckBox();
            checkBoxCustomers = new CheckBox();
            checkBoxProducts = new CheckBox();
            checkBoxRentalItems = new CheckBox();
            btnCreate = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 29);
            label1.Name = "label1";
            label1.Size = new Size(174, 20);
            label1.TabIndex = 0;
            label1.Text = "Выберите справочники";
            // 
            // checkBoxGenres
            // 
            checkBoxGenres.AutoSize = true;
            checkBoxGenres.Location = new Point(48, 75);
            checkBoxGenres.Name = "checkBoxGenres";
            checkBoxGenres.Size = new Size(81, 24);
            checkBoxGenres.TabIndex = 1;
            checkBoxGenres.Text = "Жанры";
            checkBoxGenres.UseVisualStyleBackColor = true;
            // 
            // checkBoxActors
            // 
            checkBoxActors.AutoSize = true;
            checkBoxActors.Location = new Point(48, 119);
            checkBoxActors.Name = "checkBoxActors";
            checkBoxActors.Size = new Size(82, 24);
            checkBoxActors.TabIndex = 2;
            checkBoxActors.Text = "Актеры";
            checkBoxActors.UseVisualStyleBackColor = true;
            // 
            // checkBoxPerformers
            // 
            checkBoxPerformers.AutoSize = true;
            checkBoxPerformers.Location = new Point(48, 165);
            checkBoxPerformers.Name = "checkBoxPerformers";
            checkBoxPerformers.Size = new Size(124, 24);
            checkBoxPerformers.TabIndex = 3;
            checkBoxPerformers.Text = "Исполнители";
            checkBoxPerformers.UseVisualStyleBackColor = true;
            // 
            // checkBoxSellers
            // 
            checkBoxSellers.AutoSize = true;
            checkBoxSellers.Location = new Point(48, 218);
            checkBoxSellers.Name = "checkBoxSellers";
            checkBoxSellers.Size = new Size(104, 24);
            checkBoxSellers.TabIndex = 4;
            checkBoxSellers.Text = "Продавцы";
            checkBoxSellers.UseVisualStyleBackColor = true;
            // 
            // checkBoxCustomers
            // 
            checkBoxCustomers.AutoSize = true;
            checkBoxCustomers.Location = new Point(48, 266);
            checkBoxCustomers.Name = "checkBoxCustomers";
            checkBoxCustomers.Size = new Size(91, 24);
            checkBoxCustomers.TabIndex = 5;
            checkBoxCustomers.Text = "Клиенты";
            checkBoxCustomers.UseVisualStyleBackColor = true;
            // 
            // checkBoxProducts
            // 
            checkBoxProducts.AutoSize = true;
            checkBoxProducts.Location = new Point(44, 312);
            checkBoxProducts.Name = "checkBoxProducts";
            checkBoxProducts.Size = new Size(108, 24);
            checkBoxProducts.TabIndex = 6;
            checkBoxProducts.Text = "Продукция";
            checkBoxProducts.UseVisualStyleBackColor = true;
            // 
            // checkBoxRentalItems
            // 
            checkBoxRentalItems.AutoSize = true;
            checkBoxRentalItems.Location = new Point(44, 361);
            checkBoxRentalItems.Name = "checkBoxRentalItems";
            checkBoxRentalItems.RightToLeft = RightToLeft.No;
            checkBoxRentalItems.Size = new Size(151, 24);
            checkBoxRentalItems.TabIndex = 7;
            checkBoxRentalItems.Text = "Позиции аренды";
            checkBoxRentalItems.UseVisualStyleBackColor = true;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(413, 142);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(134, 60);
            btnCreate.TabIndex = 8;
            btnCreate.Text = "Отчет";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // WordReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCreate);
            Controls.Add(checkBoxRentalItems);
            Controls.Add(checkBoxProducts);
            Controls.Add(checkBoxCustomers);
            Controls.Add(checkBoxSellers);
            Controls.Add(checkBoxPerformers);
            Controls.Add(checkBoxActors);
            Controls.Add(checkBoxGenres);
            Controls.Add(label1);
            Name = "WordReportForm";
            Text = "WordReportForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private CheckBox checkBoxGenres;
        private CheckBox checkBoxActors;
        private CheckBox checkBoxPerformers;
        private CheckBox checkBoxSellers;
        private CheckBox checkBoxCustomers;
        private CheckBox checkBoxProducts;
        private CheckBox checkBoxRentalItems;
        private Button btnCreate;
    }
}