using DNSRetailOrders.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace ППР
{
    public partial class ProductForm : Form
    {
        private readonly ProductRow _product;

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

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbSize.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, выберите размер товара.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sizeId = (int)cmbSize.SelectedValue;
            int qty = (int)numQuantity.Value;
            string sizeName = cmbSize.Text;
            int maxQty = GetSelectedMaxQty(sizeId);

            if (qty > maxQty)
            {
                MessageBox.Show("На складе доступно только " + maxQty + " шт. этого размера.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CartItem existing = CartManager.Items.Find(x => x.ProductItemId == sizeId);

            if (existing != null)
            {
                if (existing.Quantity + qty > maxQty)
                {
                    MessageBox.Show("В корзине уже " + existing.Quantity + " шт. Добавить больше нельзя (на складе всего " + maxQty + " шт.).", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existing.Quantity += qty;
            }
            else
            {
                CartItem newItem = new CartItem
                {
                    ProductItemId = sizeId,
                    ProductId = _product.ProductId,
                    ProductName = _product.ProductName,
                    SizeValue = sizeName,
                    Quantity = qty,
                    UnitPrice = _product.PriceWithDiscount,
                    MaxAvailable = maxQty
                };

                CartManager.Items.Add(newItem);
            }

            MessageBox.Show("Товар добавлен в корзину!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private int GetSelectedMaxQty(int productItemId)
        {
            try
            {
                if (cmbSize.SelectedItem is DataRowView rowView)
                    return Convert.ToInt32(rowView["Quantity"]);
            }
            catch { }
            return 1;
        }
    }
}
