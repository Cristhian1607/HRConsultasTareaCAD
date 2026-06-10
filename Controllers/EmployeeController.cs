using Microsoft.AspNetCore.Mvc;
using HRPortal.DAL;
using HRPortal.Models;

namespace HRPortal.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeDAL _dal;

        public EmployeeController(IConfiguration configuration)
        {
            _dal = new EmployeeDAL(configuration);
        }

        // GET
        public IActionResult Index(
            string? name,
            int? departmentId,
            string? jobTitle,
            int? shiftId,
            bool onlyActive = true,
            string? sortBy = "name")
        {
            var model = new EmployeeFilterViewModel
            {
                Name         = name,
                DepartmentId = departmentId,
                JobTitle     = jobTitle,
                ShiftId      = shiftId,
                OnlyActive   = onlyActive,
                SortBy       = sortBy,

                // Poblar dropdowns
                Departments  = _dal.GetDepartments(),
                Shifts       = _dal.GetShifts(),
                JobTitles    = _dal.GetJobTitles(),

                //Conteo por departamento
                CountByDepartment = _dal.GetCountByDepartment()
            };

            // Obtener empleados con filtros combinados
            var employees = _dal.GetEmployees(name, departmentId, jobTitle, shiftId, onlyActive);

            // Ordenamiento en memoria
            model.Employees = sortBy switch
            {
                "department" => employees.OrderBy(e => e.Department).ThenBy(e => e.FullName).ToList(),
                _            => employees.OrderBy(e => e.FullName).ToList()
            };

            return View(model);
        }
    }
}
