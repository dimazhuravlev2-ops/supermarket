
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using супермаказ;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace супермаказ
{
    public partial class Form2 : Form
    {
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Супермаркет2;Integrated Security=True;Connect Timeout=30;";

        public Form2()
        {
            InitializeComponent();
        }

        // КНОПКА РЕГИСТРАЦИИ
        private void button1_Click(object sender, EventArgs e)
        {
            string surname = textBox1.Text.Trim();
            string name = textBox2.Text.Trim();
            string patronymic = textBox3.Text.Trim();
            string phone = textBox4.Text.Trim();
            string email = textBox5.Text.Trim();
            string birth = textBox6.Text.Trim();
            string login = textBox7.Text.Trim();
            string password = textBox8.Text.Trim();

            // Проверка обязательных полей
            if (surname == "" || name == "" ||
                login == "" || password == "")
            {
                MessageBox.Show("Заполните обязательные поля!");
                return;
            }

            // Проверка даты рождения
            DateTime? birthDate = null;

            if (birth != "")
            {
                DateTime parsedDate;

                if (!DateTime.TryParseExact(
                    birth,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate))
                {
                    MessageBox.Show(
                        "Введите дату в формате ДД.ММ.ГГГГ!\nНапример: 05.05.2007");
                    return;
                }

                birthDate = parsedDate;
            }

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Проверяем, существует ли логин
                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM dbo.Клиент
                        WHERE Логин = @login";

                    using (SqlCommand checkCmd =
                        new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.Add(
                            "@login", SqlDbType.NVarChar, 50).Value = login;

                        int exists = Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            MessageBox.Show(
                                "Такой логин уже существует!");
                            return;
                        }
                    }

                    // Добавляем нового клиента
                    string insertQuery = @"
                        INSERT INTO dbo.Клиент
                        (
                            Фамилия,
                            Имя,
                            Отчество,
                            Телефон,
                            Электронная_Почта,
                            Дата_Рождения,
                            Логин,
                            Пароль
                        )
                        VALUES
                        (
                            @surname,
                            @name,
                            @patronymic,
                            @phone,
                            @email,
                            @birth,
                            @login,
                            @password
                        )";

                    using (SqlCommand cmd =
                        new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.Add(
                            "@surname", SqlDbType.NVarChar, 50).Value = surname;

                        cmd.Parameters.Add(
                            "@name", SqlDbType.NVarChar, 50).Value = name;

                        cmd.Parameters.Add(
                            "@patronymic", SqlDbType.NVarChar, 50).Value =
                            patronymic == "" ? (object)DBNull.Value : patronymic;

                        cmd.Parameters.Add(
                            "@phone", SqlDbType.NVarChar, 20).Value =
                            phone == "" ? (object)DBNull.Value : phone;

                        cmd.Parameters.Add(
                            "@email", SqlDbType.NVarChar, 100).Value =
                            email == "" ? (object)DBNull.Value : email;

                        cmd.Parameters.Add(
                            "@birth", SqlDbType.Date).Value =
                            birthDate.HasValue
                            ? (object)birthDate.Value
                            : DBNull.Value;

                        cmd.Parameters.Add(
                            "@login", SqlDbType.NVarChar, 50).Value = login;

                        cmd.Parameters.Add(
                            "@password", SqlDbType.NVarChar, 100).Value = password;

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show(
                                "Регистрация прошла успешно!");

                            Form1 form1 = new Form1();
                            form1.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Не удалось зарегистрировать клиента.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка регистрации: " + ex.Message);
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}
