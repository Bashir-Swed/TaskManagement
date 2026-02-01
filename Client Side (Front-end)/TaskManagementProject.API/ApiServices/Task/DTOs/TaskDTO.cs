using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementProject.API.ApiServices.Task.DTOs {
    public class TaskDTO
    {
        public int TaskID { get; set; }
        public int UserID { get; set; }
        public string Content { get; set; }
    }
}
