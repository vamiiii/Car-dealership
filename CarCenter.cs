using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace LadaC4nter
{
    public partial class CarCenter : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter adapter;
        private string _fullName;
        private DataTable dataTable;
        public CarCenter(string fullName)
        {
            InitializeComponent();
            _fullName = fullName;
            button10.Visible = false;
            dataGridView2.Visible = false;
            label1.Text = $"Добро пожаловать: Иванов Иван Александрович";
            button11.Visible = false;
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
        }

        public CarCenter()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadCarsData();
            texterros.Visible = false;
            texterros1.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadSellData();
            texterros.Visible = false;
            texterros1.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadOptionsData();
            texterros.Visible = false;
            texterros1.Visible = false;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    int selectedWorkerId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["User_Number"].Value);
                    string deleteQuery = "DELETE FROM Пользователи WHERE User_Number = @User_Number;";

                    using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@User_Number", selectedWorkerId);

                        connection.Open();
                        deleteCommand.ExecuteNonQuery();
                    }
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);

                    texterros1.Visible = true;
                    texterros1.Text = "Пользователь успешно удален!";
                    texterros1.ForeColor = System.Drawing.Color.Green;
                }
                catch (Exception)
                {
                }
                finally
                {
                    connection.Close();
                }
            }
            else
            {
                texterros1.Visible = true;
                texterros1.Text = "Выберите пользователя для удаления!";
                texterros1.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoadTestData();
            texterros1.Visible = false;
            texterros.Visible = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            RegisterWorker RegisterWorker = new RegisterWorker();
            RegisterWorker.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            LoadWorkersData();
            texterros1.Visible = false;
            texterros.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            LoadTexData();
            texterros1.Visible = false;
            texterros.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    int selectedWorkerId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["User_Number"].Value);
                    string deleteQuery = "DELETE FROM Пользователи WHERE User_Number = @User_Number;";

                    using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@User_Number", selectedWorkerId);

                        connection.Open();
                        deleteCommand.ExecuteNonQuery();
                    }
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);

                    texterros1.Visible = true;
                    texterros1.Text = "Сотрудник успешно удален!";
                    texterros1.ForeColor = System.Drawing.Color.Red;
                }
                catch (Exception)
                {
                }
                finally
                {
                    connection.Close();
                }
            }
            else
            {
                texterros1.Visible = true;
                texterros1.Text = "Выберите сотрудника для удаления!";
                texterros1.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            LoadUsersData();
            texterros1.Visible = false;
            texterros.Visible = false;
        }

        private void LoadCarsData()
        {
            button10.Visible = false;
            button11.Visible = false;
            dataGridView2.Visible = true;
            string query = "SELECT Car_Number, Model_Name, Body_Type, Description, Price FROM Автомобили;";

            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                adapter = new SqlDataAdapter(command);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);
                dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView2.DataSource = dataTable;
                dataGridView2.Columns["Car_Number"].Visible = false;
                foreach (DataGridViewColumn column in dataGridView2.Columns)
                {
                    if (column.Name == "Price")
                    {
                        column.ReadOnly = false;
                    }
                    else
                    {
                        column.ReadOnly = true;
                    }
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
        }

        private void LoadUsersData()
        {
            button10.Visible = false;
            button11.Visible = true;
            dataGridView2.Visible = false;
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            string query = "SELECT User_Number, Full_Name, Login, Password, Phone_Number FROM Пользователи WHERE Role = 1;";
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
        }

        private void LoadOptionsData()
        {
            button10.Visible = false;
            button11.Visible = false;
            dataGridView1.Visible = true;
            string query = @"SELECT Автомобили.Model_Name AS Car_Name, Опции.Option_Number, Опции.Option_Name, Опции.Option_Cost FROM Опции INNER JOIN Автомобили ON Опции.Car_Number = Автомобили.Car_Number;";
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                adapter = new SqlDataAdapter(command);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);
                dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
                dataGridView1.Columns["Option_Number"].Visible = false;
                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    if (column.Name == "Option_Cost")
                    {
                        column.ReadOnly = false;
                    }
                    else
                    {
                        column.ReadOnly = true;
                    }
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
        }

        private void LoadWorkersData()
        {
            button10.Visible = true;
            dataGridView2.Visible = false;
            button11.Visible = false;
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            string query = "SELECT User_Number, Full_Name, Login, Password, Phone_Number FROM Пользователи WHERE Role = 3;";

            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
        }

        private void LoadSellData()
        {
            button10.Visible = false;
            button11.Visible = false;
            dataGridView2.Visible = false;
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            string query = "SELECT Автомобили.Model_Name, Продажи.VIN_Number, Цвета.Color_Name, Опции.Option_Name, Продажи.Sale_Price, Машины_покупателей.Purchase_Date, Пользователи.Full_Name, Пользователи.Phone_Number FROM Машины_покупателей INNER JOIN Пользователи ON Машины_покупателей.User_Number = Пользователи.User_Number INNER JOIN Автомобили ON Машины_покупателей.Car_ID = Автомобили.Car_Number LEFT JOIN Цвета ON Машины_покупателей.Color_Code = Цвета.Color_Code LEFT JOIN Опции ON Машины_покупателей.Option_Number = Опции.Option_Number INNER JOIN Продажи ON Машины_покупателей.VIN_Number = Продажи.VIN_Number ORDER BY Машины_покупателей.Purchase_Date DESC;\r\n";
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
        }

        private void LoadTexData()
        {
            button10.Visible = false;
            button11.Visible = false;
            dataGridView2.Visible = false;
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            string query = @"SELECT Автомобили.Model_Name AS 'Model Name', Техосмотр.Record_Date AS 'Date Record', Пользователи.Full_Name AS 'Full Name' FROM Техосмотр INNER JOIN Машины_покупателей ON Техосмотр.Car_ID = Машины_покупателей.Car_Number INNER JOIN Автомобили ON Машины_покупателей.Car_ID = Автомобили.Car_Number INNER JOIN Пользователи ON Машины_покупателей.User_Number = Пользователи.User_Number;";
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
        }

        private void LoadTestData()
        {
            button10.Visible = false;
            dataGridView2.Visible = false;
            button11.Visible = false;
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            string query = "SELECT Автомобили.Model_Name, Тест_драйв.Test_Drive_Date, Пользователи.Full_Name FROM Тест_драйв INNER JOIN Пользователи ON Тест_драйв.User_Number = Пользователи.User_Number INNER JOIN Автомобили ON Тест_драйв.Car_Number = Автомобили.Car_Number;";
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            button10.Visible = false;
            button11.Visible = false;
            dataGridView2.Visible = false;

            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "Option_Cost")
            {
                try
                {
                    string inputValue = dataGridView1.Rows[e.RowIndex].Cells["Option_Cost"].Value?.ToString();

                    if (string.IsNullOrEmpty(inputValue) || !decimal.TryParse(inputValue, out decimal newPrice))
                    {
                        texterros.Visible = true;
                        texterros.Text = "Нельзя вводить буквы, введите правильную цену!";
                        texterros.ForeColor = System.Drawing.Color.Red;

                        dataGridView1.CancelEdit();
                        return;
                    }

                    if (newPrice < 0)
                    {
                        texterros.Visible = true;
                        texterros.Text = "Цена не может быть отрицательной!";
                        texterros.ForeColor = System.Drawing.Color.Red;

                        dataGridView1.CancelEdit();
                        return;
                    }

                    int optionId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Option_Number"].Value);
                    string updateQuery = "UPDATE Опции SET Option_Cost = @Option_Cost WHERE Option_Number = @Option_Number";

                    if (connection.State != ConnectionState.Open)
                    {
                        connection.Open();
                    }

                    using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Option_Cost", newPrice);
                        updateCommand.Parameters.AddWithValue("@Option_Number", optionId);
                        int rowsAffected = updateCommand.ExecuteNonQuery();

                        texterros.Visible = true;
                        texterros.Text = rowsAffected > 0 ? "Цена опции успешно обновлена!" : "Ошибка: опция для обновления не найдена.";
                        texterros.ForeColor = rowsAffected > 0 ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                    }
                }
                catch (SqlException)
                {
                }
                finally
                {
                    connection.Close();
                }
            }
        }



        private void dataGridView2_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            button10.Visible = false;
            button11.Visible = false;
            dataGridView2.Visible = true;

            if (e.RowIndex >= 0 && dataGridView2.Columns[e.ColumnIndex].Name == "Price")
            {
                try
                {
                    string inputValue = dataGridView2.Rows[e.RowIndex].Cells["Price"].Value?.ToString();

                    if (!decimal.TryParse(inputValue, out decimal newPrice))
                    {
                        texterros.Visible = true;
                        texterros.Text = "Введите правильную цену!";
                        texterros.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                    if (newPrice <= 0)
                    {
                        texterros.Visible = true;
                        texterros.Text = newPrice < 0 ? "Цена не может быть отрицательной!" : "Цена не может быть равна нулю!";
                        texterros.ForeColor = System.Drawing.Color.Red;

                        dataGridView2.CancelEdit();
                        return;
                    }

                    int optionId = Convert.ToInt32(dataGridView2.Rows[e.RowIndex].Cells["Car_Number"].Value);
                    string updateQuery = "UPDATE Автомобили SET Price = @Price WHERE Car_Number = @Car_Number";

                    if (connection.State != ConnectionState.Open)
                    {
                        connection.Open();
                    }

                    using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Price", newPrice);
                        updateCommand.Parameters.AddWithValue("@Car_Number", optionId);
                        int rowsAffected = updateCommand.ExecuteNonQuery();

                        texterros.Visible = true;
                        texterros.Text = rowsAffected > 0 ? "Цена машины успешно обновлена!" : "Ошибка: машина для обновления не найдена.";
                        texterros.ForeColor = rowsAffected > 0 ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                    }
                }
                catch (SqlException ex)
                {
                    texterros.Visible = true;
                    texterros.Text = "Ошибка обновления: " + ex.Message;
                    texterros.ForeColor = System.Drawing.Color.Red;
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        private void CarCenter_Load(object sender, EventArgs e)
        {
            FIO.Text = $"Добро пожаловать: {_fullName}";
        }
    }
}
