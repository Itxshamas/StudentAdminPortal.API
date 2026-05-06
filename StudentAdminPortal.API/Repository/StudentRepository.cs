using Microsoft.EntityFrameworkCore;
using StudentAdminPortal.API.Data;
using StudentAdminPortal.API.DTOs;
using StudentAdminPortal.API.Model;

namespace StudentAdminPortal.API.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _context.Students
                .Include(x => x.Gender)
                .Include(x => x.Address)
                .ToListAsync();
        }

        // GET BY ID
        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _context.Students
                .Include(x => x.Gender)
                .Include(x => x.Address)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // ADD
        public async Task<Student> AddStudentAsync(StudentCreateDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                BirthDate = dto.BirthDate,
                Email = dto.Email,
                Contact = dto.Contact,
                ProfileImage = dto.ProfileImage,
                GenderId = dto.GenderId
            };

            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            var address = new Address
            {
                PhysicalAddress = dto.Address.PhysicalAddress,
                PostalAddress = dto.Address.PostalAddress,
                StudentId = student.Id
            };

            await _context.Addresses.AddAsync(address);
            await _context.SaveChangesAsync();

            return student;
        }

        // UPDATE
        public async Task<Student?> UpdateStudentAsync(int id, StudentUpdateDto dto)
        {
            var existing = await _context.Students
                .Include(x => x.Address)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (existing == null)
                return null;

            existing.Name = dto.Name;
            existing.Email = dto.Email;
            existing.Contact = dto.Contact;
            existing.ProfileImage = dto.ProfileImage;
            existing.BirthDate = dto.BirthDate;
            existing.GenderId = dto.GenderId;

            if (existing.Address != null)
            {
                existing.Address.PhysicalAddress = dto.Address.PhysicalAddress;
                existing.Address.PostalAddress = dto.Address.PostalAddress;
            }

            await _context.SaveChangesAsync();
            return existing;
        }

        // DELETE
        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _context.Students
                .Include(x => x.Address)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (student == null)
                return false;

            if (student.Address != null)
                _context.Addresses.Remove(student.Address);

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}