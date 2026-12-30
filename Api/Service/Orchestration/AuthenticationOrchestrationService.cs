using Api.Interface.Orchestration;
using Api.Interface.Processing;
using Api.Model.Contract.Request;
using Api.Model.Contract.Response;
using EmployeeLeaveRequestSystem.Api.Interface.Broker;
using EmployeeLeaveRequestSystem.Api.Model.Entity;
using EmployeeLeaveRequestSystem.Api.Model.Enum;

namespace Api.Service.Orchestration
{
    public class AuthenticationOrchestrationService(
        IEmployeeProcessingService iEmployeeProcessingService,
        IJwtBrokerService iJwtBrokerService
    ) : IAuthenticationOrchestrationService
    {
        public async Task<PostLoginResponseDto> OrchestrateRetrieveLoginAsync(PostLoginRequestDto postLoginRequestDto)
        {
            Employee employee = await iEmployeeProcessingService.ProcessRetrieveValidateEmployeeCredentialAsync(postLoginRequestDto.Email, postLoginRequestDto.Password);

            RoleEnum employeeRole = await iEmployeeProcessingService.ProcessRetrieveEmployeeRole(employee);

            string jwtToken = iJwtBrokerService.GenerateToken(employee.Id, employeeRole);

            return new PostLoginResponseDto
            {
                Token = jwtToken,
                Role = employeeRole.ToString()
            };
        }
    }
}
