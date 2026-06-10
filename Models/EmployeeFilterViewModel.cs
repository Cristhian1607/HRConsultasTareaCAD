namespace HRPortal.Models
{
    public class EmployeeFilterViewModel
    {
        public string? Name { get; set; }
        public int? DepartmentId { get; set; }
        public string? JobTitle { get; set; }
        public int? ShiftId { get; set; }
        public bool OnlyActive { get; set; } = true;
        public string? SortBy { get; set; } // "name" | "department"

        // Datos para los dropdowns
        public List<DepartmentOption> Departments { get; set; } = new();
        public List<ShiftOption> Shifts { get; set; } = new();
        public List<string> JobTitles { get; set; } = new();

        // Resultados
        public List<EmployeeViewModel> Employees { get; set; } = new();

        // Conteo por departamento
        public Dictionary<string, int> CountByDepartment { get; set; } = new();
    }

    public class DepartmentOption
    {
        public int DepartmentID { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ShiftOption
    {
        public int ShiftID { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
