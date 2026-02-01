using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.DAL.DTOs.User;

namespace TaskManagementProject.DAL.Repositories
{
    public class UserRepo : RepoBase {
        public UserRepo(IConfiguration config) : base(config) {}

        public int? AddNewUser (NewUserDTO newUser) {
            string query = "SP_User_AddNewUser";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@Username", newUser.Username);
                        command.Parameters.AddWithValue("@Password", newUser.Password);

                        int id = (int) command.ExecuteScalar();
                        return id;
                    }
                }
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }

            return null;
        }

        public bool ChangePassword(ChangePasswordDTO user) {
            string query = "SP_User_ChangePassword";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@UserID", user.UserID);
                        command.Parameters.AddWithValue("@NewPassword", user.NewPassword);
                        command.Parameters.AddWithValue("@OldPassword", user.OldPassword);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            return true;
                    }
                }
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }

            return false;

        }

        public bool DoesUserExistByID(int userID) {
            string query = "SP_User_DoesUserExistByID";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@UserID", userID);

                        bool doesExist = (bool)command.ExecuteScalar();
                        return doesExist;
                    }
                }
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }

            return false;
        }

        public bool DoesUserExistByUsername(string username) {
            string query = "SP_User_DoesUserExistByUsername";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Username", username);

                        bool doesExist = (bool)command.ExecuteScalar();
                        return doesExist;
                    }
                }
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }

            return false;
        }

        public bool DoesUserExistByUsernameAndPassword(string username, string password) {
            string query = "SP_User_DoesUserExistByUsernameAndPassword";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);

                        bool doesExist = (bool)command.ExecuteScalar();
                        return doesExist;
                    }
                }
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }

            return false;
        }

        public UserDTO? GetUserByID(int userID) {
            string query = "SP_User_GetUserByID";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UserID", userID);

                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read()) {
                            UserDTO user = new UserDTO();

                            user.UserID = (int)reader["UserID"];
                            user.Username = (string)reader["Username"];

                            return user;
                        }
                    }
                }
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }

            return null;
        }

        public UserDTO? GetUserByUsernameAndPassword(string username, string password) {
            string query = "SP_User_GetUserByUsernameAndPassword";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);

                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read()) {
                            UserDTO user = new UserDTO();

                            user.UserID = (int)reader["UserID"];
                            user.Username = (string)reader["Username"];

                            return user;
                        }
                    }
                }
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }

            return null;
        }
    }
}
