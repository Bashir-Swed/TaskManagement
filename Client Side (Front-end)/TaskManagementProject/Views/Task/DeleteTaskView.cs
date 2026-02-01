using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.API.ApiServices.Task;
using TaskManagementProject.Helpers;

namespace TaskManagementProject.Views.Task
{
    public class DeleteTaskView : BaseView
    {
        private readonly TaskApiService _taskApiService = new TaskApiService();
        public DeleteTaskView()
        {
            Title = "Delete Task View";
        }

        public override void Show()
        {
            base.Show();
            Header();

            int taskID = ConsoleHelper.ReadPositiveInteger("Enter the task id:");

            try
            {
                bool ok = _taskApiService.DeleteTaskByID(taskID,Global.CurrentUser?.UserID??-1);

                if (ok)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("The task was deleted successfully");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("The task was not deleted");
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
