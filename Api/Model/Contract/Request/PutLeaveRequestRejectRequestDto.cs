using System.ComponentModel.DataAnnotations;

namespace Api.Model.Contract.Request
{
    public class PutLeaveRequestRejectRequestDto
    {
        [Required]
        [StringLength(500, ErrorMessage = "Comment must not more than 500 characters")]
        public required string Comment { get; set; }
    }
}
