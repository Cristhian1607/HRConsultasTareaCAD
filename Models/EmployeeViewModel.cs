namespace HRPortal.Models
{
    public class EmployeeViewModel
    {
        public int BusinessEntityID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Shift { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }

        // Antigüedad
        public int YearsOfService =>
            (int)((DateTime.Today - HireDate).TotalDays / 365.25);
    }
}
