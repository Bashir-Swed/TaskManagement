using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.API.ApiServices.Task;
using TaskManagementProject.API.ApiServices.Task.DTOs;
using TaskManagementProject.Helpers;
using TaskManagementProject.Views.User;

namespace TaskManagementProject.Views.Task {
    public class ListTasksView : BaseView {
        private readonly TaskApiService _taskApiService = new TaskApiService();
        private List<TaskDTO> _tasks = new List<TaskDTO>();
        private int _page = 1;
        private int _limit = 2;
        public ListTasksView() {
            Title = "List Tasks View";
        }

        private enum Options { LoadMore = 1, GoBack }

        private void _PrintOptions() {
            Console.WriteLine("1. Load More");
            Console.WriteLine("2. Go Back");
        }

        private Options _SelectOption() {
            return (Options)ConsoleHelper.ReadIntegerInRange(1, 2, "Enter the number of option [1,2]:");
        }

        private void _PerformOption(Options option) {
            switch (option) {
                case Options.LoadMore:
                    _page++;
                    break;
                case Options.GoBack:
                    break;
            }
        }

        public override void Show() {
            base.Show();
            Header();

            try {
                List<TaskDTO>? tasks = _taskApiService.GetAllTasks(Global.CurrentUser?.UserID ?? -1, _page, _limit)?.ToList();

                if (tasks == null) {
                    _page--;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Some errors occurred");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else {
                    if (tasks.Count == 0) _page--; 
                    foreach (var task in tasks) 
                        _tasks.Add(task);
                    Console.WriteLine($"#Count {_tasks.Count}");
                    TaskHelper.PrintTasksAsTable(_tasks);
                }

                _PrintOptions();
                Options option = _SelectOption();
                _PerformOption(option);
                if (option != Options.GoBack)
                    Show();

            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey();
            }

        }
    }
}
