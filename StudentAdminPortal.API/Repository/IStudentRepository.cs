using StudentAdminPortal.API.DTOs;
using StudentAdminPortal.API.Model;

namespace StudentAdminPortal.API.Repository
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllStudentsAsync();
        Task<Student?> GetStudentByIdAsync(int id);
        Task<Student> AddStudentAsync(StudentCreateDto dto);
        Task<Student?> UpdateStudentAsync(int id, StudentUpdateDto dto);
        Task<bool> DeleteStudentAsync(int id);
    }
}