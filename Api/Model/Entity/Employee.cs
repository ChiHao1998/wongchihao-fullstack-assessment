using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using Api.Error;

namespace EmployeeLeaveRequestSystem.Api.Model.Entity;

public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [StringLength(254)]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    [StringLength(255)]
    public required string PasswordHash { get; set; }

    public int? ManagerId { get; set; }

    [ForeignKey("ManagerId")]
    public Employee? Manager { get; set; }
}

public class EmployeeFilter
{
    public int? ManagerId { get; set; }
}

public static class EmployeeValidation
{
    public static Employee ValidateEmployeeIsFound(this Employee? employee, string errorMessage = "Employee not found", bool isInternalError = false)
    {
        if (employee != null) return employee;

        if (isInternalError) throw new Exception(errorMessage);

        throw new ServiceException(errorMessage, HttpStatusCode.NotFound);
    }

    public static Employee ValidateEmployeeManagerIdMatch(this Employee employee, int managerId, string errorMessage = "Manager for employee not match", bool isInternalError = false)
    {
        if (employee.ManagerId == managerId) return employee;

        if (isInternalError) throw new Exception(errorMessage);

        throw new ServiceException(errorMessage, HttpStatusCode.BadRequest);
    }
}
