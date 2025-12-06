using System;
using System.Windows.Forms;
using ShopManagementSystem.Models;

namespace ShopManagementSystem
{
    public partial class ProductForm : Form
    {
        public Product Product { get; private set; }

        // Конструктор для добавления нового продукта
        public ProductForm()
        {
            InitializeComponent();
            InitializeControls();
            this.Text = "Добавить продукт";

            // ПОДКЛЮЧАЕМ ОБРАБОТЧИКИ КНОПОК
            btnOK.Click += btnOK_Click;
            btnCancel.Click += btnCancel_Click;
        }

        // Конструктор для редактирования (ПЕРЕГРУЗКА)
        public ProductForm(Product existingProduct) : this()
        {
            this.Text = "Редактировать продукт";

            // Заполняем поля данными продукта
            txtName.Text = existingProduct.Name;
            txtPrice.Text = existingProduct.BasePrice.ToString("F2");

            // Настраиваем скидку
            if (existingProduct.Discount is PercentDiscount percentDiscount)
            {
                cmbDiscountType.SelectedIndex = 1;
                txtDiscountPercent.Text = percentDiscount.GetPercent().ToString();
            }
            else
            {
                cmbDiscountType.SelectedIndex = 0;
            }

            UpdateFinalPrice();
        }

        private void InitializeControls()
        {
            // Заполняем ComboBox
            cmbDiscountType.Items.Add("Без скидки");
            cmbDiscountType.Items.Add("Процентная скидка");
            cmbDiscountType.SelectedIndex = 0;

            // Подписываемся на события изменения текста
            txtPrice.TextChanged += (s, e) => UpdateFinalPrice();
            txtDiscountPercent.TextChanged += (s, e) => UpdateFinalPrice();
            cmbDiscountType.SelectedIndexChanged += CmbDiscountType_SelectedIndexChanged;

            // Настраиваем валидацию ввода
            ConfigureInputValidation();
        }

        private void ConfigureInputValidation()
        {
            // Для цены разрешаем только цифры и точку
            txtPrice.KeyPress += (s, e) =>
            {
                char c = e.KeyChar;
                if (!char.IsDigit(c) && c != 8 && c != '.')
                {
                    e.Handled = true;
                }

                // Точка может быть только одна
                if (c == '.' && txtPrice.Text.Contains("."))
                {
                    e.Handled = true;
                }
            };

            // Для процента скидки разрешаем только цифры
            txtDiscountPercent.KeyPress += (s, e) =>
            {
                char c = e.KeyChar;
                if (!char.IsDigit(c) && c != 8)
                {
                    e.Handled = true;
                }
            };
        }

        private void CmbDiscountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Включаем поле процента только для процентной скидки
            txtDiscountPercent.Enabled = (cmbDiscountType.SelectedIndex == 1);
            UpdateFinalPrice();
        }

        private void UpdateFinalPrice()
        {
            try
            {
                if (double.TryParse(txtPrice.Text, out double price) && price > 0)
                {
                    IDiscount discount = CreateDiscountFromUI();
                    double finalPrice = discount.CalculatePrice(price);
                    lblFinalPrice.Text = $"Итоговая цена: {finalPrice:F2}$";
                }
                else
                {
                    lblFinalPrice.Text = "Итоговая цена: --";
                }
            }
            catch
            {
                lblFinalPrice.Text = "Итоговая цена: --";
            }
        }

        private IDiscount CreateDiscountFromUI()
        {
            if (cmbDiscountType.SelectedIndex == 0)
            {
                return new NoDiscount();
            }
            else
            {
                if (double.TryParse(txtDiscountPercent.Text, out double percent))
                {
                    return new PercentDiscount(percent);
                }
                else
                {
                    return new NoDiscount();
                }
            }
        }

        private bool ValidateInput()
        {
            // 1. Проверка названия
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название продукта",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }

            // 2. Проверка цены
            if (!double.TryParse(txtPrice.Text, out double price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену (больше 0)",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrice.Focus();
                return false;
            }

            // 3. Проверка процента скидки
            if (cmbDiscountType.SelectedIndex == 1)
            {
                if (!double.TryParse(txtDiscountPercent.Text, out double percent))
                {
                    MessageBox.Show("Введите процент скидки",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDiscountPercent.Focus();
                    return false;
                }

                if (percent < 0 || percent > 100)
                {
                    MessageBox.Show("Процент скидки должен быть от 0 до 100",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDiscountPercent.Focus();
                    return false;
                }
            }

            return true; // Все проверки пройдены
        }

        // ОБРАБОТЧИК КНОПКИ OK
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                string name = txtName.Text.Trim();
                double price = double.Parse(txtPrice.Text);
                IDiscount discount = CreateDiscountFromUI();

                // Создаем продукт
                Product = new Product(name, price, discount);

                // Закрываем форму с результатом OK
                DialogResult = DialogResult.OK;
                this.Close(); // ЯВНО ЗАКРЫВАЕМ ФОРМУ
            }
        }

        // ОБРАБОТЧИК КНОПКИ ОТМЕНА
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close(); // ЯВНО ЗАКРЫВАЕМ ФОРМУ
        }
    }
}