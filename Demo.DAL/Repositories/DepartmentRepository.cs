using Demo.DAL.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Repositories
{
    public class DepartmentRepository(ApplicationContext _context):IDepartmentRepository
    {

        //ApplicationContext context = new ApplicationContext();

        public Department? GetById(int id)
        {
            var department = _context.Departments.Find(id);
            return department;
        }

        //get all departmnet
        public IEnumerable<Department> GetAll(bool withtracking = false)
        {
            {

                if (withtracking) return _context.Departments.ToList();
                else return _context.Departments.AsNoTracking().ToList();
            }
        }

        //add department 

        public int add(Department department)  
        {
            _context.Departments.Add(department);
            return _context.SaveChanges();
        }
        //update department 

        public int update(Department department)
        {
            _context.Departments.Update(department);
            return _context.SaveChanges();
        }
        //delete department 

        public int remove(Department department)
        {
            _context.Departments.Remove(department);
            return _context.SaveChanges();
        }
    }
}
 