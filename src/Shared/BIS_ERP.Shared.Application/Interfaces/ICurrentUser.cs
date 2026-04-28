using System;
using System.Collections.Generic;

namespace BIS_ERP.Shared.Application.Interfaces;

public interface ICurrentUser
{
    Guid? Id { get; }
    string? Email { get; }
    IEnumerable<string> Roles { get; }
    Guid? BranchId { get; }
    bool IsAuthenticated { get; }
}
