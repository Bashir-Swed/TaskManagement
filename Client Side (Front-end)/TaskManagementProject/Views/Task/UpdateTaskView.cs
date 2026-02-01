using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.API.ApiServices.Task;
using TaskManagementProject.API.ApiServices.Task.DTOs;
using TaskManagementProject.Helpers;

namespace TaskManagementProject.Views.Task
{
    public class UpdateTaskView : BaseView
    {
        private readonly TaskApiService _taskApiService = new TaskApiService();
        public UpdateTaskView()
        {
            Title = "Update Task View";
        }

        public override void Show()
        {
            base.Show();
            Header();

            Console.WriteLine("Enter the task info:");
            TaskDTO task = TaskHelper.ReadTask();
            task.UserID = Global.CurrentUser?.UserID ?? -1;
            try
            {
                bool ok = _taskApiService.UpdateTask(task);
                if (ok)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("The task was updated successfully");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("The task was not updated");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }


            Console.ReadKey();
        }
    }
}
