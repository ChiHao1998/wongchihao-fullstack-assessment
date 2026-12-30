namespace Api.Model.Contract
{
    public record EnumDropDown
    {
        public required string Name { get; set; }
        public required int Value { get; set; }
    }
}
