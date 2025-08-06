using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EmployeeMongo.Models
{
    public class EmployeeProject
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public int EmployeeId { get; set; }
        public string Name { get; set; } = "";
        public string Department { get; set; } = "";
        public decimal Salary { get; set; }

        public Projectmdo? Projectmdo { get; set; } 
    }
}
