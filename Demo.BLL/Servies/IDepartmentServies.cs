using Demo.BLL.DTOs;

namespace Demo.BLL.Servies
{
    public interface IDepartmentServies
    {
        int AddDepartment(AddDepartmentDto departmentDto);
        bool DeleteDepartment(int id);
        IEnumerable<CreateDepartmentDto> GetAllDepartment();
        DepartmentDetailsDto? GetById(int id);
        int UpdateDepartment(UpdateDepartmentDto departmentDto);
    }
}