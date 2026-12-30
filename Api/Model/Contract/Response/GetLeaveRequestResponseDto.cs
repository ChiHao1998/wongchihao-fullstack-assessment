namespace Api.Model.Contract.Response
{
    public record GetLeaveRequestResponseDto
    {
        public required int Id { get; set; }
        public required string Status { get; set; }
        public string? ManagerComment { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedOn { get; set; } = DateTime.UtcNow;
        public required string Type { get; set; }
        public required DateOnly StartDate { get; set; }
        public required DateOnly EndDate { get; set; }
        public required string Reason { get; set; }
    }
}
