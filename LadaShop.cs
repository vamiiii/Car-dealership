using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LadaC4nter
{
    public partial class LadaShop : Form
    {
        private int currentUserId;
        private SqlConnection connection;
        public LadaShop(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            label42.Text = "Ваш ID: " + currentUserId.ToString();
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
            string defaultQuery = "SELECT Model_Name, Body_Type, Description, Price, Photo FROM Автомобили;";
            LoadCarData(defaultQuery);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Orders Orders = new Orders(currentUserId);
            Orders.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            TestDrive TestDrive = new TestDrive(currentUserId);
            TestDrive.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Texosmotr Texosmotr = new Texosmotr(currentUserId);
            Texosmotr.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string selectedModel = button7.Text;
            ShowCarDetails(selectedModel);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string selectedModel = button5.Text;
            ShowCarDetails(selectedModel);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string selectedModel = button8.Text;
            ShowCarDetails(selectedModel);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string query = "SELECT Model_Name, Body_Type, Description, Price, Photo FROM Автомобили ORDER BY Price ASC;";

            LoadCarData(query);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string query = "SELECT Model_Name, Body_Type, Description, Price, Photo FROM Автомобили ORDER BY Price DESC;";

            LoadCarData(query);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string selectedModel = button9.Text;
            ShowCarDetails(selectedModel);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string selectedModel = button6.Text;
            ShowCarDetails(selectedModel);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string defaultQuery = "SELECT TOP 6 Model_Name, Body_Type, Description, Price, Photo FROM Автомобили;";
            LoadCarData(defaultQuery);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void LoadCarData(string query)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            int i = 0;
                            while (reader.Read() && i < 6)
                            {
                                string modelName = reader.GetString(0);
                                string bodyType = reader.GetString(1);
                                string description = reader.GetString(2);
                                decimal price = reader.GetDecimal(3);
                                string imageName = reader.GetString(4);

                                switch (i)
                                {
                                    case 0:
                                        label4.Text = modelName;
                                        label5.Text = bodyType;
                                        label6.Text = description;
                                        label8.Text = price.ToString("C");
                                        LoadImageFromResources(imageName, pictureBox1);
                                        button5.Text = modelName;
                                        break;
                                    case 1:
                                        label13.Text = modelName;
                                        label12.Text = bodyType;
                                        label11.Text = description;
                                        label9.Text = price.ToString("C");
                                        LoadImageFromResources(imageName, pictureBox2);
                                        button8.Text = modelName;
                                        break;
                                    case 2:
                                        label21.Text = modelName;
                                        label20.Text = bodyType;
                                        label19.Text = description;
                                        label17.Text = price.ToString("C");
                                        LoadImageFromResources(imageName, pictureBox3);
                                        button6.Text = modelName;
                                        break;
                                    case 3:
                                        label37.Text = modelName;
                                        label36.Text = bodyType;
                                        label35.Text = description;
                                        label33.Text = price.ToString("C");
                                        LoadImageFromResources(imageName, pictureBox4);
                                        button9.Text = modelName;
                                        break;
                                    case 4:
                                        label29.Text = modelName;
                                        label28.Text = bodyType;
                                        label27.Text = description;
                                        label25.Text = price.ToString("C");
                                        LoadImageFromResources(imageName, pictureBox5);
                                        button7.Text = modelName;

                                        break;
                                    case 5:
                                        label58.Text = modelName;
                                        label59.Text = bodyType;
                                        label60.Text = description;
                                        label62.Text = price.ToString("C");
                                        LoadImageFromResources(imageName, pc6);
                                        button13.Text = modelName;

                                        break;
                                }
                                i++;
                            }
                        }
                    }
                }
            }
        }

        private void ShowCarDetails(string modelName)
        {
            switch (modelName)
            {
                case "Vesta":
                    Vesta vesta = new Vesta(currentUserId);
                    vesta.Show();
                    this.Hide();
                    break;
                case "Aura":
                    Aura aura = new Aura(currentUserId);
                    aura.Show();
                    this.Hide();
                    break;
                case "Niva":
                    Niva niva = new Niva(currentUserId);
                    niva.Show();
                    this.Hide();
                    break;
                case "Largus":
                    Largus largus = new Largus(currentUserId);
                    largus.Show();
                    this.Hide();
                    break;
                case "Granta":
                    Granta Granta = new Granta(currentUserId);
                    Granta.Show();
                    this.Hide();
                    break;
                case "Niva Travel":
                    NivaTravel NivaTravel = new NivaTravel(currentUserId);
                    NivaTravel.Show();
                    this.Hide();
                    break;
            }
        }

        private void LoadImageFromResources(string imageName, PictureBox pictureBox)
        {
            try
            {
                var image = (Image)Properties.Resources.ResourceManager.GetObject(imageName);
                if (image != null)
                {
                    pictureBox.Image = image;
                    pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    pictureBox.Image = null;
                    MessageBox.Show($"Изображение {imageName} не найдено!", "Ошибка");
                }
            }
            catch (Exception)
            {
            }
        }


        private void button13_Click(object sender, EventArgs e)
        {
            string selectedModel = button13.Text;
            ShowCarDetails(selectedModel);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }
    }
}
