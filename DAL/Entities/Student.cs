using System;
using System.Collections.Generic;
using System.Text;


namespace DAL.Entities
{
    public class Student
    {
        public int Id { get; set; }

        public required string FullName { get; set; }

        public double Grade { get; set; }

        // Foreign Key
        public int ClassId { get; set; }

        // Navigation Property
        public Class Class { get; set; } = null!;
    }
}

