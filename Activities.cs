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
    public partial class Activities : Form
    {//Parameters to pass the user and account details to the activity screen
        private User loggedInUser;
        private AccManager accountManager;

        public Activities(User user, AccManager accountManager)
        {
            InitializeComponent();

            this.loggedInUser = user;
            this.accountManager = accountManager;
        }

        //Combobox selection options
        private void cmbAct_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedActivity = cmbAct.Text;

            //Different activity metrics
            if (selectedActivity == "Walking")
            {
                lblMetric1.Text = "Steps";
                lblMetric2.Text = "Distance (km)";
                lblMetric3.Text = "Time (minutes)";
            }
            else if (selectedActivity == "Swimming")
            {
                lblMetric1.Text = "Number of laps";
                lblMetric2.Text = "Average heart rate (bpm)";
                lblMetric3.Text = "Time (minutes)";
            }
            else if (selectedActivity == "Running")
            {
                lblMetric1.Text = "Speed (km/h)";
                lblMetric2.Text = "Distance (km)";
                lblMetric3.Text = "Time (minutes)";
            }
            else if (selectedActivity == "Hiking")
            {
                lblMetric1.Text = "Pace (min/km)";
                lblMetric2.Text = "Distance (km)";
                lblMetric3.Text = "Time (minutes)";
            }
            else if (selectedActivity == "Cycling")
            {
                lblMetric1.Text = "Speed (km/h)";
                lblMetric2.Text = "Distance (km)";
                lblMetric3.Text = "Time (minutes)";
            }
            else if (selectedActivity == "Weightlifting")
            {
                lblMetric1.Text = "Number of sets";
                lblMetric2.Text = "Weights lifted (kg)";
                lblMetric3.Text = "Time (minutes)";
            }
            

        }

        private void btnRecordAct_Click(object sender, EventArgs e)
        {
            double metric1;
            double metric2;
            double metric3;

            //Converting the string textbox input to double
            if (!double.TryParse(txtMetric1.Text, out metric1) ||
                !double.TryParse(txtMetric2.Text, out metric2) ||
                !double.TryParse(txtMetric3.Text, out metric3))
            {
                MessageBox.Show("Please enter valid numbers for all three metrics");
                return;
            }
            //Makes sure 0 isnt accepted for any metric
            if (metric1 <= 0 || metric2 <= 0 || metric3 <= 0)
            {
                MessageBox.Show("All activity metrics must be greater than zero.");
                return;
            }

            //Limit on the number of steps
            if (cmbAct.Text == "Walking" && metric1 > 100000)
            {
                MessageBox.Show("Please enter a realistic number of steps.");
                return;
            }

            //Reads the input and chooses the correct formula and displays it
            var activity = new Activity();
                double calories = activity.CalculateCalories(
                    cmbAct.Text,
                    metric1,
                    metric2,
                    metric3 );

                loggedInUser.AddCaloriesBurned(calories);
                accountManager.SaveChanges();

                lblCalResult.Text = "Calories Burned : " + calories;
            
        }

        private void btnBackToDash_Click(object sender, EventArgs e)
        {
            accountManager.SaveChanges();
            this.Close();
        }
    }
}
