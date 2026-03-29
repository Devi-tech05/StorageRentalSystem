using Warehouse.DTO.Users;
using Warehouse.Repository.UnitOfWork;
using Warehouse.Service.Services.Abstracts;

namespace Warehouse.Service.Services.AuthorisationService
{
    public class AuthorisationService : IAuthorisationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthorisationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public UserDto? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                throw new ArgumentException("Username cannot be null or empty.", nameof(username));
            return _unitOfWork.UserRepository.Login(username, password);
        }
    }
}
