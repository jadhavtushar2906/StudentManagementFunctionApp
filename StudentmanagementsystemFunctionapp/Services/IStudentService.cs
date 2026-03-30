
using StudentmanagementsystemFunctionapp.Model;

namespace StudentmanagementsystemFunctionapp.Services
{
    public interface IStudentService
    {
        // define the methods for student management
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(Guid id);
        Task<Student> CreateAsync(Student student);
        Task<Student?> UpdateAsync(Guid id, Student student);
        Task<bool> DeleteAsync(Guid id);
    }
}
