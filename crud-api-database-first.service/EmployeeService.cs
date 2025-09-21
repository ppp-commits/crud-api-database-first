using crud_api_database_first.repository;
using crud_api_database_first.repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crud_api_database_first.service
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public IEnumerable<Employee> GetAll() => _employeeRepository.GetAll();

        public Employee GetById(int id) => _employeeRepository.GetById(id);

        public void Create(Employee employee) => _employeeRepository.Add(employee);

        public void Update(Employee employee) => _employeeRepository.Update(employee);

        public void Delete(int id) => _employeeRepository.Delete(id);
    }

}
