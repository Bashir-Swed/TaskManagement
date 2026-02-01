using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.API.ApiServices.User;
using TaskManagementProject.API.ApiServices.User.DTOs;
using TaskManagementProject.Helpers;

namespace TaskManagementProject.Views.User
{
    public class SignUpView : BaseView {

        private readonly UserApiService _userApiService = new UserApiService();
        public SignUpView() {
            Title = "Sign UP View";
        }

        public override void Show() {
            base.Show();
            Header();

            NewUserDTO newUser = new NewUserDTO();

            Console.WriteLine("Enter Username:");
            newUser.Username = Console.ReadLine() ?? "";
            Console.WriteLine("Enter Password:");
            newUser.Password = Console.ReadLine() ?? "";

            try {
                int? id = _userApiService.AddNewUser(newUser);
                if (id.HasValue) {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"The user was added successfully with id = {id.Value}");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.ReadKey();

                    Global.CurrentUser = new UserDTO() {
                        UserID = id.Value,
                        Username = newUser.Username
                    };
                    new HomeView().Show();
                }
                else {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("The user was not added");
                    Console.ForegroundColor = ConsoleColor.White;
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
