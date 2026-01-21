using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LadaC4nter
{
    public partial class WorkCenter : Form
    {
        private SqlConnection connection;
        private string _fullName;
        public WorkCenter(string fullName)
        {
            InitializeComponent();
            _fullName = fullName;
        }

        public WorkCenter()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadCarsData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadSellData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadOptionData();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoadTestData();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            LoadTexData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Login Login = new Login();
            Login.Show();
            this.Hide();
        }

        private void LoadCarsData()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            string query = "SELECT Model_Name, Body_Type, Description, Price FROM Автомобили";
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
}
        private void LoadOptionData()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            string query = @"SELECT Автомобили.Model_Name AS Название_автомобиля, Опции.Option_Number, Опции.Option_Name, Опции.Option_Cost FROM Опции INNER JOIN Автомобили ON Опции.Car_Number = Автомобили.Car_Number;
";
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
        }
        private void LoadSellData()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            try
            {
                string query = "SELECT Автомобили.Model_Name, Продажи.VIN_Number, Цвета.Color_Name, Опции.Option_Name, Продажи.Sale_Price, Машины_покупателей.Purchase_Date, Пользователи.Full_Name, Пользователи.Phone_Number FROM Машины_покупателей INNER JOIN Пользователи ON Машины_покупателей.User_Number = Пользователи.User_Number INNER JOIN Автомобили ON Машины_покупателей.Car_ID = Автомобили.Car_Number LEFT JOIN Цвета ON Машины_покупателей.Color_Code = Цвета.Color_Code LEFT JOIN Опции ON Машины_покупателей.Option_Number = Опции.Option_Number INNER JOIN Продажи ON Машины_покупателей.VIN_Number = Продажи.VIN_Number ORDER BY Машины_покупателей.Purchase_Date DESC;\r\n";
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
        }
        private void LoadTestData()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            try
            {
                string query = "SELECT Автомобили.Model_Name, Тест_драйв.Test_Drive_Date, Пользователи.Full_Name FROM Тест_драйв INNER JOIN Пользователи ON Тест_драйв.User_Number = Пользователи.User_Number INNER JOIN Автомобили ON Тест_драйв.Car_Number = Автомобили.Car_Number;";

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
        }
        private void LoadTexData()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            string query = @"SELECT Автомобили.Model_Name AS 'Model Name', Техосмотр.Record_Date AS 'Date Record', Пользователи.Full_Name AS 'Full Name' FROM Техосмотр INNER JOIN Машины_покупателей ON Техосмотр.Car_ID = Машины_покупателей.Car_Number INNER JOIN Автомобили ON Машины_покупателей.Car_ID = Автомобили.Car_Number INNER JOIN Пользователи ON Машины_покупателей.User_Number = Пользователи.User_Number;";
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
        }
        private void WorkCenter_Load(object sender, EventArgs e)
        {
            FIO.Text = $"Добро пожаловать: {_fullName}";
        }
    }
}
