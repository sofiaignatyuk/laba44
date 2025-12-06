namespace ShopManagementSystem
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
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            загрузитьИзФайлаToolStripMenuItem = new ToolStripMenuItem();
            сохранитьВФайлToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            выходToolStripMenuItem = new ToolStripMenuItem();
            продуктыToolStripMenuItem = new ToolStripMenuItem();
            добавитьПродуктToolStripMenuItem = new ToolStripMenuItem();
            редактироватьПродуктToolStripMenuItem = new ToolStripMenuItem();
            удалитьПродуктToolStripMenuItem = new ToolStripMenuItem();
            dataGridViewProducts = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colBasePrice = new DataGridViewTextBoxColumn();
            colDiscount = new DataGridViewTextBoxColumn();
            colFinalPrice = new DataGridViewTextBoxColumn();
            colSavings = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            btnSaveToFile = new Button();
            btnLoadFromFile = new Button();
            btnLoadSample = new Button();
            btnSortByPrice = new Button();
            btnSortByName = new Button();
            btnFindCheapest = new Button();
            btnDeleteProduct = new Button();
            btnEditProduct = new Button();
            btnAddProduct = new Button();
            toolStripStatusLabel1 = new StatusStrip();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, продуктыToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1081, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { загрузитьИзФайлаToolStripMenuItem, сохранитьВФайлToolStripMenuItem, toolStripSeparator1, выходToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(59, 24);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // загрузитьИзФайлаToolStripMenuItem
            // 
            загрузитьИзФайлаToolStripMenuItem.Name = "загрузитьИзФайлаToolStripMenuItem";
            загрузитьИзФайлаToolStripMenuItem.Size = new Size(227, 26);
            загрузитьИзФайлаToolStripMenuItem.Text = "Загрузить из файла";
            // 
            // сохранитьВФайлToolStripMenuItem
            // 
            сохранитьВФайлToolStripMenuItem.Name = "сохранитьВФайлToolStripMenuItem";
            сохранитьВФайлToolStripMenuItem.Size = new Size(227, 26);
            сохранитьВФайлToolStripMenuItem.Text = "Сохранить в файл";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(224, 6);
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(227, 26);
            выходToolStripMenuItem.Text = "Выход";
            // 
            // продуктыToolStripMenuItem
            // 
            продуктыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { добавитьПродуктToolStripMenuItem, редактироватьПродуктToolStripMenuItem, удалитьПродуктToolStripMenuItem });
            продуктыToolStripMenuItem.Name = "продуктыToolStripMenuItem";
            продуктыToolStripMenuItem.Size = new Size(91, 24);
            продуктыToolStripMenuItem.Text = "Продукты";
            // 
            // добавитьПродуктToolStripMenuItem
            // 
            добавитьПродуктToolStripMenuItem.Name = "добавитьПродуктToolStripMenuItem";
            добавитьПродуктToolStripMenuItem.Size = new Size(253, 26);
            добавитьПродуктToolStripMenuItem.Text = "Добавить продукт";
            // 
            // редактироватьПродуктToolStripMenuItem
            // 
            редактироватьПродуктToolStripMenuItem.Name = "редактироватьПродуктToolStripMenuItem";
            редактироватьПродуктToolStripMenuItem.Size = new Size(253, 26);
            редактироватьПродуктToolStripMenuItem.Text = "Редактировать продукт";
            // 
            // удалитьПродуктToolStripMenuItem
            // 
            удалитьПродуктToolStripMenuItem.Name = "удалитьПродуктToolStripMenuItem";
            удалитьПродуктToolStripMenuItem.Size = new Size(253, 26);
            удалитьПродуктToolStripMenuItem.Text = "Удалить продукт";
            // 
            // dataGridViewProducts
            // 
            dataGridViewProducts.AllowUserToAddRows = false;
            dataGridViewProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProducts.Columns.AddRange(new DataGridViewColumn[] { colName, colBasePrice, colDiscount, colFinalPrice, colSavings });
            dataGridViewProducts.Location = new Point(63, 123);
            dataGridViewProducts.Name = "dataGridViewProducts";
            dataGridViewProducts.RowHeadersWidth = 51;
            dataGridViewProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProducts.Size = new Size(672, 294);
            dataGridViewProducts.TabIndex = 1;
            // 
            // colName
            // 
            colName.HeaderText = "Название";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.Width = 150;
            // 
            // colBasePrice
            // 
            colBasePrice.HeaderText = "Базовая цена";
            colBasePrice.MinimumWidth = 6;
            colBasePrice.Name = "colBasePrice";
            colBasePrice.Width = 125;
            // 
            // colDiscount
            // 
            colDiscount.HeaderText = "Скидка";
            colDiscount.MinimumWidth = 6;
            colDiscount.Name = "colDiscount";
            colDiscount.Width = 120;
            // 
            // colFinalPrice
            // 
            colFinalPrice.HeaderText = "Итоговая цена";
            colFinalPrice.MinimumWidth = 6;
            colFinalPrice.Name = "colFinalPrice";
            colFinalPrice.Width = 125;
            // 
            // colSavings
            // 
            colSavings.HeaderText = "Экономия";
            colSavings.MinimumWidth = 6;
            colSavings.Name = "colSavings";
            colSavings.Width = 125;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSaveToFile);
            groupBox1.Controls.Add(btnLoadFromFile);
            groupBox1.Controls.Add(btnLoadSample);
            groupBox1.Controls.Add(btnSortByPrice);
            groupBox1.Controls.Add(btnSortByName);
            groupBox1.Controls.Add(btnFindCheapest);
            groupBox1.Controls.Add(btnDeleteProduct);
            groupBox1.Controls.Add(btnEditProduct);
            groupBox1.Controls.Add(btnAddProduct);
            groupBox1.Location = new Point(63, 444);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(705, 161);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Управление продуктами";
            // 
            // btnSaveToFile
            // 
            btnSaveToFile.Location = new Point(19, 105);
            btnSaveToFile.Name = "btnSaveToFile";
            btnSaveToFile.Size = new Size(204, 30);
            btnSaveToFile.TabIndex = 8;
            btnSaveToFile.Text = "Сохранить в файл";
            btnSaveToFile.UseVisualStyleBackColor = true;
            // 
            // btnLoadFromFile
            // 
            btnLoadFromFile.Location = new Point(259, 105);
            btnLoadFromFile.Name = "btnLoadFromFile";
            btnLoadFromFile.Size = new Size(209, 30);
            btnLoadFromFile.TabIndex = 7;
            btnLoadFromFile.Text = "Загрузить из файла";
            btnLoadFromFile.UseVisualStyleBackColor = true;
            // 
            // btnLoadSample
            // 
            btnLoadSample.Location = new Point(494, 105);
            btnLoadSample.Name = "btnLoadSample";
            btnLoadSample.Size = new Size(178, 30);
            btnLoadSample.TabIndex = 6;
            btnLoadSample.Text = "Загрузить пример";
            btnLoadSample.UseVisualStyleBackColor = true;
            // 
            // btnSortByPrice
            // 
            btnSortByPrice.Location = new Point(494, 69);
            btnSortByPrice.Name = "btnSortByPrice";
            btnSortByPrice.Size = new Size(178, 30);
            btnSortByPrice.TabIndex = 5;
            btnSortByPrice.Text = "Сортировать по цене";
            btnSortByPrice.UseVisualStyleBackColor = true;
            // 
            // btnSortByName
            // 
            btnSortByName.Location = new Point(259, 69);
            btnSortByName.Name = "btnSortByName";
            btnSortByName.Size = new Size(209, 30);
            btnSortByName.TabIndex = 4;
            btnSortByName.Text = "Сортировать по имени";
            btnSortByName.UseVisualStyleBackColor = true;
            // 
            // btnFindCheapest
            // 
            btnFindCheapest.Location = new Point(19, 69);
            btnFindCheapest.Name = "btnFindCheapest";
            btnFindCheapest.Size = new Size(204, 30);
            btnFindCheapest.TabIndex = 3;
            btnFindCheapest.Text = " Найти самый дешевый";
            btnFindCheapest.UseVisualStyleBackColor = true;
            // 
            // btnDeleteProduct
            // 
            btnDeleteProduct.Location = new Point(494, 33);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(178, 30);
            btnDeleteProduct.TabIndex = 2;
            btnDeleteProduct.Text = "Удалить продукт";
            btnDeleteProduct.UseVisualStyleBackColor = true;
            // 
            // btnEditProduct
            // 
            btnEditProduct.Location = new Point(259, 33);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new Size(209, 30);
            btnEditProduct.TabIndex = 1;
            btnEditProduct.Text = "Редактировать продукт";
            btnEditProduct.UseVisualStyleBackColor = true;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(19, 33);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(204, 30);
            btnAddProduct.TabIndex = 0;
            btnAddProduct.Text = "Добавить продукт";
            btnAddProduct.UseVisualStyleBackColor = true;
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.ImageScalingSize = new Size(20, 20);
            toolStripStatusLabel1.Location = new Point(0, 658);
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(1081, 24);
            toolStripStatusLabel1.TabIndex = 3;
            toolStripStatusLabel1.Text = "statusStrip1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1081, 682);
            Controls.Add(toolStripStatusLabel1);
            Controls.Add(groupBox1);
            Controls.Add(dataGridViewProducts);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private DataGridView dataGridViewProducts;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem загрузитьИзФайлаToolStripMenuItem;
        private ToolStripMenuItem сохранитьВФайлToolStripMenuItem;
        private ToolStripMenuItem продуктыToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem добавитьПродуктToolStripMenuItem;
        private ToolStripMenuItem редактироватьПродуктToolStripMenuItem;
        private ToolStripMenuItem удалитьПродуктToolStripMenuItem;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colBasePrice;
        private DataGridViewTextBoxColumn colDiscount;
        private DataGridViewTextBoxColumn colFinalPrice;
        private DataGridViewTextBoxColumn colSavings;
        private GroupBox groupBox1;
        private Button btnEditProduct;
        private Button btnAddProduct;
        private Button btnSaveToFile;
        private Button btnLoadFromFile;
        private Button btnLoadSample;
        private Button btnSortByPrice;
        private Button btnSortByName;
        private Button btnFindCheapest;
        private Button btnDeleteProduct;
        private StatusStrip toolStripStatusLabel1;
    }
}
