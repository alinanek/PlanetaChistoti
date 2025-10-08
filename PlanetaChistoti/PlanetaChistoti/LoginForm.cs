using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PlanetaChistoti
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string connectionString = Properties.Settings.Default.PlanetaDatabaseConnectionString;
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Сотрудники WHERE Логин = @login AND Пароль = @password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string role = reader["Роль"].ToString();
                    string name = reader["ФИО"].ToString();

                    MessageBox.Show($"Добро пожаловать, {name}!\nВаша роль: {role}");

                    this.Hide();
                    MainForm main = new MainForm(role);
                    main.Show();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.");
                }
                reader.Close();
            }
        }
    }
}
