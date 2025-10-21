using Demo.BLL.DTOs;
using Demo.BLL.Servies;
using Demo.PL.Controllers;
using Demo.PL.ViewModels.DepartmentViewModel;
using Microsoft.AspNetCore.Mvc;
namespace PL.Controllers

{
    public class DepartmentController(IDepartmentServies _departmentServies,
                                      ILogger<HomeController> logger, IWebHostEnvironment environment) : Controller
    {
        private readonly ILogger<HomeController> _logger = logger;
        private readonly IWebHostEnvironment _environment = environment;

        [HttpGet]
        public IActionResult Index()
        {
            var department = _departmentServies.GetAllDepartment();
            return View(department);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();

        }


        [HttpPost]
        public IActionResult Create(AddDepartmentDto departmentDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int res = _departmentServies.AddDepartment(departmentDto);
                    if (res > 0) return RedirectToAction(nameof(Index));
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Department Can't Be Added");
                        return View(departmentDto);
                    }
                }
                catch (Exception ex)
                {

                    if (_environment.IsDevelopment())

                    {
                        ModelState.AddModelError(string.Empty, ex.Message);

                        return View(departmentDto);
                    }

                    else
                    {
                        //_logger.LogError(ex.Message);
                        return View(departmentDto);


                    }

                }
            }
            else return View(departmentDto);
        }


        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var department = _departmentServies.GetById(id.Value);
            if (department == null) return NotFound();
            return View(department);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var department = _departmentServies.GetById(id.Value);
            if (department == null) return NotFound();



            var deptviewmodel = new DepartmentEditViewModel()
            {
                name = department.Name,
                code = department.Code,
                description = department.Description,
                DateOfCreation = department.DateOfCreation,
            };
            return View(deptviewmodel);
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int id, DepartmentEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);

            try
            {
                var updateDeptDto = new UpdateDepartmentDto()
                {
                    Id = id,
                    code = viewModel.code,
                    name = viewModel.name,
                    description = viewModel.description,
                    DateOfCreation = viewModel.DateOfCreation
                };

                var res = _departmentServies.UpdateDepartment(updateDeptDto);
                if (res > 0) return RedirectToAction(nameof(Index));

                return View(viewModel);
            }
            catch (Exception ex)
            {

                if (_environment.IsDevelopment())

                {
                    ModelState.AddModelError(string.Empty, ex.Message);

                    return View(viewModel);
                }

                else
                {
                    //_logger.LogError(ex.Message);
                    return View(viewModel);
                }
            }
        }

        //[HttpGet]

        //public IActionResult Delete(int? id)
        //{
        //    if (!id.HasValue) return BadRequest();
        //    var dept = _departmentServies.GetById(id.Value);
        //    if (dept == null) return NotFound();
        //    return View(dept);

        //}
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (id == 0) return BadRequest();

            try
            {
                bool isDeleted = _departmentServies.DeleteDepartment(id);

                if (isDeleted) return RedirectToAction(nameof(Index));

                else ModelState.AddModelError(string.Empty, "Department Can't Be Deleted");

                return RedirectToAction(nameof(Delete), new { id });
            }
            catch (Exception ex)
            {
                if (_environment.IsDevelopment())

                {
                    ModelState.AddModelError(string.Empty, ex.Message);

                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    //_logger.LogError(ex.Message);
                    return View("ErrorView", ex);
                }
            }
        }
    }
}
