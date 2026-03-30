using System;
using StudentmanagementsystemFunctionapp.Data;
using StudentmanagementsystemFunctionapp.Model;
using Microsoft.EntityFrameworkCore;

namespace StudentmanagementsystemFunctionapp.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _db;

        public StudentService(AppDbContext db)
        {
            _db = db;
        }

        // Get all students from the database
        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _db.Students.ToListAsync();
        }

        // Get a student by ID from the database

        public async Task<Student?> GetByIdAsync(Guid id)
        {
            return await _db.Students.FindAsync(id);
        }

        // Create a new student in the database

        public async Task<Student>CreateAsync(Student student)
        {
            _db.Students.Add(student);
            await _db.SaveChangesAsync();
            return student;
        }

        // Update an existing student in the database

        public async Task<Student?> UpdateAsync(Guid id, Student updated)
        {
            var existingStudent = await _db.Students.FindAsync(id);
            if (existingStudent == null)
            {
                return null;
            }
            existingStudent.FirstName = updated.FirstName;
            existingStudent.LastName = updated.LastName;
            existingStudent.Age = updated.Age;
            existingStudent.Address = updated.Address;
            existingStudent.Email = updated.Email;
            existingStudent.CurrentClass = updated.CurrentClass;
            existingStudent.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return existingStudent;
        }

        // Delete a student from the database

        public async Task<bool> DeleteAsync(Guid id)
        {
            var student = await _db.Students.FindAsync(id);
            if (student == null)
            {
                return false;
            }
            _db.Students.Remove(student);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
