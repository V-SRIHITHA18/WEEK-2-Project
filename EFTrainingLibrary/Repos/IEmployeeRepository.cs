using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFTrainingLibrary.Models;

namespace EFTrainingLibrary.Repos
{
    public interface IEmployeeRepository
    {
        Task NewEmployeeAsync(Employee employee);
        Task<Employee >GetEmployeeAsync(int eid);
        Task<List<Employee>> GetAllEmployeesAsync();
        Task UpdateEmployeeAsync(int eid,Employee employee);
        Task DeleteEmployeeAsync(int eid);
       
    }
}
