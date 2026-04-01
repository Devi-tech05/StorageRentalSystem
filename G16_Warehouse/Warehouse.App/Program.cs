using Microsoft.Data.SqlClient;
using Warehouse.App.Forms;
using Warehouse.DTO.Users;
using Warehouse.Repository.UnitOfWork;
using Warehouse.Service.Services.Authorization;
using Warehouse.Service.Services.Factory;
using Warehouse.Test.Configuration;

namespace Warehouse.App
{
    internal static class Program
    {
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var connection = new SqlConnection(ConfigurationManager.ConnectionString);
            connection.Open();

            using var unitOfWork = new UnitOfWork(connection);
            var serviceFactory = new ServiceFactory(unitOfWork);

            UserDto? loggedInUser = null;

            DialogResult result;
            using (var loginForm = new LoginForm(serviceFactory))
            {
                result = loginForm.ShowDialog();
                loggedInUser = loginForm.LoggedInUser;
            }

            if (result == DialogResult.OK)
            {
                Application.Run(new CustomerManagementForm(loggedInUser!, unitOfWork, serviceFactory));
            }
        }
    }
}