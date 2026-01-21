using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace LadaC4nter
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UserAgreement registration = new UserAgreement();
            registration.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ResetPassword registration = new ResetPassword();
            registration.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                errors2.Visible = false;
                errors.Visible = true;
                errors.Text = "Введите логин и пароль!";
                errors.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT Role, Full_Name FROM Пользователи WHERE Login = @login AND Password = @password";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int role = reader.GetInt32(0);
                                string fullName = reader.GetString(1);

                                if (role == 1)
                                {
                                    int userId = GetUserIdFromDatabase(login, password);
                                    LadaShop userForm = new LadaShop(userId);
                                    userForm.Show();
                                    this.Hide();
                                }
                                else if (role == 2)
                                {
                                    CarCenter center = new CarCenter(fullName);
                                    center.Show();
                                    this.Hide();
                                }
                                else if (role == 3)
                                {
                                    WorkCenter worker = new WorkCenter(fullName);
                                    worker.Show();
                                    this.Hide();
                                }
                            }
                            else
                            {
                                errors.Visible = false;
                                errors2.Visible = true;
                                errors2.Text = "Возможно вы ввели неверный логин или пароль";
                                errors2.ForeColor = System.Drawing.Color.Red;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            errors.Visible = false;
            errors2.Visible = false;
        }

        private void textBox2_Click(object sender, EventArgs e)
        {
            errors.Visible = false;
            errors2.Visible = false;
        }

        public int GetUserIdFromDatabase(string login, string password)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            string query = "SELECT User_Number FROM Пользователи WHERE Login = @Login AND Password = @Password";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Login", login);
                    command.Parameters.AddWithValue("@Password", password);

                    var result = command.ExecuteScalar();

                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                    else
                    {
                        return -1;
                    }
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {

                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }
    }
}
