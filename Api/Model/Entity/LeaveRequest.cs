using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Net;
using System.Reflection.Metadata.Ecma335;
using Api.Error;
using EmployeeLeaveRequestSystem.Api.Model.Enum;

namespace EmployeeLeaveRequestSystem.Api.Model.Entity
{
    public class LeaveRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public required DateOnly StartDate { get; set; }

        [Required]
        public required DateOnly EndDate { get; set; }

        [Required]
        [StringLength(500)]
        [MinLength(10)]
        public required string Reason { get; set; }

        [Required]
        public LeaveRequestTypeEnum Type { get; set; }

        [Required]
        public LeaveRequestStatusEnum Status { get; set; }

        [StringLength(500)]
        public string? ManagerComment { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedOn { get; set; } = DateTime.UtcNow;

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public LeaveRequest Cancel()
        {
            Status = LeaveRequestStatusEnum.Cancelled;
            UpdatedOn = DateTime.UtcNow;
            return this;
        }

        public LeaveRequest Approve()
        {
            Status = LeaveRequestStatusEnum.Approved;
            UpdatedOn = DateTime.UtcNow;
            return this;
        }

        public LeaveRequest Reject(string comment)
        {
            Status = LeaveRequestStatusEnum.Rejected;
            ManagerComment = comment;
            UpdatedOn = DateTime.UtcNow;
            return this;
        }


        public Employee RetrieveEmployee() => Employee ?? throw new Exception($"Employee for leave request not found. Consider Include() this access is required.");
    }

    public class LeaveRequestFilter
    {
        public int? EmployeeId { get; set; }
        public LeaveRequestStatusEnum? Status { get; set; }
    }

    public static class LeaveRequestValidation
    {
        public static LeaveRequest ValidateLeaveRequestIsFound(this LeaveRequest? leaveRequest, string errorMessage = "Leave request not found", bool isInternalError = false)
        {
            if (leaveRequest != null) return leaveRequest;

            if (isInternalError) throw new Exception(errorMessage);

            throw new ServiceException(errorMessage, HttpStatusCode.NotFound);
        }

        public static LeaveRequest ValidateLeaveRequestStatusIsPending(this LeaveRequest leaveRequest, string errorMessage = "Leave request is not in pending status", bool isInternalError = false)
        {
            if (leaveRequest.Status == LeaveRequestStatusEnum.Pending) return leaveRequest;

            if (isInternalError) throw new Exception(errorMessage);

            throw new ServiceException(errorMessage, HttpStatusCode.BadRequest);
        }

        public static LeaveRequest ValidateLeaveRequestEmployeeIdMatch(this LeaveRequest leaveRequest, int employeeId, string errorMessage = "Leave request owner not match", bool isInternalError = false)
        {
            if (leaveRequest.EmployeeId == employeeId) return leaveRequest;

            if (isInternalError) throw new Exception(errorMessage);

            throw new ServiceException(errorMessage, HttpStatusCode.BadRequest);
        }
    }
}
