using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementProject.DAL.Repositories {
    public class RepoBase {

        public string ConnectionString;
        public RepoBase(IConfiguration config) {
            ConnectionString = config.GetConnectionString("Default") ?? "";
        }
    }
}
