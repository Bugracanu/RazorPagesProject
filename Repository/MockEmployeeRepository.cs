using RazorPagesProject.Models;

namespace RazorPagesProject.Repository;

public class MockEmployeeRepository : IEmployeeRepository
{
    private List<Employee> _employeeList;
    public MockEmployeeRepository()
    {
        _employeeList = new List<Employee>()
        {
            new Employee() { Id = 1, Name = "Hakan", Email = "hakan@gmail.com", Photo = "1.jpg", Department = "Müdür" },
            new Employee() { Id = 2, Name = "Ebrar", Email = "Ebrar@gmail.com", Photo = "2.jpg", Department = "Muhasebe" },
            new Employee() { Id = 3, Name = "Kübra", Email = "Kübraz@gmail.com", Photo = "3.jpg", Department = "Çalışan" },
            new Employee() { Id = 4, Name = "Sercan", Email = "Sercan@gmail.com", Photo = "4.jpg", Department = "Temizlik" },
        };
    }
    public IEnumerable<Employee> GetAll()
    {
        return _employeeList;
    }

    public Employee GetById(int id)
    {
        return _employeeList.FirstOrDefault(i => i.Id == id);
    }

    public Employee Update(Employee entity)
    {
        Employee employee = _employeeList.FirstOrDefault(i => i.Id == entity.Id);

        if (employee != null)
        {
            employee.Name = entity.Name;
            employee.Email = entity.Email;
            employee.Photo = entity.Photo;
            employee.Department = entity.Department;
        }
        return employee;
    }
}