using Ado_12.Models;

namespace Ado_12.Repositories
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetAll();
        Employee GetById(int id);
        void Add(Employee employee);
        void Update(Employee employee);

        void Delete(int id);

    }
}
