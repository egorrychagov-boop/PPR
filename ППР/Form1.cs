using DNSRetailOrders.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ППР.DNSRetailOrders.Models;

namespace ППР
{
    public partial class Form1 : Form
    {
        private User _currentUser;
        private List<ProductRow> _catalog;

        public Form1(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            Text = "ООО «ДНСРитейл» — Каталог товаров";

            _catalog = new List<ProductRow>();
            SetupUI();
            LoadCategories();
            LoadCatalog();
        }

        private void SetupUI()
        {
            bool isAuthorized = _currentUser != null;
            bool isStaff = _currentUser != null && (_currentUser.IsManager || _currentUser.IsAdmin);

            // По ТЗ 3.2.3: неавторизованный не видит поиск и фильтры
            txtSearch.Visible = isAuthorized;
            cmbCategory.Visible = isAuthorized;
            cmbSort.Visible = isAuthorized;
            btnCart.Visible = isAuthorized;

            btnOrders.Visible = isStaff;
            btnLogin.Visible = !isAuthorized;
            btnLogout.Visible = isAuthorized;

            lblUser.Text = isAuthorized ? _currentUser.FullName : "Гость";

            // Настраиваем колонки DataGridView, если их нет
            if (dgvCatalog.Columns.Count == 0)
            {
                dgvCatalog.Columns.Add("ProductId", "ID");
                dgvCatalog.Columns["ProductId"].Visible = false;

                dgvCatalog.Columns.Add("ProductName", "Наименование");
                dgvCatalog.Columns.Add("Manufacturer", "Производитель");
                dgvCatalog.Columns.Add("CategoryName", "Категория");
                dgvCatalog.Columns.Add("Composition", "Состав");
                dgvCatalog.Columns.Add("Price", "Цена (руб.)");
                dgvCatalog.Columns.Add("Quantity", "Наличие");
            }
        }

        private void LoadCategories()
        {
            try
            {
                System.Data.DataTable table = ProductRepository.GetCategories();
                System.Data.DataTable dt = new System.Data.DataTable();
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("Name", typeof(string));
                dt.Rows.Add(0, "Все категории");

                foreach (System.Data.DataRow row in table.Rows)
                {
                    dt.Rows.Add((int)row["CategoryId"], row["CategoryName"].ToString());
                }

                cmbCategory.DataSource = dt;
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCatalog()
        {
            string search = txtSearch.Text;
            int? categoryId = null;

            if (cmbCategory.SelectedValue != null && (int)cmbCategory.SelectedValue != 0)
            {
                categoryId = (int)cmbCategory.SelectedValue;
            }

            string sort = null;
            if (cmbSort.SelectedIndex == 1) sort = "asc";
            else if (cmbSort.SelectedIndex == 2) sort = "desc";

            try
            {
                _catalog = ProductRepository.GetCatalog(search, categoryId, sort);
                RenderCatalog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить каталог: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderCatalog()
        {
            dgvCatalog.Rows.Clear();

            foreach (ProductRow p in _catalog)
            {
                // Выводим точное количество товара вместо "много/мало"
                string qtyText = p.TotalQuantity.ToString() + " шт.";
                string priceText = p.PriceWithDiscount.ToString("F2");

                if (p.HasDiscount)
                {
                    priceText = priceText + " (скидка 25%)";
                }

                int rowIndex = dgvCatalog.Rows.Add(p.ProductId, p.ProductName, p.Manufacturer,
                                                   p.CategoryName, p.Composition, priceText, qtyText);

                // П. 5.4.2 ТЗ: подсветка остатка <= 3 (это оставляем без изменений)
                if (p.TotalQuantity <= 3)
                {
                    dgvCatalog.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 128, 128);
                }

                dgvCatalog.Rows[rowIndex].Tag = p;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCatalog();

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCatalog();

        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCatalog();

        }
        private void dgvCatalog_SelectionChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // По ТЗ (п. 3.2.3) только авторизованные могут добавлять в заказ
            if (_currentUser == null)
            {
                MessageBox.Show("Для оформления заказа необходимо авторизоваться.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProductRow p = dgvCatalog.Rows[e.RowIndex].Tag as ProductRow;
            if (p == null) return;
            else
            {
                // Заглушка (если нет картинки в БД)
                try
                {
                    // Если вы добавили картинку в ресурсы:
                    // pbImage.Image = Properties.Resources.placeholder; 

                    // Если читаете из файла рядом с exe:
                    string path = System.IO.Path.Combine(Application.StartupPath, "placeholder.png");
                    if (System.IO.File.Exists(path))
                        pbImage.Image = System.Drawing.Image.FromFile(path);
                    else
                        pbImage.Image = null;
                }
                catch
                {
                    pbImage.Image = null;
                }
            }


            using (ProductForm pf = new ProductForm(p))
            {
                pf.ShowDialog();
            }
        }

    
        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Restart(); // Самое простое для сброса сессии

        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            using (OrdersListForm ordersForm = new OrdersListForm(_currentUser))
            {
                ordersForm.ShowDialog();
                LoadCatalog();
            }
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            if (CartManager.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Добавьте товары из карточки товара.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (CartForm cart = new CartForm(_currentUser))
            {
                // Если заказ успешно оформлен (DialogResult.OK), обновляем каталог (списались остатки)
                if (cart.ShowDialog() == DialogResult.OK)
                {
                    LoadCatalog();
                }
            }
        }

        private void dgvCatalog_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ProductRow p = dgvCatalog.Rows[e.RowIndex].Tag as ProductRow;
            if (p == null) return;

            // Открываем карточку товара
            using (ProductForm pf = new ProductForm(p))
            {
                pf.ShowDialog();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (Login loginForm = new Login())
            {
                // Если пользователь успешно вошел
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Запоминаем нового пользователя
                    _currentUser = loginForm.CurrentUser;

                    // Создаем новую главную форму с новым пользователем
                    Form1 newMainForm = new Form1(_currentUser);
                    newMainForm.Show();

                    // Закрываем текущую (гостевую) форму
                    this.Hide();
                }
            }
        }
    }
}
