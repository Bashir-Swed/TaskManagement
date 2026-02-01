using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.API.ApiServices.User;
using TaskManagementProject.API.ApiServices.User.DTOs;

namespace TaskManagementProject.Views.User
{
    public class LoginView : BaseView {
        private readonly UserApiService _userApiService = new UserApiService();

        public LoginView() {
            Title = "Login View";
        }

        public override void Show() {
            base.Show();
            Header();

            string username, password;
            Console.WriteLine("Enter Username:");
            username = Console.ReadLine() ?? "";
            Console.WriteLine("Enter Password:");
            password = Console.ReadLine() ?? "";


            try {
                UserDTO? user = _userApiService.GetUserByUsernameAndPassword(username, password);
                if (user == null)
                    Console.WriteLine("Some errors occurred");
                else {
                    Global.CurrentUser = user;
                    new HomeView().Show();
                }
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.ReadKey();
        }
    }
}
