using BIS_ERP.Shared.Domain;
using System;

namespace BIS_ERP.Modules.HR.Domain;

public class Employee : AuditableEntity<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime HireDate { get; set; }
    
    public Guid DepartmentId { get; set; }
    public Guid JobTitleId { get; set; }
    
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class Department : Entity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class JobTitle : Entity<Guid>
{
    public string Title { get; set; } = string.Empty;
}
