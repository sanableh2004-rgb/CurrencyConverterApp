using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if(username=="Admin" && password == "123")
            {
                this.Hide();
                this.DialogResult = DialogResult.OK;
               
                this.Close();
            }
            else
            {
                MessageBox.Show("خطأ في تسجيل الدخول", "اسم المستخدم أو كلمة المرور غير صحيحة.", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            txtPassword.Clear();
            txtPassword.Focus();
        }

       
    }
}
