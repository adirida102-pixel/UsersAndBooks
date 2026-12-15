using MySql.Data.MySqlClient;

namespace UsersAndBooks
{
    public class User
    {
        public int userID { get; set; }
        public string username { get; set; }
        public string name { get; set; }
        public string password { get; set; }
        public string email { get; set; }
        public string extraInfo { get; set; }

        public static async Task<bool> Registration(string username, string name, string password, string email, string extraInfo)
        {
            try
            {
                MySqlConnection c = new MySqlConnection();
                c.ConnectionString = "Server=localhost;Port=3306;Database=userbook_db;Uid=root;Pwd=josh17rog;";
                await c.OpenAsync();
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = c;
                cmd.CommandText = "INSERT INTO `userbook_db`.`users` (`username`, `name`, `password`, `email`, `extra_info`) VALUES (@username, @name, @password, @email, @extra_info);";
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@extra_info", extraInfo);

                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static async Task<bool> LogIn(string username, string password)
        {
            bool userFound = false;
            
            try
            {
                List<User> users = await GetUsers();
                foreach (User user in users)
                {
                    if (user.username == username && user.password == password)
                    {
                        userFound = true;
                    }
                }
                //MySqlConnection c = new MySqlConnection();
                //c.ConnectionString = "Server=localhost;Port=3306;Database=userbook_db;Uid=root;Pwd=josh17rog;";
                //await c.OpenAsync();
                //MySqlCommand cmd = new MySqlCommand();
                //cmd.Connection = c;
                //cmd.CommandText = "SELECT * FROM `userbook_db`.`users` WHERE ('username' = @username AND 'password' = @password);";
                //cmd.Parameters.AddWithValue("@username", username);
                //cmd.Parameters.AddWithValue("@password", password);
                //var reader = await cmd.ExecuteReaderAsync();
                //userFound = reader.HasRows;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }

            return userFound;
        }

        public static async Task<List<User>> GetUsers()
        {
            List<User> users = new List<User>();

            try
            {
                MySqlConnection c = new MySqlConnection();
                c.ConnectionString = "Server=localhost;Port=3306;Database=userbook_db;Uid=root;Pwd=josh17rog;";
                await c.OpenAsync();
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = c;
                cmd.CommandText = "SELECT * FROM userbook_db.users;";
                var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    User user = new User();
                    user.userID = reader.GetInt32(0);
                    user.username = reader.GetString(1);
                    user.name = reader.GetString(2);
                    user.password = reader.GetString(3);
                    user.email = reader.GetString(4);
                    user.extraInfo = reader.GetString(5);
                    users.Add(user);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return users;
        }

        public static async Task<bool> DeleteUser(string username, string password, string email)
        {
            try
            {
                MySqlConnection c = new MySqlConnection();
                c.ConnectionString = "Server=localhost;Port=3306;Database=userbook_db;Uid=root;Pwd=josh17rog;";
                await c.OpenAsync();
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = c;
                cmd.CommandText = "DELETE FROM `userbook_db`.`users` WHERE (`username` = @username AND `password` = @password AND `email` = @email);";
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@email", email);

                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static async Task<bool> UpdateUser(string username, string oldPassword, string newPassword, string email, string extraInfo)
        {
            try
            {
                MySqlConnection c = new MySqlConnection();
                c.ConnectionString = "Server=localhost;Port=3306;Database=userbook_db;Uid=root;Pwd=josh17rog;";
                await c.OpenAsync();
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = c;
                cmd.CommandText = "UPDATE `userbook_db`.`users` SET `password` = @newPassword, `email` = @email, `extra_info` = @extraInfo WHERE (`username` = @username) AND (`password` = @oldPassword);";
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@newPassword", newPassword);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@extraInfo", extraInfo);
                cmd.Parameters.AddWithValue("@oldPassword", oldPassword);

                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
// ADD OLD INFO AS DEFAULT