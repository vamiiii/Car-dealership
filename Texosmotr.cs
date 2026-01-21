using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LadaC4nter
{
    public partial class Texosmotr : Form
    {
        private SqlConnection connection;
        private int currentUserId;

        public Texosmotr(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            this.Load += Texosmotr_Load;
        }

        private void Texosmotr_Load(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT DISTINCT Машины_покупателей.VIN_Number + ' | ' + Автомобили.Model_Name AS CarInfo FROM Машины_покупателей INNER JOIN Автомобили ON Машины_покупателей.Car_ID = Автомобили.Car_Number WHERE Машины_покупателей.User_Number = @UserId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserId", currentUserId);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                comboBoxVin.Items.Clear();

                while (reader.Read())
                {
                    string carInfo = reader["CarInfo"].ToString();
                    if (!comboBoxVin.Items.Contains(carInfo))
                    {
                        comboBoxVin.Items.Add(carInfo);
                    }
                }
                connection.Close();
            }
            catch (Exception)
            {
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LadaShop LadaShop = new LadaShop(currentUserId);
            LadaShop.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBoxVin.SelectedItem == null)
            {
                texterros.Visible = true;
                texterros.Text = "Выберите свой VIN номер из списка!";
                texterros.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string selectedCar = comboBoxVin.SelectedItem.ToString();
            string vinNumber = selectedCar.Split('|')[0].Trim();
            int userId = currentUserId;
            DateTime tex = dateTimePicker1.Value;

            if (tex < DateTime.Today)
            {
                texterros.Visible = true;
                texterros.Text = "Дата не может быть в прошлом!";
                texterros.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (tex > DateTime.Today.AddMonths(1))
            {
                texterros.Visible = true;
                texterros.Text = "Дата техосмотра не более месяца вперёд!";
                texterros.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString))
                {
                    string getCarIdQuery = "SELECT Car_Number FROM Машины_покупателей WHERE VIN_Number = @VinNumber AND User_Number = @UserId";
                    SqlCommand getCarIdCommand = new SqlCommand(getCarIdQuery, connection);
                    getCarIdCommand.Parameters.AddWithValue("@VinNumber", vinNumber);
                    getCarIdCommand.Parameters.AddWithValue("@UserId", userId);
                    connection.Open();
                    object carId = getCarIdCommand.ExecuteScalar();
                    connection.Close();

                    if (carId == null)
                    {
                        texterros.Visible = true;
                        texterros.Text = "У вас нет машины с таким VIN!";
                        texterros.ForeColor = System.Drawing.Color.Red;     
                        return;
                    }

                    string technicalInspectionQuery = "INSERT INTO Техосмотр (Car_ID, Record_Date) VALUES (@CarId, @InspectionDate)";
                    SqlCommand technicalInspectionCommand = new SqlCommand(technicalInspectionQuery, connection);
                    technicalInspectionCommand.Parameters.AddWithValue("@CarId", carId);
                    technicalInspectionCommand.Parameters.AddWithValue("@InspectionDate", tex);
                    connection.Open();
                    technicalInspectionCommand.ExecuteNonQuery();
                    connection.Close();

                    texterros.Visible = true;
                    texterros.Text = "Запись на техосмотр успешно создана!";
                    texterros.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception)
            {
            }
        }
        private void comboBoxVin_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

}
