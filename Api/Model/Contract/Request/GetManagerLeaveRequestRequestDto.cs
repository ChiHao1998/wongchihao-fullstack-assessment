using System.Text.Json.Serialization;
using EmployeeLeaveRequestSystem.Api.Model.Enum;
using Swashbuckle.AspNetCore.Annotations;

namespace Api.Model.Contract.Request
{
    public class GetManagerLeaveRequestRequestDto
    {
        [SwaggerIgnore]
        [JsonIgnore]
        public int ManagerId { get; set; }

        public LeaveRequestStatusEnum? Status { get; set; }
    }
}
