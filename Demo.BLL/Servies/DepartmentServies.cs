using Demo.BLL.DTOs;
using Demo.BLL.factories;
using Demo.DAL;
using Demo.DAL.Data.Context;
using Demo.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Servies
{
    public class DepartmentServies(IDepartmentRepository _repository) : IDepartmentServies
    {
        public IEnumerable<CreateDepartmentDto> GetAllDepartment()
        {
            var depts = _repository.GetAll();
            var departmentToReturn = depts.Select(d => d.todepartmentDto());

            return departmentToReturn;

        }


        public DepartmentDetailsDto? GetById(int id)
        {
            var dept = _repository.GetById(id);

            if (dept is null) return null;

            //else return new DepartmentDetailsDto(dept); //constractor mapper
            else return dept.ToDepartmentDetailsDto(); //extintaion method mapper

            //{
            //    var deptToReturn = new DepartmentDetailsDto()
            //    {
            //        Id = dept.Id,
            //        Code = dept.code,
            //        Name = dept.Name,
            //        CreatedBy = dept.CreatedBy,
            //        LastModifiedBy = dept.LastModifiedBy,
            //        IsDeleted = dept.IsDeleted,
            //        DateOfCreation = DateOnly.FromDateTime(dept.CreatedOn),
            //        LastModifiedOn = DateOnly.FromDateTime(dept.LastModifiedOn),
            //    };
            //    return deptToReturn;

            //}

        }
        public int AddDepartment(AddDepartmentDto departmentDto)
        {
            var entity = departmentDto.ToEntity();
            return _repository.add(entity);
        }

        public int UpdateDepartment(UpdateDepartmentDto departmentDto)
        {
            var entity = departmentDto.ToEntity();
            return _repository.update(entity);
        }

        public bool DeleteDepartment(int id)
        {
            var department = _repository.GetById(id);
            if (department is null) return false;
            else
            {
                var res = _repository.remove(department);
                if (res > 0) return true;
                else return false;
            }
        }
    }
}
