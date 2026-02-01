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
    public class FindTaskView : BaseView
    {
        private readonly TaskApiService _taskApiService = new TaskApiService();
        public FindTaskView()
        {
            Title = "Find Task View";
        }

        public override void Show()
        {
            base.Show();
            Header();

            int taskID = ConsoleHelper.ReadPositiveInteger("Enter the task id:");


            try
            {
                TaskDTO? task = _taskApiService.GetTaskByID(taskID, Global.CurrentUser?.UserID ?? -1);

                if (task == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Some errors occurred");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                    TaskHelper.PrintTaskAsCard(task);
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
