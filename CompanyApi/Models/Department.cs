using System;
using System.Collections.Generic;

namespace CompanyApi.Models
{
    public class Department : BaseEntity
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public ICollection<Employee> Employees { get; set; }
    }
}
