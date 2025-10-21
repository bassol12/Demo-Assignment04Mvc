using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.DTOs
{
    public class UpdateDepartmentDto
    {
        public int Id { get; set; }
        public string name { get; set; }
        public string description { get; set; }

        public string? code { get; set; }
        public DateOnly DateOfCreation { get; set; }

    }
}
