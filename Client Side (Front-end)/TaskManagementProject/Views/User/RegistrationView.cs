using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.Helpers;

namespace TaskManagementProject.Views.User
{
    public class RegistrationView : BaseView
    {

        enum Options { SignUp = 1, Login, Exit }
        public RegistrationView()
        {
            Title = "Registration View";
        }

        private void _PrintOptions()
        {
            Console.WriteLine("1. Sign UP");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
        }

        private Options _SelectOption()
        {
            return (Options)ConsoleHelper.ReadIntegerInRange(1, 3, "Enter the number of option [1,3]:");
        }

        private void _PerformOption(Options option)
        {
            switch (option)
            {
                case Options.Login:
                    new LoginView().Show();
                    break;
                case Options.SignUp:
                    new SignUpView().Show();
                    break;
                case Options.Exit:
                    break;
            }
        }

        public override void Show()
        {
            base.Show();
            Header();

            _PrintOptions();
            Options option = _SelectOption();
            _PerformOption(option);

            if (option != Options.Exit)
                Show();
        }
    }
}
