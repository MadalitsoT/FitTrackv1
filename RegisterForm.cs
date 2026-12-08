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
    public partial class FitTrackRegister : Form
        
    {
        private AccManager accountManager;

        public FitTrackRegister(AccManager manager)
        {
            InitializeComponent();
            accountManager = manager;
        }

        

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                //Confirm password must match the original password
                if (textBoxPassword.Text != textBoxConfirm.Text)
                {
                    MessageBox.Show("The passwords don't match");
                    return;
                }

                //Take the input in username and password to the RegisterUser class
                accountManager.RegisterUser(
                    textBoxUsername.Text,
                    textBoxPassword.Text
                    );

                MessageBox.Show(" Registration complete ");
            }
            catch (ArgumentException error)
            {
                MessageBox.Show(error.Message);
            }
        }

        private void btnBackLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
