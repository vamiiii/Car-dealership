using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LadaC4nter
{
    public partial class Granta : Form
    {
        private SqlConnection connection;
        private int carId = 1;
        private decimal basePrice;
        private int currentUserId;
        private decimal totalPrice;
        private List<bool> optionStates = new List<bool>();
        private List<int> selectedOptionIds = new List<int>();
        private int selectedColorId = 0;

        public Granta(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
        }

        private void LoadCarData(int carId)
        {
            string query = "SELECT Price FROM Автомобили WHERE Car_Number = @CarId;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CarId", carId);

            object result = command.ExecuteScalar();
            if (result != null)
            {
                basePrice = Convert.ToDecimal(result);
                totalPrice = basePrice;
            }
            label3.Text = "Цена: " + totalPrice.ToString("C");
        }

        private void LoadCarColors(int carId)
        {
            string colorQuery = "SELECT Color_Name, Color_Code FROM Цвета WHERE Car_Number = @CarId;";
            SqlCommand colorCommand = new SqlCommand(colorQuery, connection);
            colorCommand.Parameters.AddWithValue("@CarId", carId);

            SqlDataReader colorReader = colorCommand.ExecuteReader();
            int index = 0;

            while (colorReader.Read() && index < 4)
            {
                CheckBox colorCheckBox = GetColorCheckBox(index);
                colorCheckBox.Text = colorReader["Color_Name"].ToString();
                colorCheckBox.Tag = colorReader["Color_Code"];
                colorCheckBox.CheckedChanged += ColorCheckBox_CheckedChanged;
                index++;
            }
            colorReader.Close();
        }

        private void LoadCarOptions(int carId)
        {
            string optionQuery = "SELECT Option_Name, Option_Cost, Option_Number FROM Опции WHERE Car_Number = @CarId;";
            SqlCommand optionCommand = new SqlCommand(optionQuery, connection);
            optionCommand.Parameters.AddWithValue("@CarId", carId);
            SqlDataReader optionReader = optionCommand.ExecuteReader();
            int index = 0;
            optionStates.Clear();

            while (optionReader.Read() && index < 4)
            {
                CheckBox optionCheckBox = GetOptionCheckBox(index);
                optionCheckBox.Text = optionReader["Option_Name"].ToString();
                optionCheckBox.Tag = optionReader["Option_Number"];
                optionCheckBox.Checked = optionStates.Count > index ? optionStates[index] : false;
                optionCheckBox.CheckedChanged += OptionCheckBox_CheckedChanged;
                index++;
            }
            optionReader.Close();
        }

        private CheckBox GetColorCheckBox(int index)
        {
            switch (index)
            {
                case 0: return checkBox2;
                case 1: return checkBox1;
                case 2: return checkBox4;
                case 3: return checkBox3;
                default: return null;
            }
        }

        private void ColorCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            if (checkBox.Checked)
            {
                selectedColorId = Convert.ToInt32(checkBox.Tag);
            }
            else
            {
                selectedColorId = 0;
            }
        }

        private CheckBox GetOptionCheckBox(int index)
        {
            switch (index)
            {
                case 0: return t1;
                case 1: return t2;
                case 3: return t4;
                case 2: return t3;
                default: return null;
            }
        }

        private void OptionCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            int optionId = Convert.ToInt32(checkBox.Tag);
            decimal optionPrice = GetOptionPrice(optionId);

            if (checkBox.Checked)
            {
                if (!selectedOptionIds.Contains(optionId))
                {
                    selectedOptionIds.Add(optionId);
                }
                totalPrice += optionPrice;
            }
            else
            {
                selectedOptionIds.Remove(optionId);
                totalPrice -= optionPrice;
            }
            label3.Text = "Цена: " + totalPrice.ToString("C");
        }
        private decimal GetOptionPrice(int optionId)
        {
            string query = "SELECT Option_Cost FROM Опции WHERE Option_Number = @OptionId";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@OptionId", optionId);
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    return Convert.ToDecimal(result);
                }
            }
            return 0;
        }


        private string GenerateVIN()
        {
            Random rand = new Random();
            string vin = "X" + rand.Next(100000, 999999).ToString("D6") + "X" + rand.Next(100000, 999999).ToString("D6");
            return vin;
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

        private void Granta_Load(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();
                LoadCarData(carId);
                LoadCarColors(carId);
                LoadCarOptions(carId);
            }
            catch (Exception)
            {

            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            HandleCheckBoxChanged(sender);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            HandleCheckBoxChanged(sender);
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            HandleCheckBoxChanged(sender);
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            HandleCheckBoxChanged(sender);
        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
            if (t4.Checked)
            {
                t3.Visible = false;
            }
            else
            {
                t3.Visible = true;
            }
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (t3.Checked)
            {
                t4.Visible = false;
            }
            else
            {
                t4.Visible = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LadaShop shop = new LadaShop(currentUserId);
            shop.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string vin = GenerateVIN();
            decimal price = totalPrice;
            int userId = currentUserId;
            int selectedCarId = carId;

            if (selectedColorId == 0)
            {

                texterros1.Visible = true;
                texterros1.Text = "Выберите цвет автомобиля!";
                texterros1.ForeColor = System.Drawing.Color.Red;
                return;
            }
            else
            {
                texterros1.Visible = false;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DateTime saleDate = DateTime.Now;
                string insertSaleQuery = @"INSERT INTO Продажи (VIN_Number, User_Number, Car_Number, Sale_Price, Sale_Date) VALUES (@VIN, @UserId, @CarId, @Price, @SaleDate)";
                using (SqlCommand saleCommand = new SqlCommand(insertSaleQuery, connection))
                {
                    saleCommand.Parameters.AddWithValue("@VIN", vin);
                    saleCommand.Parameters.AddWithValue("@UserId", userId);
                    saleCommand.Parameters.AddWithValue("@CarId", selectedCarId);
                    saleCommand.Parameters.AddWithValue("@Price", price);
                    saleCommand.Parameters.AddWithValue("@SaleDate", saleDate);

                    if (saleCommand.ExecuteNonQuery() > 0)
                    {
                        DateTime purchaseDate = DateTime.Now;
                        if (selectedOptionIds.Count > 0)
                        {
                            foreach (int selectedOptionId in selectedOptionIds)
                            {
                                string insertBuyerCarQuery = @"INSERT INTO Машины_покупателей (VIN_Number, User_Number, Car_ID, Color_Code, Purchase_Date, Option_Number) VALUES (@VIN, @UserId, @CarId, @ColorId, @PurchaseDate, @OptionId);";
                                using (SqlCommand buyerCarCommand = new SqlCommand(insertBuyerCarQuery, connection))
                                {
                                    buyerCarCommand.Parameters.AddWithValue("@VIN", vin);
                                    buyerCarCommand.Parameters.AddWithValue("@UserId", userId);
                                    buyerCarCommand.Parameters.AddWithValue("@CarId", selectedCarId);
                                    buyerCarCommand.Parameters.AddWithValue("@ColorId", selectedColorId);
                                    buyerCarCommand.Parameters.AddWithValue("@PurchaseDate", purchaseDate);
                                    buyerCarCommand.Parameters.AddWithValue("@OptionId", selectedOptionId);
                                    buyerCarCommand.ExecuteNonQuery();
                                }
                            }
                        }
                        else
                        {
                            string insertBuyerCarQuery = @"INSERT INTO Машины_покупателей (VIN_Number, User_Number, Car_ID, Color_Code, Purchase_Date) VALUES (@VIN, @UserId, @CarId, @ColorId, @PurchaseDate);";
                            using (SqlCommand buyerCarCommand = new SqlCommand(insertBuyerCarQuery, connection))
                            {
                                buyerCarCommand.Parameters.AddWithValue("@VIN", vin);
                                buyerCarCommand.Parameters.AddWithValue("@UserId", userId);
                                buyerCarCommand.Parameters.AddWithValue("@CarId", selectedCarId);
                                buyerCarCommand.Parameters.AddWithValue("@ColorId", selectedColorId);
                                buyerCarCommand.Parameters.AddWithValue("@PurchaseDate", purchaseDate);
                                buyerCarCommand.ExecuteNonQuery();
                            }
                        }
                        MessageBox.Show("Поздравляем! С вами скоро свяжется менеджер для уточнения деталей оплаты.");
                        LadaShop shop = new LadaShop(currentUserId);
                        shop.Show();
                        this.Hide();
                    }
                }
            }
        }
    }
}
