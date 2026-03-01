using System;

namespace InternManagementSystem.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? ManagerId { get; set; }
        public string ManagerName { get; set; }
        public int InternCount { get; set; }
        public int StaffCount { get; set; }
        public DateTime CreatedAt { get; set; }

        public override string ToString() => Name;
    }
}
