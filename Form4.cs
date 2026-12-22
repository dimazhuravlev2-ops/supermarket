using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace супермаказ
{
    public partial class Form4 : Form
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Супермаркет2;Integrated Security=True;";

        private DataTable cartTable;
        private bool loadingCategories = false;

        public Form4()
        {
            InitializeComponent();

            SetupGrid(dataGridView1);
            SetupGrid(dataGridView2);

            // Колонка фото пока не используется
            if (dataGridView1.Columns.Contains("Фото"))
                dataGridView1.Columns.Remove("Фото");

            cartTable = new DataTable();
            cartTable.Columns.Add("Код_Товара", typeof(int));
            cartTable.Columns.Add("Название", typeof(string));
            cartTable.Columns.Add("Цена", typeof(decimal));
            cartTable.Columns.Add("Количество", typeof(int));
            cartTable.Columns.Add("Сумма", typeof(decimal));

            dataGridView2.DataSource = cartTable;

            // "-=" перед "+=" не даёт обработчику сработать дважды,
            // если он уже подключён в конструкторе формы
            comboBox1.SelectedIndexChanged -= comboBox1_SelectedIndexChanged;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            dataGridView1.SelectionChanged -= dataGridView1_SelectionChanged;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            button1.Click -= button1_Click;
            button1.Click += button1_Click;
            button2.Click -= button2_Click;
            button2.Click += button2_Click;
            Load -= Form4_Load;
            Load += Form4_Load;

            ApplyStyle();
        }

        private void SetupGrid(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ApplyStyle()
        {
            StyleGrid(dataGridView1);
            StyleGrid(dataGridView2);

            foreach (Control c in Controls)
            {
                if (c is ComboBox combo)
                {
                    combo.DropDownStyle = ComboBoxStyle.DropDownList;
                    combo.FlatStyle = FlatStyle.Flat;
                    combo.BackColor = Color.White;
                    combo.ForeColor = Color.FromArgb(26, 26, 26);
                    combo.Font = new Font("Segoe UI", 11f);
                }
                else if (c is NumericUpDown num)
                {
                    num.BackColor = Color.White;
                    num.ForeColor = Color.FromArgb(26, 26, 26);
                    num.Font = new Font("Segoe UI", 11f);
                    num.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is Label lbl)
                {
                    lbl.BackColor = Color.Transparent;
                    lbl.ForeColor = Color.White;
                    lbl.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
                }
            }

            StyleButton(button1, false);
            button1.Text = "ДОБАВИТЬ В КОРЗИНУ";

            StyleButton(button2, true);
            button2.Text = "УДАЛИТЬ ТОВАР";
        }

        private void StyleGrid(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.FromArgb(26, 26, 26);
            dgv.BorderStyle = BorderStyle.FixedSingle;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(26, 26, 26);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 11f);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(26, 26, 26);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 26, 26);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 11f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 38;

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 245, 240);

            dgv.GridColor = Color.FromArgb(200, 200, 200);
            dgv.RowTemplate.Height = 30;
        }

        private void StyleButton(Button btn, bool isDanger)
        {
            Color normal = isDanger
                ? Color.FromArgb(204, 0, 0)
                : Color.FromArgb(26, 26, 26);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = isDanger
                ? Color.FromArgb(150, 0, 0)
                : Color.FromArgb(60, 60, 60);
            btn.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            btn.Height = 46;
            btn.Cursor = Cursors.Hand;
            btn.ForeColor = Color.White;
            btn.BackColor = normal;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadProducts();
            CalculateTotal();

            dataGridView2.Columns["Код_Товара"].Visible = false;
        }

        private void LoadCategories()
        {
            try
            {
                loadingCategories = true;

                comboBox1.Items.Clear();
                comboBox1.Items.Add("Все категории");

                string query =
                    "SELECT DISTINCT Категория FROM dbo.Товар " +
                    "WHERE Категория IS NOT NULL ORDER BY Категория";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            comboBox1.Items.Add(reader["Категория"].ToString());
                    }
                }

                comboBox1.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий: " + ex.Message);
            }
            finally
            {
                loadingCategories = false;
            }
        }

        private void LoadProducts()
        {
            try
            {
                bool filter = comboBox1.SelectedIndex > 0;

                string query = @"
                    SELECT Код_Товара, Название, Категория,
                           Производитель, Цена, Количество,
                           Срок_Годности
                    FROM dbo.Товар
                    WHERE Количество > 0";

                if (filter)
                    query += " AND Категория = @Категория";

                query += " ORDER BY Название";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    if (filter)
                    {
                        command.Parameters.Add("@Категория", SqlDbType.NVarChar, 100)
                            .Value = comboBox1.SelectedItem.ToString();
                    }

                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }

                dataGridView1.Columns["Код_Товара"].HeaderText = "Код";
                dataGridView1.Columns["Количество"].HeaderText = "Остаток";
                dataGridView1.Columns["Срок_Годности"].HeaderText = "Срок годности";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loadingCategories)
                LoadProducts();
        }

        // Возвращает выбранный товар или null
        private DataRowView SelectedProduct()
        {
            return dataGridView1.CurrentRow?.DataBoundItem as DataRowView;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            DataRowView product = SelectedProduct();
            if (product == null)
                return;

            decimal price = Convert.ToDecimal(product["Цена"]);
            int stock = Convert.ToInt32(product["Количество"]);

            label4.Text = product["Название"] + " — " + price.ToString("0.00") + " руб.";

            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = Math.Max(1, stock);
            numericUpDown1.Value = 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataRowView product = SelectedProduct();
            if (product == null)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            int id = Convert.ToInt32(product["Код_Товара"]);
            string name = Convert.ToString(product["Название"]);
            decimal price = Convert.ToDecimal(product["Цена"]);
            int stock = Convert.ToInt32(product["Количество"]);
            int quantity = Convert.ToInt32(numericUpDown1.Value);

            DataRow existing = null;

            foreach (DataRow row in cartTable.Rows)
            {
                if ((int)row["Код_Товара"] == id)
                {
                    existing = row;
                    break;
                }
            }

            int total = quantity + (existing == null ? 0 : (int)existing["Количество"]);

            if (total > stock)
            {
                MessageBox.Show("Недостаточно товара на складе!");
                return;
            }

            if (existing == null)
            {
                cartTable.Rows.Add(id, name, price, total, price * total);
            }
            else
            {
                existing["Количество"] = total;
                existing["Сумма"] = price * total;
            }

            CalculateTotal();
            MessageBox.Show("Товар добавлен в корзину!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataRowView selected =
                dataGridView2.CurrentRow?.DataBoundItem as DataRowView;

            if (selected == null)
            {
                MessageBox.Show("Выберите товар в корзине!");
                return;
            }

            cartTable.Rows.Remove(selected.Row);
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            decimal total = 0;

            foreach (DataRow row in cartTable.Rows)
                total += (decimal)row["Сумма"];

            label7.Text = "Итого: " + total.ToString("0.00") + " руб.";
        }

        // Пустые методы оставлены: на них может ссылаться Form4.Designer.cs
        private void label2_Click(object sender, EventArgs e) { }

        private void groupBox1_Enter(object sender, EventArgs e) { }

        private void Form4_Load_1(object sender, EventArgs e) { }
    }
}