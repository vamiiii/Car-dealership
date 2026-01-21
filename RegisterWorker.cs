using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LadaC4nter
{
    public partial class RegisterWorker : Form
    {
        private Timer closeTimer;
        public RegisterWorker()
        {
            InitializeComponent();

            loginerrors.Visible = true;
            loginerrors.Text = "Логин минимум 4 символа (цифр и латинских букв)";
            loginerrors.ForeColor = System.Drawing.Color.Black;

            passerrors.Visible = true;
            passerrors.Text = "Пароль минимум 8 символов, один спецсимвол.";
            passerrors.ForeColor = System.Drawing.Color.Black;

            fioerrors.Visible = true;
            fioerrors.Text = "Введите ФИО.";
            fioerrors.ForeColor = System.Drawing.Color.Black;

            phoneerrors.Visible = true;
            phoneerrors.Text = "Номер телефона (начинается с 8 и содержит 11 цифр).";
            phoneerrors.ForeColor = System.Drawing.Color.Black;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            CarCenter CarCenter = new CarCenter();
            CarCenter.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string confirmPassword = textBox3.Text.Trim();
            string fio = textBox5.Text.Trim();
            string phone = textBox4.Text.Trim();

            bool hasErrors = false;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(fio) || string.IsNullOrEmpty(phone))
            {
                texterros.Visible = true;
                texterros.Text = "Заполните все поля";
                texterros.ForeColor = System.Drawing.Color.Red;
                hasErrors = true;
            }
            else
            {
                texterros.Visible = false;
            }


            if (login.Length < 4 || login.Length > 50 || !Regex.IsMatch(login, @"^[a-zA-Z0-9]+$") || !Regex.IsMatch(login, @"[a-zA-Z]"))
            {
                loginerrors.Visible = true;
                loginerrors.Text = "Логин минимум 4 символа (цифр и латинских букв)";
                loginerrors.ForeColor = System.Drawing.Color.Red;
                hasErrors = true;
            }
            else
            {
                loginerrors.Visible = true;
                loginerrors.Text = "Корректный логин.";
                loginerrors.ForeColor = System.Drawing.Color.Green;
            }

            if (password.Length < 8 || !password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                passerrors.Visible = true;
                passerrors.Text = "Пароль минимум 8 символов, один спецсимвол.";
                passerrors.ForeColor = System.Drawing.Color.Red;
                hasErrors = true;
            }
            else
            {
                passerrors.Visible = true;
                passerrors.Text = "Корректный пароль.";
                passerrors.ForeColor = System.Drawing.Color.Green;
            }

            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                pass1errors.Visible = true;
                pass1errors.Text = "Пароли не совпадают.";
                pass1errors.ForeColor = System.Drawing.Color.Red;
                hasErrors = true;
            }
            else if (password != confirmPassword)
            {
                pass1errors.Visible = true;
                pass1errors.Text = "Пароли не совпадают.";
                pass1errors.ForeColor = System.Drawing.Color.Red;
                hasErrors = true;
            }
            else
            {
                pass1errors.Visible = true;
                pass1errors.Text = "Пароли совпадают.";
                pass1errors.ForeColor = System.Drawing.Color.Green;
            }


            if (!Regex.IsMatch(fio, @"^[А-Яа-яЁёA-Za-z\s]+$") || fio.Length < 10)
            {
                fioerrors.Visible = true;
                fioerrors.Text = "Некоректное ФИО.";
                fioerrors.ForeColor = System.Drawing.Color.Red;
                hasErrors = true;
            }
            else
            {
                fioerrors.Visible = true;
                fioerrors.Text = "Коректное ФИО.";
                fioerrors.ForeColor = System.Drawing.Color.Green;
            }

            if (phone.Length != 11 || !phone.All(char.IsDigit) || !phone.StartsWith("8"))
            {
                phoneerrors.Visible = true;
                phoneerrors.Text = "Введите номер телефона (начинается с 8 и содержит 11 цифр).";
                phoneerrors.ForeColor = System.Drawing.Color.Red;
                hasErrors = true;
            }
            else
            {
                phoneerrors.Visible = true;
                phoneerrors.Text = "Корректный номер телефона.";
                phoneerrors.ForeColor = System.Drawing.Color.Green;
            }

            if (hasErrors)
            {
                return;
            }

            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["LadaCenter.Properties.Settings.CSCConnection"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string checkUserQuery = "SELECT COUNT(*) FROM Пользователи WHERE Login = @login OR Phone_Number = @phone"; ;
                    using (SqlCommand cmd = new SqlCommand(checkUserQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@phone", phone);

                        int userExists = (int)cmd.ExecuteScalar();
                        if (userExists > 0)
                        {
                            dubleacc.Visible = true;
                            dubleacc.Text = "Пользователь с таким логином или номером телефона уже \nсуществует";
                            dubleacc.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                        else
                        {
                            dubleacc.Visible = false;
                        }
                    }
                    string insertQuery = "INSERT INTO Пользователи (Login, Password, Phone_Number, Full_Name, Role) VALUES (@login, @password, @phone, @fio, @role)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@fio", fio);
                        cmd.Parameters.AddWithValue("@role", 3);

                        cmd.ExecuteNonQuery();
                    }
                    closeTimer = new Timer();
                    closeTimer.Interval = 2000;
                    closeTimer.Tick += CloseTimer_Tick;
                    closeTimer.Start();
                    label6.Visible = true;
                }
            }
            catch (Exception)
            {

            }
        }
        private void CloseTimer_Tick(object sender, EventArgs e)
        {
            closeTimer.Stop();
            CarCenter CarCenter = new CarCenter();
            CarCenter.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {

                textBox2.UseSystemPasswordChar = false;
                textBox3.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
                textBox3.UseSystemPasswordChar = true;
            }
        }
    }
}
