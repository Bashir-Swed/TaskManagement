using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementProject.API.ApiServices.Task.DTOs {
    public class NewTaskDTO {
        public int UserID { get; set; }
        public string Content { get; set; }
    }
}
