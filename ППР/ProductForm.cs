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
            int sizeId = (int)cmbSize.SelectedValue;
            int qty = (int)numQuantity.Value;
            string sizeName = cmbSize.Text;
            int maxQty = GetSelectedMaxQty(sizeId);
            if (qty > maxQty)
            {
                MessageBox.Show($"На складе доступно только {maxQty} шт. этого размера.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Проверяем, есть ли уже такой товар в корзине
            CartItem existing = CartManager.Items.Find(x => x.ProductItemId == sizeId);
            if (existing != null)
            {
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
                newItem.UnitPrice = _product.PriceWithDiscount; // Берем цену СО СКИДКОЙ!

                // Получаем остаток из таблицы размеров, чтобы не продать больше, чем есть
                newItem.MaxAvailable = GetSelectedMaxQty(sizeId);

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
