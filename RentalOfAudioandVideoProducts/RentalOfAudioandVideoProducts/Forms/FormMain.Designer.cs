namespace RentalOfAudioandVideoProducts
{
    partial class FormMain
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
            menuStrip1 = new MenuStrip();
            listsToolStripMenuItem = new ToolStripMenuItem();
            actorsToolStripMenuItem = new ToolStripMenuItem();
            genresToolStripMenuItem = new ToolStripMenuItem();
            customersToolStripMenuItem = new ToolStripMenuItem();
            sellersToolStripMenuItem = new ToolStripMenuItem();
            productsToolStripMenuItem = new ToolStripMenuItem();
            rentalItemsToolStripMenuItem = new ToolStripMenuItem();
            performersToolStripMenuItem = new ToolStripMenuItem();
            operationsToolStripMenuItem = new ToolStripMenuItem();
            rentalsToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            wordToolStripMenuItem = new ToolStripMenuItem();
            pdfToolStripMenuItem = new ToolStripMenuItem();
            excelToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { listsToolStripMenuItem, operationsToolStripMenuItem, reportsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // listsToolStripMenuItem
            // 
            listsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { actorsToolStripMenuItem, genresToolStripMenuItem, customersToolStripMenuItem, sellersToolStripMenuItem, productsToolStripMenuItem, rentalItemsToolStripMenuItem, performersToolStripMenuItem });
            listsToolStripMenuItem.Name = "listsToolStripMenuItem";
            listsToolStripMenuItem.Size = new Size(117, 24);
            listsToolStripMenuItem.Text = "Справочники";
            // 
            // actorsToolStripMenuItem
            // 
            actorsToolStripMenuItem.Name = "actorsToolStripMenuItem";
            actorsToolStripMenuItem.Size = new Size(190, 26);
            actorsToolStripMenuItem.Text = "Актеры";
            actorsToolStripMenuItem.Click += actorsToolStripMenuItem_Click;
            // 
            // genresToolStripMenuItem
            // 
            genresToolStripMenuItem.Name = "genresToolStripMenuItem";
            genresToolStripMenuItem.Size = new Size(190, 26);
            genresToolStripMenuItem.Text = "Жанры";
            genresToolStripMenuItem.Click += genresToolStripMenuItem_Click;
            // 
            // customersToolStripMenuItem
            // 
            customersToolStripMenuItem.Name = "customersToolStripMenuItem";
            customersToolStripMenuItem.Size = new Size(190, 26);
            customersToolStripMenuItem.Text = "Клиенты";
            customersToolStripMenuItem.Click += customersToolStripMenuItem_Click;
            // 
            // sellersToolStripMenuItem
            // 
            sellersToolStripMenuItem.Name = "sellersToolStripMenuItem";
            sellersToolStripMenuItem.Size = new Size(190, 26);
            sellersToolStripMenuItem.Text = "Продавцы";
            sellersToolStripMenuItem.Click += sellersToolStripMenuItem_Click;
            // 
            // productsToolStripMenuItem
            // 
            productsToolStripMenuItem.Name = "productsToolStripMenuItem";
            productsToolStripMenuItem.Size = new Size(190, 26);
            productsToolStripMenuItem.Text = "Продукция";
            productsToolStripMenuItem.Click += productsToolStripMenuItem_Click;
            // 
            // rentalItemsToolStripMenuItem
            // 
            rentalItemsToolStripMenuItem.Name = "rentalItemsToolStripMenuItem";
            rentalItemsToolStripMenuItem.Size = new Size(190, 26);
            rentalItemsToolStripMenuItem.Text = "Аренда (чеки)";
            rentalItemsToolStripMenuItem.Click += rentalItemsToolStripMenuItem_Click;
            // 
            // performersToolStripMenuItem
            // 
            performersToolStripMenuItem.Name = "performersToolStripMenuItem";
            performersToolStripMenuItem.Size = new Size(190, 26);
            performersToolStripMenuItem.Text = "Исполнители";
            performersToolStripMenuItem.Click += performersToolStripMenuItem_Click;
            // 
            // operationsToolStripMenuItem
            // 
            operationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { rentalsToolStripMenuItem });
            operationsToolStripMenuItem.Name = "operationsToolStripMenuItem";
            operationsToolStripMenuItem.Size = new Size(95, 24);
            operationsToolStripMenuItem.Text = "Операции";
            // 
            // rentalsToolStripMenuItem
            // 
            rentalsToolStripMenuItem.Name = "rentalsToolStripMenuItem";
            rentalsToolStripMenuItem.Size = new Size(144, 26);
            rentalsToolStripMenuItem.Text = "Аренда";
            rentalsToolStripMenuItem.Click += rentalsToolStripMenuItem_Click;
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { wordToolStripMenuItem, pdfToolStripMenuItem, excelToolStripMenuItem });
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(73, 24);
            reportsToolStripMenuItem.Text = "Отчеты";
            // 
            // wordToolStripMenuItem
            // 
            wordToolStripMenuItem.Name = "wordToolStripMenuItem";
            wordToolStripMenuItem.Size = new Size(224, 26);
            wordToolStripMenuItem.Text = "word";
            wordToolStripMenuItem.Click += wordToolStripMenuItem_Click;
            // 
            // pdfToolStripMenuItem
            // 
            pdfToolStripMenuItem.Name = "pdfToolStripMenuItem";
            pdfToolStripMenuItem.Size = new Size(224, 26);
            pdfToolStripMenuItem.Text = "pdf";
            pdfToolStripMenuItem.Click += pdfToolStripMenuItem_Click;
            // 
            // excelToolStripMenuItem
            // 
            excelToolStripMenuItem.Name = "excelToolStripMenuItem";
            excelToolStripMenuItem.Size = new Size(224, 26);
            excelToolStripMenuItem.Text = "excel";
            excelToolStripMenuItem.Click += excelToolStripMenuItem_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Аренда аудио- и видеопродукции";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem listsToolStripMenuItem;
        private ToolStripMenuItem actorsToolStripMenuItem;
        private ToolStripMenuItem genresToolStripMenuItem;
        private ToolStripMenuItem customersToolStripMenuItem;
        private ToolStripMenuItem sellersToolStripMenuItem;
        private ToolStripMenuItem productsToolStripMenuItem;
        private ToolStripMenuItem rentalItemsToolStripMenuItem;
        private ToolStripMenuItem performersToolStripMenuItem;
        private ToolStripMenuItem operationsToolStripMenuItem;
        private ToolStripMenuItem rentalsToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem wordToolStripMenuItem;
        private ToolStripMenuItem pdfToolStripMenuItem;
        private ToolStripMenuItem excelToolStripMenuItem;
    }
}
