using Demo.DAL.Data.Context;

namespace Demo.DAL.Repositories
{
    public interface IDepartmentRepository
    {
        int add(Department department);
        IEnumerable<Department> GetAll(bool withtracking = false);
        Department? GetById(int id);
        int remove(Department department);
        int update(Department department);
    }
}