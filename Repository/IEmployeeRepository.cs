using Student_Registration.Models;

namespace Student_Registration.Repository
{
    public interface IEmployeeRepository
    {
        public Task<IEnumerable<Employee>> GetAllEmployees();

        public Task<Employee> GetEmployeeById(int employeeId);
        public Task<Employee> AddEmployee(Employee employee);
        public Task<Employee> UpdateEmployee(Employee employee);
        public Task<Employee> DeleteEmployee(int employeeId);
        public Task<IEnumerable<Employee>> Search(string name, string gender);
    }
}
