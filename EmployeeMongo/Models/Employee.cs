
using System.Text.Json.Serialization;

namespace EmployeeMongo.Models
{
    public class Employee : IEmployee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }


        [JsonIgnore]
        public Projectmdo? Projectmdo { get; set; }


    }
}
