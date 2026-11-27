using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pravinkumar_Stores
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void lbl_sup_Click(object sender, EventArgs e)
        {

        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string fixedUsername = "Pravin";
            string fixedPassword = "123456";

            string enteredUsername = tb_username.Text;
            string enteredPassword = tb_pswrd.Text;

            if (enteredUsername == fixedUsername && enteredPassword == fixedPassword)
            {
              //  MessageBox.Show("Login Successful!");
                Home frm= new Home();
                frm.ShowDialog();
                this.Dispose();
                this.Visible = false;
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.");
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
