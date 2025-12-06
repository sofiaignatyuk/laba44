namespace ShopManagementSystem
{
    partial class ProductForm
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
            txtName = new TextBox();
            lblFinalPrice = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtDiscountPercent = new TextBox();
            txtPrice = new TextBox();
            btnOK = new Button();
            btnCancel = new Button();
            cmbDiscountType = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 19);
            label1.Name = "label1";
            label1.Size = new Size(147, 20);
            label1.TabIndex = 0;
            label1.Text = "Название продукта:";
            // 
            // txtName
            // 
            txtName.Location = new Point(178, 16);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 27);
            txtName.TabIndex = 1;
            // 
            // lblFinalPrice
            // 
            lblFinalPrice.AutoSize = true;
            lblFinalPrice.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblFinalPrice.Location = new Point(25, 146);
            lblFinalPrice.Name = "lblFinalPrice";
            lblFinalPrice.Size = new Size(121, 16);
            lblFinalPrice.TabIndex = 2;
            lblFinalPrice.Text = "Итоговая цена:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 116);
            label3.Name = "label3";
            label3.Size = new Size(150, 20);
            label3.TabIndex = 3;
            label3.Text = "Процент скидки (%):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 82);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(86, 20);
            label4.TabIndex = 4;
            label4.Text = "Тип скидки";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 50);
            label5.Name = "label5";
            label5.Size = new Size(129, 20);
            label5.TabIndex = 5;
            label5.Text = "Базовая цена ($):";
            // 
            // txtDiscountPercent
            // 
            txtDiscountPercent.Location = new Point(178, 119);
            txtDiscountPercent.Name = "txtDiscountPercent";
            txtDiscountPercent.Size = new Size(200, 27);
            txtDiscountPercent.TabIndex = 6;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(178, 50);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(200, 27);
            txtPrice.TabIndex = 8;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(90, 193);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(94, 29);
            btnOK.TabIndex = 9;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(190, 193);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // cmbDiscountType
            // 
            cmbDiscountType.FormattingEnabled = true;
            cmbDiscountType.Location = new Point(178, 85);
            cmbDiscountType.Name = "cmbDiscountType";
            cmbDiscountType.Size = new Size(200, 28);
            cmbDiscountType.TabIndex = 11;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 253);
            Controls.Add(cmbDiscountType);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(txtPrice);
            Controls.Add(txtDiscountPercent);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblFinalPrice);
            Controls.Add(txtName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProductForm";
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавить/Редактировать продукт";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private Label lblFinalPrice;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtDiscountPercent;
        private TextBox txtPrice;
        private Button btnOK;
        private Button btnCancel;
        private ComboBox cmbDiscountType;
    }
}