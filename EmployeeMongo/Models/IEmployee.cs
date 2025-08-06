namespace EmployeeMongo.Models
{
    public interface IEmployee
    {

        int Id { get; set; }
        string Name { get; set; }
        string Department { get; set; }
        decimal Salary { get; set; }
    }
}
