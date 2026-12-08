using DNSRetailOrders.Data;
using System;
using System.Windows.Forms;
using ППР.DNSRetailOrders.Models;

namespace ППР
{
    public partial class CartForm : Form
    {
        private readonly User _currentUser;

        public CartForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            SetupGrid();
            LoadCart();
        }

        private void SetupGrid()
        {
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add("ProductName", "Товар");
            dgvCart.Columns.Add("SizeValue", "Размер");
            dgvCart.Columns.Add("Quantity", "Кол-во");
            dgvCart.Columns.Add("UnitPrice", "Цена");
            dgvCart.Columns.Add("TotalPrice", "Сумма");

            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.ReadOnly = true;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToResizeColumns = false;
            dgvCart.AllowUserToOrderColumns = false;
            dgvCart.AllowUserToResizeRows = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.RowHeadersVisible = false;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        }

        private void LoadCart()
        {
            dgvCart.Rows.Clear();
            decimal total = 0;

            foreach (CartItem item in CartManager.Items)
            {
                dgvCart.Rows.Add(item.ProductName, item.SizeValue, item.Quantity, item.UnitPrice.ToString("F2"), item.TotalPrice.ToString("F2"));
                total += item.TotalPrice;
            }

            lblTotal.Text = "Итоговая сумма: " + total.ToString("F2") + " руб.";

            if (CartManager.Items.Count == 0)
                btnCheckout.Enabled = false;
            else
                btnCheckout.Enabled = true;
        }


        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (CartManager.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnCheckout.Enabled = false;
            btnCheckout.Text = "Сохранение...";
            Application.DoEvents();

            try
            {
                int clientId = 1; 

                OrderRepository.CreateOrder(clientId, CartManager.Items);

                MessageBox.Show("Заказ успешно оформлен! Остатки на складе обновлены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CartManager.Clear();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Enabled = true;
                btnCheckout.Text = "Оформить заказ";
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null) 
                return;

            int index = dgvCart.CurrentRow.Index;
            CartManager.Items.RemoveAt(index);
            LoadCart();
        }
    }
}
