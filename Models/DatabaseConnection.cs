using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace AdminApp.Models
{
    public class DatabaseConnection
    {
        public static string connectionStr =
            "Data Source=510ECMAIN\\SQLEXPRESS;Initial Catalog=AdminDB;Integrated Security=True";

        public static List<User> GetAllUsers()
        {
            var users = new List<User>();

            using (var connection = new SqlConnection(connectionStr))
            {
                connection.Open();

                string query = @"SELECT Id, Username, Password, IsBlocked, RegistrationDate 
                                    FROM Users ORDER BY Id";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Id = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            Password = reader.GetString(2),
                            IsBlocked = reader.GetBoolean(3),
                            RegistrationDate = reader.GetDateTime(4)
                        });
                    }
                }
                connection.Close();
            }
           
            return users;
        }

        public static void AddUser(string userName, string password) 
        {
            var user = new User {
                Username = userName,
                Password = password
            };

            using (var connection = new SqlConnection(connectionStr))
            {

                string query = $"INSERT INTO Users(Username, Password) " +
                    $"VALUES('{user.Username}', '{user.Password}')";

                try
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    if (command.ExecuteNonQuery() == 1)
                    {
                        MessageBox.Show("Пользователь успешно создан!");
                    }
                    else
                    {
                        MessageBox.Show("Не удалось создать пользователя!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
        }
    }
}
