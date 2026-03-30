using Microsoft.Data.SqlClient;
using Warehouse.App.Forms;
using Warehouse.DTO.Users;
using Warehouse.Repository.UnitOfWork;
using Warehouse.Service.Services;
using Warehouse.Service.Services.AuthorisationService;
using Warehouse.Test.Configuration;
using WarehouseCRM;

namespace Warehouse.App
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var connection = new SqlConnection(ConfigurationManager.ConnectionString);
            connection.Open();

            using var unitOfWork = new UnitOfWork(connection);
            var authorisationService = new AuthorisationService(unitOfWork);

            UserDto? loggedInUser = null;

            DialogResult result;
            using (var loginForm = new LoginForm(authorisationService))
            {
                result = loginForm.ShowDialog();
                loggedInUser = loginForm.LoggedInUser;
            }

            if (result == DialogResult.OK)
            {
                Application.Run(new CustomerManagementForm(loggedInUser!, unitOfWork));
            }
        }
    }
}