namespace EmployeeLeaveRequestSystem.Api.Interface.Broker;

public interface IPasswordHasherBrokerService
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
