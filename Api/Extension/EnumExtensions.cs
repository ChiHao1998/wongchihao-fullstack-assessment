using Api.Model.Contract;

namespace EmployeeLeaveRequestSystem.Api.Extension
{
    public static class EnumExtensions
    {
        public static IReadOnlyList<string> GetOptionList<T>() where T : struct, Enum
        {
            return Enum.GetValues<T>()
                .Select(value => $"{value} - {(int)(object)value}")
                .ToList()
                .AsReadOnly();
        }

        public static List<EnumDropDown> ToEnumDropDownList<T>() where T : struct, Enum
        {
            return Enum.GetValues<T>()
                .Cast<T>()
                .Select(value => new EnumDropDown
                {
                    Name = value.ToString(),
                    Value = (int)(object)value
                })
                .ToList();
        }
    }
}
