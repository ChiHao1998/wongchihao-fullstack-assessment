using EmployeeLeaveRequestSystem.Api.Interface.Broker;
using EmployeeLeaveRequestSystem.Api.Interface;

namespace EmployeeLeaveRequestSystem.Api.Service.Broker.PasswordHasherBroker
{
    public class PasswordHasherBrokerService : IPasswordHasherBrokerService
    {
        public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

        public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
