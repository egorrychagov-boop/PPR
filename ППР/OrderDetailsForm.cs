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
    public partial class OrderDetailsForm : Form
    {
        private int _orderId;
        private User _currentUser;

        public OrderDetailsForm(int orderId, User user)
        {
            InitializeComponent();
            _orderId = orderId;
            _currentUser = user;
            SetupGrid();
            LoadDetails();
        }

        private void SetupGrid()
        {
            dgvItems.Columns.Clear();
            dgvItems.Columns.Add("OrderItemId", "ID");
            dgvItems.Columns["OrderItemId"].Visible = false;

            dgvItems.Columns.Add("ProductItemId", "PID"); // Скрытая колонка
            dgvItems.Columns["ProductItemId"].Visible = false;

            dgvItems.Columns.Add("ProductName", "Товар");
            dgvItems.Columns.Add("SizeValue", "Размер");
            dgvItems.Columns.Add("Quantity", "Кол-во");
            dgvItems.Columns.Add("UnitPrice", "Цена");
            dgvItems.Columns.Add("TotalItemPrice", "Сумма");
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.ReadOnly = true;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            btnDeleteItem.Visible = _currentUser.IsAdmin;
            dtpOrderDate.Visible = _currentUser.IsAdmin;
            btnSaveDate.Visible = _currentUser.IsAdmin;
            btnDeleteItem.Visible = _currentUser.IsAdmin;
        }

        private void LoadDetails()
        {
            try
            {
                DataTable dt = OrderRepository.GetOrderDetails(_orderId);
                dgvItems.Rows.Clear();
                decimal totalSum = 0;

                foreach (DataRow row in dt.Rows)
                {
                    dgvItems.Rows.Add(row["OrderItemId"], row["ProductItemId"], row["ProductName"], row["SizeValue"],
                                      row["Quantity"], Convert.ToDecimal(row["UnitPrice"]).ToString("F2"),
                                      Convert.ToDecimal(row["TotalItemPrice"]).ToString("F2"));
                    totalSum += Convert.ToDecimal(row["TotalItemPrice"]);
                }

                lblInfo.Text = "Заказ №: " + _orderId + " | Итоговая сумма: " + totalSum.ToString("F2") + " руб.";
                if (_currentUser.IsAdmin)
                {
                    // Получаем дату заказа
                    DataTable orderInfo = Db.ExecuteDataTable("SELECT OrderDate FROM Orders WHERE OrderId = @Id",
                        new System.Data.SqlClient.SqlParameter("@Id", _orderId));
                    if (orderInfo.Rows.Count > 0)
                    {
                        dtpOrderDate.Value = System.Convert.ToDateTime(orderInfo.Rows[0]["OrderDate"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки состава: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null) return;

            // Проверка: не удаляем ли мы последнюю позицию
            if (dgvItems.Rows.Count == 1)
            {
                DialogResult confirm = MessageBox.Show("Это последняя позиция в заказе. Удалить весь заказ целиком?",
                    "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        OrderRepository.DeleteOrder(_orderId);
                        DialogResult = DialogResult.OK; // Чтобы список заказов обновился
                        Close();
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                }
                return;
            }
            if (dgvItems.CurrentRow == null) return;

            int orderItemId = (int)dgvItems.CurrentRow.Cells["OrderItemId"].Value;
            int productItemId = (int)dgvItems.CurrentRow.Cells["ProductItemId"].Value;
            int qty = (int)dgvItems.CurrentRow.Cells["Quantity"].Value;

            DialogResult res = MessageBox.Show("Удалить эту позицию из заказа? Товар вернется на склад.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                try
                {
                    OrderRepository.DeleteOrderItem(orderItemId, productItemId, qty);
                    MessageBox.Show("Позиция удалена, остаток возвращен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDetails(); // Обновляем таблицу
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления позиции: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSaveDate_Click(object sender, EventArgs e)
        {
            try
            {
                OrderRepository.UpdateOrderDate(_orderId, dtpOrderDate.Value);
                MessageBox.Show("Дата заказа успешно изменена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка сохранения даты: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    
}
