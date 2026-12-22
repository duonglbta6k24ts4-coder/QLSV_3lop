using System;
using System.Collections.Generic;
using System.Text;

using BLL.DTO;
using DAL.Data;
using DAL.Entities;

namespace BLL.Services
{
    public class ClassService
    {
        // 1. Lấy danh sách lớp
        public List<ClassDTO> GetAll()
        {
            using var db = new AppDbContext();

            return db.Classes
                .Select(c => new ClassDTO
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToList();
        }

        // 2. Thêm lớp
        public void Add(ClassDTO lop)
        {
            if (string.IsNullOrWhiteSpace(lop.Name))
                throw new Exception("Tên lớp không được để trống!");

            using var db = new AppDbContext();

            bool exists = db.Classes.Any(
                c => c.Name == lop.Name);

            if (exists)
                throw new Exception("Lớp này đã tồn tại!");

            Class newClass = new Class
            {
                Name = lop.Name
            };

            db.Classes.Add(newClass);
            db.SaveChanges();
        }
    }
}

