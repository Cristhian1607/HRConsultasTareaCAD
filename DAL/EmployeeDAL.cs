using Microsoft.Data.SqlClient;
using HRPortal.Models;

namespace HRPortal.DAL
{
    public class EmployeeDAL
    {
        private readonly string _connectionString;

        public EmployeeDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AdventureWorks")
                ?? throw new InvalidOperationException("Connection string 'AdventureWorks' not found.");
        }

        
        /// Retorna la lista de empleados aplicando filtros combinados.
        public List<EmployeeViewModel> GetEmployees(
            string? name,
            int? departmentId,
            string? jobTitle,
            int? shiftId,
            bool onlyActive)
        {
            var employees = new List<EmployeeViewModel>();

            // Consulta base con Joins entre las tablas requeridas
            var sql = @"
                SELECT
                    e.BusinessEntityID,
                    p.FirstName + ' ' + ISNULL(p.MiddleName + ' ', '') + p.LastName AS FullName,
                    e.JobTitle,
                    d.Name AS Department,
                    s.Name AS Shift,
                    e.HireDate,
                    CASE WHEN edh.EndDate IS NULL THEN 1 ELSE 0 END AS IsActive
                FROM HumanResources.Employee e
                INNER JOIN Person.Person p
                    ON e.BusinessEntityID = p.BusinessEntityID
                INNER JOIN HumanResources.EmployeeDepartmentHistory edh
                    ON e.BusinessEntityID = edh.BusinessEntityID
                    AND edh.EndDate IS NULL   -- solo historial vigente
                INNER JOIN HumanResources.Department d
                    ON edh.DepartmentID = d.DepartmentID
                INNER JOIN HumanResources.Shift s
                    ON edh.ShiftID = s.ShiftID
                WHERE 1 = 1";

            // Filtros 
            if (!string.IsNullOrWhiteSpace(name))
                sql += " AND (p.FirstName + ' ' + p.LastName) LIKE @Name";

            if (departmentId.HasValue)
                sql += " AND d.DepartmentID = @DepartmentId";

            if (!string.IsNullOrWhiteSpace(jobTitle))
                sql += " AND e.JobTitle = @JobTitle";

            if (shiftId.HasValue)
                sql += " AND s.ShiftID = @ShiftId";

            if (onlyActive)
                sql += " AND edh.EndDate IS NULL";

            sql += " ORDER BY p.LastName, p.FirstName";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            // Parámetros SQL 
            if (!string.IsNullOrWhiteSpace(name))
                command.Parameters.AddWithValue("@Name", $"%{name.Trim()}%");

            if (departmentId.HasValue)
                command.Parameters.AddWithValue("@DepartmentId", departmentId.Value);

            if (!string.IsNullOrWhiteSpace(jobTitle))
                command.Parameters.AddWithValue("@JobTitle", jobTitle.Trim());

            if (shiftId.HasValue)
                command.Parameters.AddWithValue("@ShiftId", shiftId.Value);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                employees.Add(new EmployeeViewModel
                {
                    BusinessEntityID = reader.GetInt32(reader.GetOrdinal("BusinessEntityID")),
                    FullName         = reader.GetString(reader.GetOrdinal("FullName")),
                    JobTitle         = reader.GetString(reader.GetOrdinal("JobTitle")),
                    Department       = reader.GetString(reader.GetOrdinal("Department")),
                    Shift            = reader.GetString(reader.GetOrdinal("Shift")),
                    HireDate         = reader.GetDateTime(reader.GetOrdinal("HireDate")),
                    IsActive         = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1
                });
            }

            return employees;
        }

        /// Obtiene todos los departamentos para el dropdown de filtros.
     
        public List<DepartmentOption> GetDepartments()
        {
            var departments = new List<DepartmentOption>();

            const string sql = @"
                SELECT DepartmentID, Name
                FROM HumanResources.Department
                ORDER BY Name";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                departments.Add(new DepartmentOption
                {
                    DepartmentID = reader.GetInt16(reader.GetOrdinal("DepartmentID")),
                    Name         = reader.GetString(reader.GetOrdinal("Name"))
                });
            }

            return departments;
        }

        /// Obtiene todos los turnos para el dropdown de filtros.
        public List<ShiftOption> GetShifts()
        {
            var shifts = new List<ShiftOption>();

            const string sql = @"
                SELECT ShiftID, Name
                FROM HumanResources.Shift
                ORDER BY Name";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                shifts.Add(new ShiftOption
                {
                    ShiftID = reader.GetByte(reader.GetOrdinal("ShiftID")),
                    Name    = reader.GetString(reader.GetOrdinal("Name"))
                });
            }

            return shifts;
        }


        /// Obtiene los Job Titles distintos para el dropdown de filtros.

        public List<string> GetJobTitles()
        {
            var titles = new List<string>();

            const string sql = @"
                SELECT DISTINCT JobTitle
                FROM HumanResources.Employee
                ORDER BY JobTitle";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
                titles.Add(reader.GetString(0));

            return titles;
        }


        /// Conteo de empleados activos por departamento.

        public Dictionary<string, int> GetCountByDepartment()
        {
            var result = new Dictionary<string, int>();

            const string sql = @"
                SELECT d.Name AS Department, COUNT(*) AS Total
                FROM HumanResources.Employee e
                INNER JOIN HumanResources.EmployeeDepartmentHistory edh
                    ON e.BusinessEntityID = edh.BusinessEntityID
                    AND edh.EndDate IS NULL
                INNER JOIN HumanResources.Department d
                    ON edh.DepartmentID = d.DepartmentID
                GROUP BY d.Name
                ORDER BY d.Name";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
                result[reader.GetString(0)] = reader.GetInt32(1);

            return result;
        }
    }
}
