using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.Helpers;

namespace TaskManagementProject.Views.User
{
    public class ProfileView : BaseView
    {
        public ProfileView()
        {
            Title = "Profile View";
        }

        private enum Options { ChangePassword = 1, GoBack }

        private void _PrintOptions()
        {
            Console.WriteLine("1. Change Password");
            Console.WriteLine("2. Go Back");
        }

        private Options _SelectOption()
        {
            return (Options)ConsoleHelper.ReadIntegerInRange(1, 2, "Enter the number of option [1,2]:");
        }

        private void _PerformOption(Options option)
        {
            switch (option)
            {
                case Options.ChangePassword:
                    new ChangePasswordView().Show();
                    break;
                case Options.GoBack:
                    break;
            }
        }
        public override void Show()
        {
            base.Show();
            Header();

            Console.WriteLine();
            Console.WriteLine($"UserID: {Global.CurrentUser.UserID}");
            Console.WriteLine($"Username: {Global.CurrentUser.Username}");
            Console.WriteLine();

            _PrintOptions();
            Options option = _SelectOption();
            _PerformOption(option);

            if (option != Options.GoBack)
                Show();

            Console.ReadKey();
        }
    }
}
