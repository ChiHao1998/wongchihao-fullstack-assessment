using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using EmployeeLeaveRequestSystem.Api.Model.Enum;
using Swashbuckle.AspNetCore.Annotations;

namespace Api.Model.Contract.Request
{
    public class PostLeaveRequestRequestDto
    {
        [SwaggerIgnore]
        [JsonIgnore]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateOnly StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateOnly EndDate { get; set; }

        [Required(ErrorMessage = "Reason is required")]
        [MinLength(10, ErrorMessage = "Reason must be at least 10 characters")]
        public string Reason { get; set; } = string.Empty;

        [Required(ErrorMessage = "Type is required")]
        public LeaveRequestTypeEnum Type { get; set; }
    }
}
