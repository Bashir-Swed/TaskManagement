using Microsoft.Data.SqlClient;
using TaskManagementProject.Helpers;
using TaskManagementProject.Views;
using TaskManagementProject.Views.User;

public class Program {
    private static void Main(string[] args) {
        new RegistrationView().Show();
    }
}