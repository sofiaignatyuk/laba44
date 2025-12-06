using System;
using System.Windows.Forms;
using ShopManagementSystem.Models;
using System.IO;

namespace ShopManagementSystem
{
    public partial class Form1 : Form
    {
        private Shop _shop = new Shop();

        public Form1()
        {
            InitializeComponent();
            InitializeDataGridView();
            UpdateStatus();

            // Подключаем обработчики событий
            ConnectEventHandlers();
        }

        private void ConnectEventHandlers()
        {
            // Кнопки
            if (btnAddProduct != null) btnAddProduct.Click += btnAddProduct_Click;
            if (btnEditProduct != null) btnEditProduct.Click += btnEditProduct_Click;
            if (btnDeleteProduct != null) btnDeleteProduct.Click += btnDeleteProduct_Click;
            if (btnFindCheapest != null) btnFindCheapest.Click += btnFindCheapest_Click;
            if (btnSortByName != null) btnSortByName.Click += btnSortByName_Click;
            if (btnSortByPrice != null) btnSortByPrice.Click += btnSortByPrice_Click;
            if (btnSaveToFile != null) btnSaveToFile.Click += btnSaveToFile_Click;
            if (btnLoadFromFile != null) btnLoadFromFile.Click += btnLoadFromFile_Click;
            if (btnLoadSample != null) btnLoadSample.Click += btnLoadSample_Click;

            // Пункты меню - ПРОВЕРЬТЕ ФАКТИЧЕСКИЕ ИМЕНА!
            // Если у вас имена на русском, используйте их:
            // loadToolStripMenuItem -> загрузкаToolStripMenuItem и т.д.

            // Для теста - закомментируем проблемные строки
            /*
            if (loadToolStripMenuItem != null) loadToolStripMenuItem.Click += loadToolStripMenuItem_Click;
            if (saveToolStripMenuItem != null) saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            if (exitToolStripMenuItem != null) exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            if (addToolStripMenuItem != null) addToolStripMenuItem.Click += btnAddProduct_Click;
            if (editToolStripMenuItem != null) editToolStripMenuItem.Click += btnEditProduct_Click;
            if (deleteToolStripMenuItem != null) deleteToolStripMenuItem.Click += btnDeleteProduct_Click;
            */
        }

        private void InitializeDataGridView()
        {
            if (dataGridViewProducts == null) return;

            dataGridViewProducts.AutoGenerateColumns = false;
            dataGridViewProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProducts.Columns.Clear();

            // Простые колонки без привязки данных
            dataGridViewProducts.Columns.Add("Name", "Название");
            dataGridViewProducts.Columns.Add("BasePrice", "Базовая цена");
            dataGridViewProducts.Columns.Add("Discount", "Скидка");
            dataGridViewProducts.Columns.Add("FinalPrice", "Итоговая цена");
            dataGridViewProducts.Columns.Add("Savings", "Экономия");
        }

        private void UpdateDataGridView()
        {
            if (dataGridViewProducts == null) return;

            dataGridViewProducts.Rows.Clear();

            foreach (var product in _shop.Products)
            {
                dataGridViewProducts.Rows.Add(
                    product.Name,
                    product.BasePrice.ToString("F2"),
                    product.GetDiscountDescription(),
                    product.GetFinalPrice().ToString("F2"),
                    product.GetDiscountAmount().ToString("F2")
                );
            }

            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (toolStripStatusLabel1 != null)
            {
                toolStripStatusLabel1.Text = $"Продуктов: {_shop.GetProductCount()}";
            }
        }

        private void LoadSampleData()
        {
            _shop.AddProduct(new Product("Ноутбук", 999.99, new NoDiscount()));
            _shop.AddProduct(new Product("Беспроводная мышь", 29.99, new PercentDiscount(10)));
            _shop.AddProduct(new Product("Механическая клавиатура", 129.99, new PercentDiscount(15)));
            _shop.AddProduct(new Product("Монитор 24 дюйма", 199.99, new PercentDiscount(20)));
            _shop.AddProduct(new Product("USB кабель", 9.99, new NoDiscount()));

            UpdateDataGridView();
        }

        // ========== ОБРАБОТЧИКИ СОБЫТИЙ ==========

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var form = new ProductForm();
            if (form.ShowDialog() == DialogResult.OK && form.Product != null)
            {
                _shop.AddProduct(form.Product);
                UpdateDataGridView();
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите продукт для редактирования");
                return;
            }

            int index = dataGridViewProducts.SelectedRows[0].Index;
            var product = _shop.Products[index];

            var form = new ProductForm(product);
            if (form.ShowDialog() == DialogResult.OK && form.Product != null)
            {
                _shop.UpdateProduct(index, form.Product);
                UpdateDataGridView();
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите продукт для удаления");
                return;
            }

            int index = dataGridViewProducts.SelectedRows[0].Index;
            string name = _shop.Products[index].Name;

            if (MessageBox.Show($"Удалить продукт '{name}'?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _shop.RemoveProductAt(index);
                UpdateDataGridView();
            }
        }

        private void btnFindCheapest_Click(object sender, EventArgs e)
        {
            var cheapest = _shop.FindCheapestProduct();
            if (cheapest != null)
            {
                MessageBox.Show($"Самый дешевый: {cheapest.Name} - {cheapest.GetFinalPrice():F2}$");
            }
            else
            {
                MessageBox.Show("Нет продуктов");
            }
        }

        private void btnSortByName_Click(object sender, EventArgs e)
        {
            _shop.SortByName();
            UpdateDataGridView();
        }

        private void btnSortByPrice_Click(object sender, EventArgs e)
        {
            _shop.SortByPrice();
            UpdateDataGridView();
        }

        private void btnSaveToFile_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _shop.SaveToFile(dialog.FileName);
                    MessageBox.Show("Сохранено!");
                }
            }
        }

        private void btnLoadFromFile_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _shop.LoadFromFile(dialog.FileName);
                    UpdateDataGridView();
                    MessageBox.Show("Загружено!");
                }
            }
        }

        private void btnLoadSample_Click(object sender, EventArgs e)
        {
            LoadSampleData();
        }

        // Обработчики для меню - временно отключены
        /*
        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnLoadFromFile_Click(sender, e);
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnSaveToFile_Click(sender, e);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        */
    }
}