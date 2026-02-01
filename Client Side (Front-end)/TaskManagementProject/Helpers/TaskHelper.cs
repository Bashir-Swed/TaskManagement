using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.API.ApiServices.Task.DTOs;

namespace TaskManagementProject.Helpers
{
    public class TaskHelper {

        public static void PrintTasksAsTable(IEnumerable<TaskDTO> tasks) {
            PrintHeaderOfTasksTable();
            foreach (TaskDTO task in tasks) {
                PrintTaskAsLine(task);
            }
            Console.WriteLine("".PadLeft(100, '='));
        }

        private static void PrintHeaderOfTasksTable() {
            Console.WriteLine("".PadLeft(100, '='));
            Console.WriteLine($"|{"TaskID",-10}|{"Content",-87}|");
            Console.WriteLine("".PadLeft(100, '='));
        }

        public static void PrintTaskAsCard(TaskDTO task) {
            Console.WriteLine("".PadLeft(100, '='));
            Console.WriteLine($"Task ID: {task.TaskID}".PadRight(100 - 1));
            Console.WriteLine("Content:");
            Console.WriteLine(task.Content);
            Console.WriteLine("".PadLeft(100, '='));
        }

        public static void PrintTaskAsLine(TaskDTO task) {
            string content = task.Content;
            content = (content.Length > 77) ? content[0..73] + "..." : content;
            Console.WriteLine($"|{task.TaskID,-10}|{content,-87}|");
        }

        public static TaskDTO ReadTask() {
            TaskDTO task = new TaskDTO();
            task.TaskID = ConsoleHelper.ReadPositiveInteger("Enter the task id:");
            Console.WriteLine("Enter the task content:");
            task.Content = Console.ReadLine() ?? "";
            return task;
        }

        public static NewTaskDTO ReadNewTask() {
            NewTaskDTO task = new NewTaskDTO();
            Console.WriteLine("Enter the task content:");
            task.Content = Console.ReadLine() ?? "";
            return task;
        }
    }
}
