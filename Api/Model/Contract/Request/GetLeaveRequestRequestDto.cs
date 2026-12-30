using System.Text.Json.Serialization;
using EmployeeLeaveRequestSystem.Api.Model.Enum;
using Swashbuckle.AspNetCore.Annotations;

namespace Api.Model.Contract.Request
{
    public class GetLeaveRequestRequestDto
    {
        [SwaggerIgnore]
        [JsonIgnore]
        public int EmployeeId { get; set; }

        public LeaveRequestStatusEnum? Status { get; set; }
    }
}
