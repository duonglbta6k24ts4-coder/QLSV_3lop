using System;
using System.Collections.Generic;
using System.Text;


namespace DAL.Entities
{
    public class Class
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        // Một lớp có nhiều sinh viên
        public List<Student> Students { get; set; }
            = new List<Student>();
    }
}
