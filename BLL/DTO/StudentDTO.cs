using System;
using System.Collections.Generic;
using System.Text;


namespace BLL.DTO
{
    public class StudentDTO
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";

        public double Grade { get; set; }

        public int ClassId { get; set; }

        public string ClassName { get; set; } = "";
    }
}

