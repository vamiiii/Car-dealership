using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace LadaC4nter
{
    public partial class TestDrive : Form
    {
        private SqlConnection connection;
        private int currentUserId;
        public TestDrive(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LadaShop LadaShop = new LadaShop(currentUserId);
            LadaShop.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int selectedCarId = -1;

            if (checkBox1.Checked) selectedCarId = 1;
            else if (checkBox2.Checked) selectedCarId = 2;
            else if (checkBox3.Checked) selectedCarId = 3;
            else if (checkBox4.Checked) selectedCarId = 4;
            else if (checkBox5.Checked) selectedCarId = 5;
            else if (checkBox6.Checked) selectedCarId = 6;

            if (selectedCarId == -1)
            {
                texterros2.Visible = true;
                texterros.Visible = false;
                texterros3.Visible = false;
                texterros2.Text = "Пожалуйста, выберите автомобиль для тест-драйва!";
                texterros2.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int userId = currentUserId;
            DateTime testDriveDate = dateTimePicker1.Value;

            if (testDriveDate < DateTime.Today)
            {
                texterros.Visible = true;
                texterros3.Visible = false;
                texterros2.Visible = false;
                texterros.Text = "Дата не может быть в прошлом!";
                texterros.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (testDriveDate > DateTime.Today.AddMonths(1))
            {
                texterros.Visible = true;
                texterros3.Visible = false;
                texterros2.Visible = false;
                texterros.Text = "Дата тест-драйва не более месяца вперёд!";
                texterros.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string query = "INSERT INTO Тест_драйв (Car_Number, User_Number, Test_Drive_Date) VALUES (@CarId, @UserId, @TestDriveDate)";
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CarId", selectedCarId);
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@TestDriveDate", testDriveDate);
                        command.ExecuteNonQuery();
                    }
                }
                texterros3.Visible = true;
                texterros.Visible = false;
                texterros2.Visible = false;
                texterros3.Text = "Запись на тест-драйв успешно создана!";
                texterros3.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception)
            {

            }
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            HandleCheckBoxChanged(sender);
        }

        private void HandleCheckBoxChanged(object sender)
        {
            CheckBox clickedCheckBox = sender as CheckBox;

            if (clickedCheckBox != null && clickedCheckBox.Checked)
            {
                foreach (Control control in panel1.Controls)
                {
                    if (control is CheckBox && control != clickedCheckBox)
                    {
                        ((CheckBox)control).Checked = false;
                    }
                }
            }
        }

        private void TestDrive_Load(object sender, EventArgs e)
        {
            string query = "SELECT Model_Name FROM Автомобили";
            connection.Open();
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlDataReader reader = command.ExecuteReader();
                int checkBoxIndex = 1;
                while (reader.Read())
                {
                    string carModel = reader.GetString(0);
                    CheckBox checkBox = this.Controls.Find($"checkBox{checkBoxIndex}", true).FirstOrDefault() as CheckBox;
                    if (checkBox != null)
                    {
                        checkBox.Text = carModel;
                        checkBox.CheckedChanged += CheckBox_CheckedChanged;
                    }
                    checkBoxIndex++;
                }
            }
        }

    }
}
