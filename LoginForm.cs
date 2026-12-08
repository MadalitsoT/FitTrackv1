using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace finalassignment
{
    public partial class Login : Form
    {
        private AccManager accountManager;
        public Login(AccManager manager)
        {
            InitializeComponent();
            accountManager = manager;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                //Username and password must match for successful login
                User LoggedInUser = accountManager.LoginUser(
                    textBoxUsername.Text,
                    textBoxPassword.Text
                    );

                if (LoggedInUser != null)
                {
                    MessageBox.Show("Login successful");

                    this.Hide();

                    var dashboard = new DashboardFT(LoggedInUser, accountManager);
                    dashboard.ShowDialog();

                    this.Show();
                }
                else
                {
                    MessageBox.Show("Incorrect username or password");
                }
            }
            catch(InvalidOperationException error)
            {
                MessageBox.Show(error.Message);
            }


        }

        private void btnNewRegister_Click(object sender, EventArgs e)
        {
            FitTrackRegister registerForm = new FitTrackRegister(accountManager);

            registerForm.ShowDialog();
        }

        
    }
}
