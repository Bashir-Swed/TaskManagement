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
    public class AddNewTaskView : BaseView
    {

        private readonly TaskApiService _taskApiService = new TaskApiService();
        public AddNewTaskView()
        {
            Title = "Add New Task View";
        }

        public override void Show()
        {
            base.Show();
            Header();

            Console.WriteLine("Enter a new task info:");
            NewTaskDTO task = TaskHelper.ReadNewTask();
            task.UserID = Global.CurrentUser?.UserID??-1;


            try
            {
                int? id = _taskApiService.AddNewTask(task);

                if (id.HasValue)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"The task was added successfully with id = {id.Value}");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("The task was not added");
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
