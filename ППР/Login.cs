using System;
using System.Windows.Forms;
using ППР.DNSRetailOrders.Models;

namespace ППР
{
    public partial class Login : Form
    {
        public User CurrentUser { get; private set; }

        public Login()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User user = AuthRepository.Login(login);
                if (user == null)
                {
                    MessageBox.Show("Пользователь с таким логином не найден. Проверьте правильность ввода.", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                CurrentUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных: " + ex.Message + "\n\nПроверьте, что сервер SQL Server запущен и база данных существует.", "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            CurrentUser = null;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

