using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace finalassignment
{
    public class User
    {
        //Private Fields
        private string username;
        private string passwordHash;
        private double calorieGoal;
        private double totalCaloriesBurned;

        //Constructor
        public User(string username, string password)
        {
            if (!ValidateUsername(username))
            {
                throw new ArgumentException("Invalid username");
            }
            if (!ValidatePassword(password))
            {
                throw new ArgumentException("Invalid password");
            }
            this.username = username;
            this.passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            calorieGoal = 0;
            totalCaloriesBurned = 0;
        }

        private User()
        {

        }

        public string Username
        {
            get { return username; }
        }
        public double CalorieGoal
        {
            get { return calorieGoal; }
        }
        public double TotalCaloriesBurned
        {
            get { return totalCaloriesBurned; }  
        }

        //Methods
        //Username Validation
        public static bool ValidateUsername(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return false;
            }
            foreach (char character in username)
            {
                if (!char.IsLetterOrDigit(character))
                {
                    return false;
                }
            }
            return true;
        }
        //Password Validation
        public static bool ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length != 12)
            { 
                return false;
            }
            return password.Any(Char.IsUpper) && password.Any(Char.IsLower);
        }

        //Password Hashing (Security)
        private static string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }
        //Password Verification
        public bool VerifyPassword(string enteredPassword)
        {
            if (string.IsNullOrEmpty(enteredPassword))
            {
                return false;
            }
            return BCrypt.Net.BCrypt.Verify
                (
                enteredPassword,
                passwordHash);
        }

        //Setting calorie goal
        public void setGoal (double calories)
        {
            if (calories <= 0)
            {
                throw new ArgumentException("Calorie goal must be greater than zero");
            }
            calorieGoal = calories;

        }

        //Goal achievement check
        public bool achieveGoal()
        {
            return calorieGoal > 0 && totalCaloriesBurned >= calorieGoal;
        }

        //Addition of burned calories to counter 
        public void AddCaloriesBurned(double calories)
        {
            if (calories < 0)
            {
                throw new ArgumentException("Calories cannot be negative");
            }

            totalCaloriesBurned = totalCaloriesBurned + calories;

            
        }

        //Calculating remaining calories
        public double GetRemainingCalories ()
        {
            double remaining = calorieGoal - totalCaloriesBurned;

            if (remaining < 0)
            {
                return 0;
            }

            return remaining;
        }

        //Connection to userData class and makes a svable version of <users>
        public UserData ToUserData()
        {
            var data = new UserData();

            data.username = username;
            data.passwordHash = passwordHash;
            data.calorieGoal = calorieGoal;
            data.totalCaloriesBurned = totalCaloriesBurned;

            return data;
        }

        public static User FromUserData (UserData data)
        {
            var user = new User();

            user.username = data.username;
            user.passwordHash = data.passwordHash;
            user.calorieGoal = data.calorieGoal;
            user.totalCaloriesBurned = data.totalCaloriesBurned;

            return user;
        }


    }
}
