namespace Api.Model.Contract
{
    public class TokenPayload
    {
        public int EmployeeId { get; set; }
        public required string Role { get; set; }
    }
}
