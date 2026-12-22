using System;
using System.Collections.Generic;
using System.Text;

using BLL.DTO;
using DAL.Data;
using DAL.Entities;

namespace BLL.Services
{
    public class StudentService
    {
        // 1. Lấy toàn bộ sinh viên
        public List<StudentDTO> GetAll()
        {
            using var db = new AppDbContext();

            return db.Students
                .Select(s => new StudentDTO
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Grade = s.Grade,
                    ClassId = s.ClassId,
                    ClassName = s.Class.Name
                })
                .ToList();
        }

        // 2. Lọc sinh viên theo lớp
        public List<StudentDTO> GetByClass(int classId)
        {
            using var db = new AppDbContext();

            return db.Students
                .Where(s => s.ClassId == classId)
                .Select(s => new StudentDTO
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Grade = s.Grade,
                    ClassId = s.ClassId,
                    ClassName = s.Class.Name
                })
                .ToList();
        }

        // 3. Thêm sinh viên
        public void Add(StudentDTO student)
        {
            if (string.IsNullOrWhiteSpace(student.FullName))
                throw new Exception("Họ tên không được để trống!");

            if (student.Grade < 0 || student.Grade > 10)
                throw new Exception("Điểm phải từ 0 đến 10!");

            using var db = new AppDbContext();

            bool classExists = db.Classes.Any(
                c => c.Id == student.ClassId);

            if (!classExists)
                throw new Exception("Lớp không tồn tại!");

            Student sv = new Student
            {
                FullName = student.FullName,
                Grade = student.Grade,
                ClassId = student.ClassId
            };

            db.Students.Add(sv);
            db.SaveChanges();
        }

        // 4. Sửa sinh viên
        public void Update(StudentDTO student)
        {
            using var db = new AppDbContext();

            var sv = db.Students.Find(student.Id);

            if (sv == null)
                throw new Exception("Không tìm thấy sinh viên!");

            if (string.IsNullOrWhiteSpace(student.FullName))
                throw new Exception("Họ tên không được để trống!");

            if (student.Grade < 0 || student.Grade > 10)
                throw new Exception("Điểm phải từ 0 đến 10!");

            bool classExists = db.Classes.Any(
                c => c.Id == student.ClassId);

            if (!classExists)
                throw new Exception("Lớp không tồn tại!");

            sv.FullName = student.FullName;
            sv.Grade = student.Grade;
            sv.ClassId = student.ClassId;

            db.SaveChanges();
        }

        // 5. Xóa sinh viên
        public void Delete(int id)
        {
            using var db = new AppDbContext();

            var sv = db.Students.Find(id);

            if (sv == null)
                throw new Exception("Không tìm thấy sinh viên!");

            db.Students.Remove(sv);
            db.SaveChanges();
        }
    }
}
