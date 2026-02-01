using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.Helpers;
using TaskManagementProject.Views.Task;
using TaskManagementProject.Views.User;

namespace TaskManagementProject.Views {
    public class HomeView : BaseView {

        private enum Options { AddNewTask = 1, DeleteTask, UpdateTask, FindTask, AllTask,Profile, GoBack }
        public HomeView() {
            Title = "Home View";
        }

        private void _PrintOptions() {
            Console.WriteLine("1. Add New Task");
            Console.WriteLine("2. Delete Task");
            Console.WriteLine("3. Update Task");
            Console.WriteLine("4. Find Task");
            Console.WriteLine("5. All Tasks");
            Console.WriteLine("6. Profile");
            Console.WriteLine("7. Go Back");
        }

        private Options _SelectOption() {
            return (Options)ConsoleHelper.ReadIntegerInRange(1, 7, "Enter the number of option [1,7]:");
        }

        private void _PerformOption(Options option) {
            switch (option) {
                case Options.AddNewTask:
                    new AddNewTaskView().Show();
                    break;
                case Options.DeleteTask:
                    new DeleteTaskView().Show();
                    break;
                case Options.UpdateTask:
                    new UpdateTaskView().Show();
                    break;
                case Options.FindTask:
                    new FindTaskView().Show();
                    break;
                case Options.AllTask:
                    new ListTasksView().Show();
                    break;
                case Options.Profile:
                    new ProfileView().Show();
                    break;
                case Options.GoBack:
                    Global.CurrentUser = null;
                    break;
            }
        }

        public override void Show() {
            base.Show();
            Header();

            _PrintOptions();
            Options option = _SelectOption();
            _PerformOption(option);
            if (option != Options.GoBack) 
                Show();
        }
    }
}
