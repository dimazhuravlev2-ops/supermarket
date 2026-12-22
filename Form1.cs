
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using супермаказ;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace супермаказ
{
    public partial class Form1 : Form
    {
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Супермаркет2;Integrated Security=True;Connect Timeout=30;";

        public Form1()
        {
            InitializeComponent();

        }

        // КНОПКА ВХОДА
        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (login == "" || password == "")
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Проверяем клиента
                    string queryClient = @"
                        SELECT COUNT(*)
                        FROM dbo.Клиент
                        WHERE Логин = @login AND Пароль = @password";

                    using (SqlCommand cmd =
                        new SqlCommand(queryClient, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            Form4 form4 = new Form4();
                            form4.Show();
                            this.Hide();
                            return;
                        }
                    }

                    // Проверяем сотрудника
                    string queryEmployee = @"
                        SELECT COUNT(*)
                        FROM dbo.Сотрудник
                        WHERE Логин = @login AND Пароль = @password";

                    using (SqlCommand cmd =
                        new SqlCommand(queryEmployee, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            Form3 form3 = new Form3();
                            form3.Show();
                            this.Hide();
                            return;
                        }
                    }

                    MessageBox.Show("Неверный логин или пароль.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка авторизации: " + ex.Message);
            }
        }

        // ПЕРЕХОД К РЕГИСТРАЦИИ
        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}