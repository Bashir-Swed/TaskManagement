using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementProject.Helpers {
    public class ConsoleHelper {

        public static int ReadPositiveInteger (string message = "Enter a positive integer:") {
            int number = 0;
            string s;
            Console.WriteLine(message);
            s = Console.ReadLine()??"";

            while (true) {
                while (!int.TryParse(s, out number)) {
                    Console.WriteLine("Please enter a positive integer number with correct format:");
                    s = Console.ReadLine() ?? "";
                }
                
                if (number <= 0) {
                    Console.WriteLine("Please enter a positive integer: ");
                    s = Console.ReadLine() ?? "";
                }
                else break;
            }

            return number;
        }


        public static int ReadIntegerInRange(int min,int max,string message="") {
            if (message == "")
                message = $"Enter an integer number in range [{min},{max}]:";

            int number = 0;
            string s;
            Console.WriteLine(message);
            s = Console.ReadLine() ?? "";

            while (true) {
                while (!int.TryParse(s, out number)) {
                    Console.WriteLine("Please enter an integer number with correct format:");
                    s = Console.ReadLine() ?? "";
                }

                if (number < min || number > max) {
                    Console.WriteLine($"Please enter an integer in range [{min},{max}]: ");
                    s = Console.ReadLine() ?? "";
                }
                else break;
            }

            return number;
        }
    }
}
