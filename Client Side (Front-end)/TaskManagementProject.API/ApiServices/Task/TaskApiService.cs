using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.API.ApiServices.Task.DTOs;

namespace TaskManagementProject.API.ApiServices.Task {
    public class TaskApiService : ApiServiceBase {
        public class Endpoints {
            public static string Route = $"{BaseURL}/api/v1/tasks";

            public static string AddNewTask = $"{Route}";

            public static string UpdateTask = $"{Route}";
            public static string DeleteTaskByID(int taskID, int userID) => $"{Route}/{taskID}/{userID}";
            public static string DoesTaskExistByID(int taskID, int userID) => $"{Route}/exists/{taskID}/{userID}";
            public static string GetTaskByID(int taskID, int userID) => $"{Route}/{taskID}/{userID}";
            public static string GetAllTasks(int userID, int page, int limit) => $"{Route}/{userID}?page={page}&limit={limit}";
        }

        public int? AddNewTask(NewTaskDTO task) {
            return Post<int?> (Endpoints.AddNewTask, task);
        }

        public bool DeleteTaskByID(int taskID, int userID) {
            return Delete<bool> (Endpoints.DeleteTaskByID(taskID, userID));
        }

        public bool UpdateTask(TaskDTO task) {
            return Put<bool> (Endpoints.UpdateTask, task);
        }

        public bool DoesTaskExistByID(int taskID, int userID) {
            return Get<bool> (Endpoints.DoesTaskExistByID(taskID, userID)); 
        }

        public TaskDTO? GetTaskByID(int taskID, int userID) {
            return Get<TaskDTO?> (Endpoints.GetTaskByID(taskID, userID));
        }

        public IEnumerable<TaskDTO>? GetAllTasks(int userID, int page = 1,int limit = 100) {
            return Get<IEnumerable<TaskDTO>?> (Endpoints.GetAllTasks(userID, page, limit));
        }
    }
}
