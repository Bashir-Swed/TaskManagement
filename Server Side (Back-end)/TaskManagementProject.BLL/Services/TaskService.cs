using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.DAL.DTOs.Task;
using TaskManagementProject.DAL.Repositories;

namespace TaskManagementProject.BLL.Services
{
    public class TaskService {
        private readonly TaskRepo _taskRepo;
        private readonly UserRepo _userRepo;

        public TaskService(UserRepo userRepo, TaskRepo taskRepo) {
            _userRepo = userRepo;
            _taskRepo = taskRepo;
        }

        public int? AddNewTask(NewTaskDTO task) {
            if (string.IsNullOrEmpty(task.Content)) throw new CustomValidationException($"The content of task is required");
            if (!_userRepo.DoesUserExistByID(task.UserID)) throw new CustomValidationException($"The user with id = {task.UserID} was not found");
            
            return _taskRepo.AddNewTask(task);
        }

        public bool DeleteTaskByID(int taskID, int userID) {
            if (!DoesTaskExistByID(taskID, userID)) throw new CustomValidationException($"The task with id = {taskID} was not found");
            
            return _taskRepo.DeleteTaskByID(taskID);
        }


        // Update only the content of the task
        public bool UpdateTask(TaskDTO task) {
            if (!DoesTaskExistByID(task.TaskID,task.UserID)) throw new CustomValidationException($"The task with id = {task.TaskID} was not found");
            if (string.IsNullOrEmpty(task.Content)) throw new CustomValidationException($"The content of task is required");
            
            return _taskRepo.UpdateTask(task);
        }

        public bool DoesTaskExistByID(int taskID,int userID) {
            
            return _taskRepo.DoesTaskExistByID(taskID, userID);
        }

        public TaskDTO? GetTaskByID(int taskID,int userID) {
            if (!DoesTaskExistByID(taskID,userID)) throw new CustomValidationException($"The task with id = {taskID} was not found");

            return _taskRepo.GetTaskByID(taskID);
        }

        public IEnumerable<TaskDTO>? GetAllTasks(int userID, int page, int limit) {
            if (!_userRepo.DoesUserExistByID(userID)) throw new CustomValidationException($"The user with id = {userID} was not found");
            if (page <= 0) throw new CustomValidationException($"The page number must to be positive");
            if (limit <= 0) throw new CustomValidationException($"The page size must to be positive");
            return _taskRepo.GetAllTasks(userID,page,limit);
        }
    }
}
