using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementProject.DAL.DTOs.Task
{
    public class TaskDTO
    {
        public int TaskID { get; set; }
        public int UserID { get; set; }
        public string Content { get; set; }
    }
}
