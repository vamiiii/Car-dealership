using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LadaC4nter
{
    public partial class UserAgreement : Form
    {
        public UserAgreement()
        {
            InitializeComponent();
            button1.Enabled = false;
            panel1.Scroll += panel1_Scroll;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Login Login = new Login();
            Login.Show();
            this.Hide();
        }

        private void panel1_Scroll(object sender, ScrollEventArgs e)
        {
            if (panel1.VerticalScroll.Value >= panel1.VerticalScroll.Maximum - panel1.ClientSize.Height)
            {
                button1.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Register Login = new Register();
            Login.Show();
            this.Hide();
        }
    }
}
