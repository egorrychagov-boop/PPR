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
using ППР.DNSRetailOrders.Models;

namespace ППР
{
    public partial class CartForm : Form
    {
        private User _currentUser;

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


        private void btnCheckout_Click(object sender, EventArgs e)
        {
            try
            {
                // Хардкод ClientId = 1. В реальности тут нужно открывать форму выбора клиента.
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
        
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null) return;
            int index = dgvCart.CurrentRow.Index;
            CartManager.Items.RemoveAt(index);
            LoadCart();
        }
    }
}
