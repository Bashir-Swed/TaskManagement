using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.API.ApiServices.User.DTOs;

namespace TaskManagementProject.API.ApiServices.User {
    public class UserApiService : ApiServiceBase {

        public class Endpoints {
            public static string Route = $"{BaseURL}/api/v1/users";
            public static string AddNewUser = $"{Route}";

            public static string ChangePassword = $"{Route}/change-password";
            public static string DoesUserExistByID(int userID) => $"{Route}/exists/{userID}";
            public static string DoesUserExistByUsernameAndPassword(string username, string password) => $"{Route}/exists/{username}/{password}";
            public static string GetUserByID(int userID) => $"{Route}/{userID}";
            public static string GetUserByUsernameAndPassword(string username, string password) => $"{Route}/{username}/{password}";
        }

        public int? AddNewUser(NewUserDTO newUser) {
            return Post<int?> (Endpoints.AddNewUser, newUser);
        }

        public bool ChangePassword (ChangePasswordDTO user) {
            return Put<bool>(Endpoints.ChangePassword, user);
        }

        public bool DoesUserExistByID (int userID) {
            return Get<bool> (Endpoints.DoesUserExistByID(userID));
        }

        public bool DoesUserExistByUsernameAndPassword(string username, string password) {
            return Get<bool>(Endpoints.DoesUserExistByUsernameAndPassword(username, password));
        }

        public UserDTO? GetUserByID(int userID) {
            return Get<UserDTO?> (Endpoints.GetUserByID(userID));
        }

        public UserDTO? GetUserByUsernameAndPassword(string username, string password) {
            return Get<UserDTO?>(Endpoints.GetUserByUsernameAndPassword(username,password));
        }
    }
}
