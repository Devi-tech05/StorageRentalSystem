using Microsoft.Data.SqlClient;
using System.ComponentModel.Design;
using Warehouse.App.Configuration;
using Warehouse.App.Forms;
using Warehouse.DTO.Users;
using Warehouse.Service;
using Warehouse.Service.Factory;

namespace Warehouse.App
{
    internal static class Program
    {
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var connection = new SqlConnection(ConfigurationManager.ConnectionString);
            connection.Open();

            var services = new AppServices(connection);

            UserDto? loggedInUser = null;

            DialogResult result;
            using (var loginForm = new LoginForm(services))
            {
                result = loginForm.ShowDialog();
                loggedInUser = loginForm.LoggedInUser;
            }

            if (result == DialogResult.OK)
            {
                Application.Run(new CustomerManagementForm(loggedInUser!, services));
            }
        }
    }
}