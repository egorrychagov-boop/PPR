using DNSRetailOrders.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ППР
{
    public partial class ProductForm : Form
    {
        private ProductRow _product;
        
        public ProductForm(ProductRow product)
        {
            InitializeComponent();
            _product = product;

            lblProductName.Text = _product.ProductName;
            lblPrice.Text = "Цена: " + _product.PriceWithDiscount.ToString("F2") + " руб.";
            numQuantity.Minimum = 1;
            LoadSizes();
        }

        private void LoadSizes()
        {
            try
            {
                DataTable sizes = ProductRepository.GetAvailableSizes(_product.ProductId);
                cmbSize.DataSource = sizes;
                cmbSize.DisplayMember = "SizeValue";
                cmbSize.ValueMember = "ProductItemId";

                if (sizes.Rows.Count == 0)
                {
                    MessageBox.Show("Нет доступных размеров в наличии.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnAdd.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки размеров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Проверка на выбранный размер (защита от NullReferenceException)
            if (cmbSize.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, выберите размер товара.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sizeId = (int)cmbSize.SelectedValue;
            int qty = (int)numQuantity.Value;
            string sizeName = cmbSize.Text;
            int maxQty = GetSelectedMaxQty(sizeId);

            // 2. Проверка на превышение остатка
            if (qty > maxQty)
            {
                MessageBox.Show("На складе доступно только " + maxQty + " шт. этого размера.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем, есть ли уже такой товар в корзине
            CartItem existing = CartManager.Items.Find(x => x.ProductItemId == sizeId);

            if (existing != null)
            {
                // 3. Проверка суммарного количества в корзине
                if (existing.Quantity + qty > maxQty)
                {
                    MessageBox.Show("В корзине уже " + existing.Quantity + " шт. Добавить больше нельзя (на складе всего " + maxQty + " шт.).",
                        "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existing.Quantity += qty;
            }
            else
            {
                CartItem newItem = new CartItem();
                newItem.ProductItemId = sizeId;
                newItem.ProductId = _product.ProductId;
                newItem.ProductName = _product.ProductName;
                newItem.SizeValue = sizeName;
                newItem.Quantity = qty;
                newItem.UnitPrice = _product.PriceWithDiscount;
                newItem.MaxAvailable = maxQty;

                CartManager.Items.Add(newItem);
            }

            MessageBox.Show("Товар добавлен в корзину!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();

        }

        private int GetSelectedMaxQty(int productItemId)
        {
            try
            {
                // Получаем текущую строку из ComboBox
                if (cmbSize.SelectedItem is System.Data.DataRowView rowView)
                {
                    // Колонка "Quantity" есть в запросе ProductRepository.GetAvailableSizes
                    return Convert.ToInt32(rowView["Quantity"]);
                }
            }
            catch
            {
                // Если что-то пошло не так, возвращаем 1 как безопасный минимум
            }
            return 1;
        }
    }
}
