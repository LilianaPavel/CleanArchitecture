using System.Collections.Generic;
using System.Linq;
using Application.Employees.Dto;
using Application.Interfaces.Repositories;

namespace Application.Employees.Queries.GetAllEmployees
{
    public class GetAllEmployeesQuery : IGetAllEmployeesQuery
    {
        private readonly IEmployeeRepository _employeeRepository;

        public GetAllEmployeesQuery(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public IEnumerable<EmployeeDto> Execute()
        {
            return _employeeRepository.GetAll().Select(e => new EmployeeDto { Id = e.Id, Name = e.Name });
        }
    }
}
