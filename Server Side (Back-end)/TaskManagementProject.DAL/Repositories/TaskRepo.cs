using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.DAL.DTOs.Task;

namespace TaskManagementProject.DAL.Repositories
{
    public class TaskRepo : RepoBase {
        public TaskRepo(IConfiguration config) : base(config) {}

        public int? AddNewTask(NewTaskDTO task) {
            string query = "SP_Task_AddNewTask";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UserID", task.UserID);
                        command.Parameters.AddWithValue("@Content", task.Content);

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

        public bool DeleteTaskByID(int taskID) {
            string query = "SP_Task_DeleteTaskByID";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@TaskID", taskID);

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

        public bool UpdateTask(TaskDTO task) {
            string query = "SP_Task_UpdateTask";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@TaskID", task.TaskID);
                        command.Parameters.AddWithValue("@Content", task.Content);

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

        public bool DoesTaskExistByID(int taskID,int userID) {
            string query = "SP_Task_DoesTaskExistByID";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@TaskID", taskID);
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

        public TaskDTO? GetTaskByID(int taskID) {
            string query = "SP_Task_GetTaskByID";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@TaskID", taskID);

                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read()) {
                            TaskDTO task = new TaskDTO();

                            task.TaskID = (int)reader["TaskID"];
                            task.UserID = (int)reader["UserID"];
                            task.Content = (string)reader["Content"];

                            return task;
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

        public IEnumerable<TaskDTO>? GetAllTasks(int userID,int page,int limit) {
            List<TaskDTO> tasks = new List<TaskDTO>();
            string query = "SP_Task_GetAllTasks";

            try {
                using (SqlConnection connection = new SqlConnection(ConnectionString)) {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UserID", userID);
                        command.Parameters.AddWithValue("@Page", page);
                        command.Parameters.AddWithValue("@Limit", limit);
                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read()) {
                            TaskDTO task = new TaskDTO();

                            task.UserID = userID;
                            task.TaskID = (int)reader["TaskID"];
                            task.UserID = (int)reader["UserID"];
                            task.Content = (string)reader["Content"];

                            tasks.Add(task);
                        }
                    }
                }
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
                return null;
            }

            return tasks;
        }
    }
}
