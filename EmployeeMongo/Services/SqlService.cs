using EmployeeMongo.Interfaces;
using EmployeeMongo.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeMongo.Services
{
    public class SqlService : ISqlService
    {
        private readonly IConfiguration _config;

        public SqlService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<bool> AddEmployeeAsync(Employee employee)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using var command = new SqlCommand("AddEmployee", connection)

            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Id", employee.Id);
            command.Parameters.AddWithValue("@Name", employee.Name);
            command.Parameters.AddWithValue("@Department", employee.Department);
            command.Parameters.AddWithValue("@Salary", employee.Salary);

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) == 1;
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using var command = new SqlCommand("UpdateEmployee", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Id", employee.Id);
            command.Parameters.AddWithValue("@Name", employee.Name);
            command.Parameters.AddWithValue("@Department", employee.Department);
            command.Parameters.AddWithValue("@Salary", employee.Salary);

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) == 1;
        }

        public async Task<bool> ReplaceEmployeeAsync(Employee employee)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using var command = new SqlCommand("ReplaceEmployee", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Id", employee.Id);
            command.Parameters.AddWithValue("@Name", employee.Name);
            command.Parameters.AddWithValue("@Department", employee.Department);
            command.Parameters.AddWithValue("@Salary", employee.Salary);

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) == 1;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using var command = new SqlCommand("DeleteEmployee", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Id", id);
            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) == 1;
        }

        public async Task<Projectmdo?> GetProjectByEmployeeIdAsync(int employeeId)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using var command = new SqlCommand("SELECT ProjectId, ProjectName, EmployeeId FROM ProjectDetail WHERE EmployeeId = @EmployeeId", connection);
            command.Parameters.AddWithValue("@EmployeeId", employeeId);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Projectmdo
                {
                    ProjectId = reader.GetInt32(0),
                    ProjectName = reader.GetString(1),
                    EmployeeId = reader.GetInt32(2)
                };
            }

            return null;
        }
    }
}
