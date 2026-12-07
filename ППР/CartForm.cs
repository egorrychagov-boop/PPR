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

            // --- НАСТРОЙКИ ДЛЯ ЗАЩИТЫ ОТ ИЗМЕНЕНИЙ ---

            // 1. Запрещаем редактировать ячейки
            dgvCart.ReadOnly = true;

            // 2. Запрещаем добавлять пустые строки вручную (чтобы не было пустой строки внизу)
            dgvCart.AllowUserToAddRows = false;

            // 3. Запрещаем пользователю удалять строки через клавиатуру (Delete)
            dgvCart.AllowUserToDeleteRows = false;

            // 4. Запрещаем изменять ширину столбцов и их порядок
            dgvCart.AllowUserToResizeColumns = false;
            dgvCart.AllowUserToOrderColumns = false;

            // 5. Запрещаем изменять высоту строк
            dgvCart.AllowUserToResizeRows = false;

            // 6. Выделять только целую строку (а не отдельную ячейку)
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // 7. Скрываем заголовок строки (серый столбик слева)
            dgvCart.RowHeadersVisible = false;

            // 7. Убираем возможность пользователя менять размер самой колонки по двойному клику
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


        private void btnCheckout_Click(object sender, EventArgs e)
        {
            // Проверка на пустую корзину (хотя кнопка и так блокируется, но для надежности)
            if (CartManager.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Блокируем кнопку, чтобы избежать двойного нажатия (двойного заказа)
            btnCheckout.Enabled = false;
            btnCheckout.Text = "Сохранение...";
            Application.DoEvents();

            try
            {
                int clientId = 1; // Хардкод, но в рамках учебного проекта допустимо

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
                // Возвращаем кнопку обратно, если заказ не удался
                btnCheckout.Enabled = true;
                btnCheckout.Text = "Оформить заказ";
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
