using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace LadaC4nter
{
    public partial class ResetPassword : Form
    {
        private SqlConnection connection;
        private Timer closeTimer;
        public ResetPassword()
        {
            InitializeComponent();
            string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;
            connection = new SqlConnection(connectionString);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string phoneNumber = textBox3.Text.Trim();
            string newPassword = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(newPassword))
            {
                errors.Visible = true;
                errors.Text = "Заполните все поля";
                errors.ForeColor = System.Drawing.Color.Red;
                return;
            }
            else
            {
                errors.Visible = false;
            }
            if (newPassword.Length < 8 || !newPassword.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                passerrors.Visible = true;
                errros1.Visible = false;
                label4.Visible = false;
                passerrors.Text = "Пароль минимум 8 символов, один спецсимвол.";
                passerrors.ForeColor = System.Drawing.Color.Red;
                return;
            }
            try
            {
                connection.Open();
                string checkQuery = "SELECT COUNT(*) FROM Пользователи WHERE Phone_Number = @PhoneNumber";
                SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                checkCommand.Parameters.AddWithValue("@PhoneNumber", phoneNumber);

                int userExists = (int)checkCommand.ExecuteScalar();

                if (userExists > 0)
                {
                    string updateQuery = "UPDATE Пользователи SET Password = @NewPassword WHERE Phone_Number = @PhoneNumber";
                    SqlCommand updateCommand = new SqlCommand(updateQuery, connection);
                    updateCommand.Parameters.AddWithValue("@NewPassword", newPassword);
                    updateCommand.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    updateCommand.ExecuteNonQuery();
                    passerrors.Visible = false;
                    label4.Visible = true;
                    errros1.Visible = false;
                    closeTimer = new Timer();
                    closeTimer.Interval = 2000;
                    closeTimer.Tick += CloseTimer_Tick;
                    closeTimer.Start();
                    label4.Text = "Пароль успешно изменён";
                    label4.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    passerrors.Visible = false;
                    errros1.Visible = true;
                    label4.Visible = false;
                    errros1.Text = "Пользователь с таким номером телефона не найден!";
                    errros1.ForeColor = System.Drawing.Color.Red;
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
        private void CloseTimer_Tick(object sender, EventArgs e)
        {
            closeTimer.Stop();
            Login Login = new Login();
            Login.Show();
            this.Hide();
        }

        private void errros1_Click(object sender, EventArgs e)
        {

        }

        private void passerrors_Click(object sender, EventArgs e)
        {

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

        private void button3_Click(object sender, EventArgs e)
        {
            string phoneNumber = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(phoneNumber))
            {
                errors1.Visible = true;
                errors1.Text = "Введите номер телефона";
                errors1.ForeColor = System.Drawing.Color.Red;
                return;
            }
            else
            {
                errors1.Visible = false;
            }

            try
            {
                connection.Open();
                string checkQuery = "SELECT COUNT(*) FROM Пользователи WHERE Phone_Number = @PhoneNumber";
                SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                checkCommand.Parameters.AddWithValue("@PhoneNumber", phoneNumber);

                int userExists = (int)checkCommand.ExecuteScalar();

                if (userExists > 0)
                {
                    errors1.Visible = false;
                    panel3.Visible = true;
                    button1.Visible = true;
                    button3.Visible = false;
                }
                else
                {
                    panel3.Visible = false;
                    errors1.Visible = true;
                    errors1.Text = "Пользователь с таким номером телефона не найден!";
                    errors1.ForeColor = System.Drawing.Color.Red;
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
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            panel3.Visible = false;
            errors1.Visible = false;
            button1.Visible = false;
            button3.Visible = true;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            errors.Visible = false;
            passerrors.Visible = false;
        }
    }
}
