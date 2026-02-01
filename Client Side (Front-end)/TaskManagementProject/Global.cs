using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.API.ApiServices.User.DTOs;

namespace TaskManagementProject {
    public class Global {

        public static UserDTO? CurrentUser { get; set; } = null;
    }
}
