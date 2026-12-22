using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace супермаказ
{
    public partial class Form3 : Form
    {
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Супермаркет2;Integrated Security=True;Connect Timeout=30;";

        private DataTable currentTable;
        private string currentTableName;
        private string currentKey;

        public Form3()
        {
            InitializeComponent();

            // Настройка таблицы
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Кнопки
            button1.Text = "ДОБАВИТЬ";
            button2.Text = "ИЗМЕНИТЬ";
            button3.Text = "УДАЛИТЬ";
            button4.Text = "СОХРАНИТЬ";
            button5.Text = "ОБНОВИТЬ";

            // Выпадающий список
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Клиент");
            comboBox1.Items.Add("Сотрудник");
            comboBox1.Items.Add("Товар");
            comboBox1.Items.Add("Чек");
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            // Привязка событий
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
            button4.Click += button4_Click;
            button5.Click += button5_Click;

            comboBox1.SelectedIndex = 0;

            
            ApplyStyle();
        }

        
        private void ApplyStyle()
        {
            
            // Таблица
            StyleGrid(dataGridView1);

            // Выпадающий список
            foreach (Control c in this.Controls)
            {
                if (c is ComboBox combo)
                {
                    combo.FlatStyle = FlatStyle.Flat;
                    combo.BackColor = Color.White;
                    combo.ForeColor = Color.FromArgb(26, 26, 26);
                    combo.Font = new Font("Segoe UI", 11f);
                }
            }

            // Labels (заголовок таблицы)
            foreach (Control c in this.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.BackColor = Color.Transparent;
                    lbl.ForeColor = Color.White;
                    lbl.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
                }
            }

            // Кнопки
            StyleButton(button1, false);
            StyleButton(button2, false);
            StyleButton(button3, true);  // Красная для удаления
            StyleButton(button4, false);
            StyleButton(button5, false);

            // Увеличиваем размер кнопок
            foreach (Control c in this.Controls)
            {
                if (c is Button btn)
                {
                    btn.Height = 50;
                    btn.Width = 140;
                    btn.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
                }
            }
        }

        private void StyleGrid(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.FromArgb(26, 26, 26);
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.RowHeadersVisible = false;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(26, 26, 26);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 11f);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(26, 26, 26);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 26, 26);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 240);
            dgv.GridColor = Color.FromArgb(200, 200, 200);
            dgv.RowTemplate.Height = 32;
        }

        private void StyleButton(Button btn, bool isDanger)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.ForeColor = Color.White;
            btn.BackColor = isDanger ? Color.FromArgb(204, 0, 0) : Color.FromArgb(26, 26, 26);

            // Hover-эффект
            btn.MouseEnter += (s, e) => btn.BackColor = isDanger ? Color.FromArgb(150, 0, 0) : Color.FromArgb(60, 60, 60);
            btn.MouseLeave += (s, e) => btn.BackColor = isDanger ? Color.FromArgb(204, 0, 0) : Color.FromArgb(26, 26, 26);
        }

        // Принудительная перекраска шапок после загрузки данных
        private void FixHeaders(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.BackColor = Color.FromArgb(26, 26, 26);
                col.HeaderCell.Style.ForeColor = Color.White;
                col.HeaderCell.Style.SelectionBackColor = Color.FromArgb(26, 26, 26);
                col.HeaderCell.Style.SelectionForeColor = Color.White;
                col.HeaderCell.Style.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            }
        }

       
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.Text)
            {
                case "Клиент":
                    currentTableName = "Клиент";
                    currentKey = "Код_Клиента";
                    break;

                case "Сотрудник":
                    currentTableName = "Сотрудник";
                    currentKey = "Код_Сотрудника";
                    break;

                case "Товар":
                    currentTableName = "Товар";
                    currentKey = "Код_Товара";
                    break;

                case "Чек":
                    currentTableName = "Чек";
                    currentKey = "Код_Чека";
                    break;

                default:
                    return;
            }

            LoadTable();
        }

        private void LoadTable()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string sql = "SELECT * FROM dbo.[" + currentTableName + "]";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);

                    currentTable = new DataTable();
                    adapter.Fill(currentTable);

                    dataGridView1.DataSource = currentTable;

                    // Красим шапки после загрузки
                    FixHeaders(dataGridView1);
                }

                if (label1 != null)
                {
                    label1.Text = "Таблица: " + currentTableName +
                                  ". Количество записей: " +
                                  currentTable.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private int GetNextKey()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT ISNULL(MAX([" + currentKey + "]), 0) + 1 FROM dbo.[" + currentTableName + "]";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (currentTable == null)
                return;

            try
            {
                DataRow newRow = currentTable.NewRow();
                newRow[currentKey] = GetNextKey();
                currentTable.Rows.Add(newRow);

                int index = dataGridView1.Rows.Count - 1;
                if (index >= 0)
                {
                    dataGridView1.CurrentCell = dataGridView1.Rows[index].Cells[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для изменения.");
                return;
            }

            MessageBox.Show("Измените данные прямо в таблице и нажмите «Сохранить».");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранную запись?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SaveChanges();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoadTable();
        }

        private void SaveChanges()
        {
            if (currentTable == null)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT * FROM dbo.[" + currentTableName + "]", connection);

                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                    adapter.Update(currentTable);
                }

                MessageBox.Show("Изменения успешно сохранены.");
                LoadTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }
}