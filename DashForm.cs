using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace finalassignment
{
    public partial class DashboardFT : Form
    {
        private User loggedInUser;
        private AccManager accountManager;

        public DashboardFT(User user, AccManager accountManager)
        {
            InitializeComponent();
            this.loggedInUser = user;
            this.accountManager = accountManager;
        }


        private void DashForm_Load(object sender, EventArgs e)
        {
            UpdateDashboard();
        }

        //Method for the dashboard to update and refresh
        private void UpdateDashboard()
        {
             //Dashboard details display
            lblWelcome.Text = "Welcome,  " + loggedInUser.Username;

            lblGoal.Text = "Calorie Goal : " + loggedInUser.CalorieGoal;
            lblCalsBurned.Text = "Total Calories Burned : " + loggedInUser.TotalCaloriesBurned;
            lblCalsRemaining.Text = "Total Calories Remaining To Goal : " + loggedInUser.GetRemainingCalories();

             if (loggedInUser.achieveGoal())
            {
                lblGoalStatus.Text = "Congrats, Goal Achieved!";
            }
            else
            {
                lblGoalStatus.Text = " Goal Not Achieved, Keep Going! " + loggedInUser.Username;
            }

            if (loggedInUser.CalorieGoal > 0)
            {
                double percentage =
                    (loggedInUser.TotalCaloriesBurned /
                     loggedInUser.CalorieGoal) * 100;

                progressCalories.Value =
                    (int)Math.Min(percentage, 100);
            }
            else
            {
                progressCalories.Value = 0;
            }
            if (loggedInUser.CalorieGoal > 0)
            {
                double percentage =
                    (loggedInUser.TotalCaloriesBurned / loggedInUser.CalorieGoal) * 100;

                progressCalories.Value = Math.Max(0, Math.Min(100, (int)percentage));

                lblProgressPercentage.Text = $"{percentage:F1}%";
            }
            else
            {
                progressCalories.Value = 0;
                lblProgressPercentage.Text = "0%";
            }

        }

        private void btnSetGoal_Click(object sender, EventArgs e)
        {
            //Converting the string input into a double which was initialized
            double goal;

            if (!double.TryParse(textGoalInput.Text, out goal))
            {
                MessageBox.Show(" Please enter a valid goal ");
                return;
            }
            try
            {
                //Making sure the details refresh after an input
                loggedInUser.setGoal(goal);
                accountManager.SaveChanges();
                UpdateDashboard();
                
                MessageBox.Show(" Calorie goal set successfully ");
            }
            catch (ArgumentException error)
            {
                MessageBox.Show(error.Message);
            }
        }
        //Jump to activity recording form
        private void btnRecordAct_Click(object sender, EventArgs e)
        {
            var activity = new Activities(loggedInUser, accountManager);
            activity.ShowDialog();
            UpdateDashboard();
        }
        //Log out button functionality
        private void btnLogout_Click(object sender, EventArgs e)
        {
            accountManager.SaveChanges();
            this.Close();
        }
    }
}
