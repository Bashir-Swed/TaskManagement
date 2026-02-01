using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.API.ApiServices.User;
using TaskManagementProject.API.ApiServices.User.DTOs;

namespace TaskManagementProject.Views.User
{
    public class ChangePasswordView : BaseView
    {

        private readonly UserApiService _userApiService = new UserApiService();
        public ChangePasswordView()
        {
            Title = "Change Password View";
        }

        public override void Show()
        {
            base.Show();
            Header();

            ChangePasswordDTO passwordDTO = new ChangePasswordDTO();
            Console.WriteLine("Enter Old Password:");
            passwordDTO.OldPassword = Console.ReadLine() ?? "";
            Console.WriteLine("Enter New Password:");
            passwordDTO.NewPassword = Console.ReadLine() ?? "";

            passwordDTO.UserID = Global.CurrentUser?.UserID??-1;

            try
            {
                bool ok = _userApiService.ChangePassword(passwordDTO);
                if (ok)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("The password was changed successfully");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("The password was not changed");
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
