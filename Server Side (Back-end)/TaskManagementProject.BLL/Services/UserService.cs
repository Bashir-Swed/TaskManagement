using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementProject.DAL;
using TaskManagementProject.DAL.DTOs.User;
using TaskManagementProject.DAL.Repositories;

namespace TaskManagementProject.BLL.Services
{
    public class UserService {
        private readonly UserRepo _userRepo;

        public UserService(UserRepo userRepo) {
            _userRepo = userRepo; 
        }

        public int? AddNewUser(NewUserDTO newUser) {
            if(string.IsNullOrEmpty(newUser.Username)) throw new CustomValidationException($"The username of user is required");
            if(string.IsNullOrEmpty(newUser.Password)) throw new CustomValidationException($"The password of user is required");
            if (_userRepo.DoesUserExistByUsername(newUser.Username)) throw new CustomValidationException($"The user with username = {newUser.Username} is already exists");

            return _userRepo.AddNewUser(newUser);
        }

        public bool ChangePassword(ChangePasswordDTO user) {
            if (!_userRepo.DoesUserExistByID(user.UserID)) throw new CustomValidationException($"The user with id = {user.UserID} was not found");

            return _userRepo.ChangePassword(user);  
        }

        public bool DoesUserExistByID(int userID) {
            return _userRepo.DoesUserExistByID(userID);
        }

        public bool DoesUserExistByUsernameAndPassword(string username, string password) {
            return _userRepo.DoesUserExistByUsernameAndPassword(username, password);
        }

        public UserDTO? GetUserByID(int userID) {
            if (!_userRepo.DoesUserExistByID(userID)) throw new CustomValidationException($"The user with id = {userID} was not found");

            return _userRepo.GetUserByID(userID);
        }

        public UserDTO? GetUserByUsernameAndPassword(string username, string password) {
            if (!_userRepo.DoesUserExistByUsernameAndPassword(username,password)) throw new CustomValidationException($"The user with username = {username} and password = {password} was not found");

            return _userRepo.GetUserByUsernameAndPassword(username, password);
        }

    }
}
