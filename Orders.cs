using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LadaC4nter
{
    public partial class Orders : Form
    {
        private SqlConnection connection;
        private int currentUserId;
        public Orders(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            string query = "SELECT Пользователи.Full_Name, Автомобили.Model_Name, Продажи.Sale_Price, Продажи.VIN_Number, Машины_покупателей.Purchase_Date, Цвета.Color_Name, Опции.Option_Name FROM Машины_покупателей INNER JOIN Пользователи ON Машины_покупателей.User_Number = Пользователи.User_Number INNER JOIN Автомобили ON Машины_покупателей.Car_ID = Автомобили.Car_Number INNER JOIN Цвета ON Машины_покупателей.Color_Code = Цвета.Color_Code LEFT JOIN Опции ON Машины_покупателей.Option_Number = Опции.Option_Number INNER JOIN Продажи ON Машины_покупателей.VIN_Number = Продажи.VIN_Number WHERE Машины_покупателей.User_Number = @UserId ORDER BY Машины_покупателей.Purchase_Date DESC;";
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserId", userId);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LadaShop LadaShop = new LadaShop(currentUserId);
            LadaShop.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
