using DNSRetailOrders.Data;
using System;
using System.Data;
using System.Windows.Forms;
using ППР.DNSRetailOrders.Models;

namespace ППР
{
    public partial class OrdersListForm : Form
    {
        private readonly User _currentUser;

        public OrdersListForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            SetupGrid();
            LoadOrders();
        }

        private void SetupGrid()
        {
            dgvOrders.Columns.Clear();
            dgvOrders.Columns.Add("OrderId", "ID");
            dgvOrders.Columns["OrderId"].Visible = false;
            dgvOrders.Columns.Add("OrderNumber", "Номер заказа");
            dgvOrders.Columns.Add("OrderDate", "Дата");
            dgvOrders.Columns.Add("ClientName", "Клиент");
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadOrders()
        {
            try
            {
                DataTable dt = OrderRepository.GetOrders();
                dgvOrders.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                    dgvOrders.Rows.Add(row["OrderId"], row["OrderNumber"], Convert.ToDateTime(row["OrderDate"]).ToString("dd.MM.yyyy"), row["ClientName"]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            int orderId = (int)dgvOrders.CurrentRow.Cells["OrderId"].Value;

            using (OrderDetailsForm details = new OrderDetailsForm(orderId, _currentUser))
            {
                details.ShowDialog();
                LoadOrders(); 
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) 
                return;

            int orderId = (int)dgvOrders.CurrentRow.Cells["OrderId"].Value;

            DialogResult res = MessageBox.Show("Вы уверены, что хотите удалить этот заказ? Остатки товаров будут возвращены на склад.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
                try
                {
                    OrderRepository.DeleteOrder(orderId);
                    MessageBox.Show("Заказ удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            using (Form1 catalog = new Form1(_currentUser))
                catalog.ShowDialog();
            LoadOrders(); 
        }
    }
}
