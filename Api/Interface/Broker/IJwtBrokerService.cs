namespace EmployeeLeaveRequestSystem.Api.Interface.Broker;

using EmployeeLeaveRequestSystem.Api.Model.Enum;
using global::Api.Model.Contract;

public interface IJwtBrokerService
{
    public string GenerateToken(int employeeId, RoleEnum role);
    public TokenPayload GetPayloadFromHttpContext();
}
