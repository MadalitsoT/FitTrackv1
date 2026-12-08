using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace finalassignment
{
    public class AccManager
    {
        //List to store usernames and passwords
        private List<User> users = new List<User>();


        //Failed attempts counter
        private Dictionary<string, int> failedAttempts =
            new Dictionary<string, int>(
                StringComparer.OrdinalIgnoreCase);

        //Locked accounts counter
        private HashSet<string> lockedAccounts =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

        //Shows where the Json text will be stored
        private string filePath = "users.Json";

        //Makes LoadUsers() run auto everytime we open the program so that the saved users can reflect
        public AccManager()
        {
            LoadUsers();
        }

        //Account registration manager
        public void RegisterUser (string username, string password)
        {
            //Check if user is existing/taken
            foreach (User existinguser in users)
            {
                if (existinguser.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("This username is already taken");
                }
            }

                //Username added/created
                User newuser = new User(username, password);
                users.Add(newuser);

                SaveUser();
        }

        //Account login manager
        public User LoginUser(string username, string password)
        {
            //Check if user has exceeded login attempts
            if (lockedAccounts.Contains(username))
            {
                throw new ArgumentException("This account has been locked due to repeated too many login attempts");
            }

            foreach (User existinguser in users)
            {
                if (existinguser.Username.Equals(
                    username, StringComparison.OrdinalIgnoreCase))
                {
                    //Check if password is correct
                    if (existinguser.VerifyPassword(password))
                    {
                        failedAttempts.Remove(username);
                        return existinguser;
                    }

                    //Record failed attempt
                    if (!failedAttempts.ContainsKey(username))
                    {
                        failedAttempts[username] = 0;
                    }

                    failedAttempts[username]++;

                    //Lock the account after 3 failed attempts
                    if (failedAttempts[username] >= 3)
                    {
                        lockedAccounts.Add(username);

                        throw new InvalidOperationException("You have exceeded your login attempts");

                    }
                    return null;
                }
            }
            return null;
        }

        //Save the users to the file that writes to json
        private void SaveUser()
        {
            List<UserData> dataToSave = new List<UserData>();

            //Ensures that each real user is stored in the other file
            foreach (User user in users)
            {
                dataToSave.Add(user.ToUserData());
            }

            //Actually does the serialization (converting C# object and converting it into Json text)
            string json = JsonSerializer.Serialize(dataToSave);

            //Takes all json text and writes them to a specific location
            File.WriteAllText(filePath,json);

        }

        //Public method for the dashboard to call to save changes
        public void SaveChanges()
        {
            SaveUser();
        }

        //Load users from json file back into program (read from the file)
        private void LoadUsers()
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            string json = File.ReadAllText(filePath);

            //Where the actual deserialization fron filePath happens
            List<UserData> loadedData = JsonSerializer.Deserialize<List<UserData>>(json);

            foreach(UserData data in loadedData)
            {
                User user = User.FromUserData(data);
                users.Add(user);
            }
        }

       
    }

}
