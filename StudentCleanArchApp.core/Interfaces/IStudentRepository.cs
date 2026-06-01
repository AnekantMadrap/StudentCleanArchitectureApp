using StudentCleanArchApp.core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentCleanArchApp.core.Interfaces
{
    public interface IStudentRepository
    {
        Task<IEnumerable<StudentEntity>> GetAllStudents();
        Task<StudentEntity?> GetStudentsById(int id);
        Task<StudentEntity> AddStudents(StudentEntity student);
        Task<StudentEntity?> UpdateStudents(int id, StudentEntity student);
        Task<bool> DeleteStudentById(int id); 
    }
}
