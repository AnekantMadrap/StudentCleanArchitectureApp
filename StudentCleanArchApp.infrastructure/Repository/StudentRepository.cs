using Microsoft.EntityFrameworkCore;
using StudentCleanArchApp.core.Entities;
using StudentCleanArchApp.core.Interfaces;
using StudentCleanArchApp.infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentCleanArchApp.infrastructure.Repository
{
    public class StudentRepository(AppDbContext appDbContext) : IStudentRepository
    {
        public async Task<IEnumerable<StudentEntity>> GetAllStudents()
        {
            return await appDbContext.Students.ToListAsync();
        }

        public async Task<StudentEntity?> GetStudentsById(int id)
        {
            return await appDbContext.Students.FirstOrDefaultAsync(s => s.studentId == id);
        }

        public async Task<StudentEntity> AddStudents(StudentEntity student)
        {
            student.studentId = 0;
            appDbContext.Students.Add(student);
            await appDbContext.SaveChangesAsync();
            return student;
        }

        public async Task<StudentEntity?> UpdateStudents(int id, StudentEntity student)
        {
            var existingStudent = await appDbContext.Students.FirstOrDefaultAsync(s => s.studentId == id);
            if (existingStudent == null) return null;

            existingStudent.studentName = student.studentName;
            existingStudent.mobileNo = student.mobileNo;
            existingStudent.email = student.email;
            existingStudent.status = student.status;
            // Update other properties as needed

            await appDbContext.SaveChangesAsync();
            return existingStudent;
        }
        public async Task<bool> DeleteStudentById(int id)
        {
            var student = await appDbContext.Students.FirstOrDefaultAsync(s => s.studentId == id);
            if (student == null) return false;

            appDbContext.Students.Remove(student);
            return await appDbContext.SaveChangesAsync() > 0;
        }
    }
}
