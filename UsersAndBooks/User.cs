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

        public async Task<bool> Registration(string username, string name, string password, string email, string extraInfo)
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

        public async Task<bool> LogIn(string username, string password)
        {
            try
            {
                MySqlConnection c = new MySqlConnection();
                c.ConnectionString = "Server=localhost;Port=3306;Database=userbook_db;Uid=root;Pwd=josh17rog;";
                await c.OpenAsync();
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = c;
                cmd.CommandText = "SELECT users.username, users.password FROM userbook_db.users;";

                //TODO: the rest of this using reader

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
