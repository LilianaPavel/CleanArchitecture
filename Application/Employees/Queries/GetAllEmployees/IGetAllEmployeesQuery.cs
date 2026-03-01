using System.Collections.Generic;
using Application.Employees.Dto;

namespace Application.Employees.Queries.GetAllEmployees
{
    public interface IGetAllEmployeesQuery
    {
        IEnumerable<EmployeeDto> Execute();
    }
}
