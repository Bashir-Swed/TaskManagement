using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementProject.Views {
    public abstract class BaseView {
        public string Title { get; set; } = "Base View";
        public virtual void Show() {
            Console.Clear();
        }
        public virtual void Header() {
            int space = 100 - Title.Length - 2;
            Console.WriteLine("".PadLeft(100, '='));
            Console.WriteLine($"|{Title.PadLeft(Title.Length + (space + 1) / 2).PadRight(100 - 2)}|");
            Console.WriteLine("".PadLeft(100, '='));
        }

    }
}
