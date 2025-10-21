using Demo.BLL.DTOs;
using Demo.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.factories
{
    static class DepartmentFactory
    {
        public static CreateDepartmentDto todepartmentDto(this Department department)
        {
            return new CreateDepartmentDto
            {
                deptId = department.Id,
                Name = department.Name,
                Description = department.Description,
                Code = department.code,
                DateOfCreation = DateOnly.FromDateTime(department.CreatedOn)
            };
        }

        public static DepartmentDetailsDto ToDepartmentDetailsDto(this Department dept)
        {
            return new DepartmentDetailsDto()
            {
                Id = dept.Id,
                Code = dept .code,
                Name = dept.Name,
                CreatedBy = dept.CreatedBy,
                LastModifiedBy = dept.LastModifiedBy,
                IsDeleted = dept.IsDeleted,
                DateOfCreation = DateOnly.FromDateTime(dept.CreatedOn),
                LastModifiedOn = DateOnly.FromDateTime(dept.LastModifiedOn),
            };
        }


        public static Department ToEntity(this AddDepartmentDto dto)
        {
            return new Department()
            {
                Name=dto.name,
                Description=dto.description,
                code=dto.code,
                CreatedOn=dto.DateOfCreation.ToDateTime(new TimeOnly())
            };
          
        }

        public static Department ToEntity(this UpdateDepartmentDto dto)
        {
            return new Department()
            {
                Id=dto.Id,
                Name = dto.name,
                Description = dto.description,
                code = dto.code,
                CreatedOn = dto.DateOfCreation.ToDateTime(new TimeOnly())
            };

        }
    }
}
