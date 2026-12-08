using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalassignment
{
    //Setting all the calorie calculation formulas for each activity
    public class Activity
    {
        public double CalculateCalories(string activityType, double metric1, double metric2, double metric3)
        {
            double calories = 0;

            if (activityType == "Walking")
            {
                calories = metric1 * 0.04;
            }
            else if (activityType == "Swimming")
            {
                calories = (metric1 * 2) + (metric3 * 4);
            }
            else if (activityType == "Running")
            {
                calories = (metric1 * metric2) * 0.5;
            }
            else if (activityType == "Hiking")
            {
                calories = (metric2 * 10) + (metric3 * 3);
            }
            else if (activityType == "Cycling")
            {
                calories = (metric1 * metric3) * 0.3;
            }
            else if (activityType == "Weightlifting")
            {
                calories = (metric1 * 2) + (metric2 * 0.2) + (metric3 * 3);
            }
            else
            {
                throw new ArgumentException("Invalid activity selected.");
            }
            return calories;
        }
    }
}
