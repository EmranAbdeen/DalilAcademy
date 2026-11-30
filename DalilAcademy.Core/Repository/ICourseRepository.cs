using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using static DalilAcademy.Core.DTOs.CourseDto;
using static DalilAcademy.Core.DTOs.EnrollmentDto;

namespace DalilAcademy.Core.Repository
{
    public interface ICourseRepository 
    {
        Task<PagedResult<CourseResponseDto>> GetPageAsync(int page, int pageSize, decimal? minPrice, decimal? maxPrice);
        Task<Course?> GetByIdAsync(int id);
        Task<List<Course>> GetByInstructorIdAsync(int instructorId);
        Task<bool> IsOwnedByInstructorAsync(int courseId, int instructorId);
        Task<List<CourseStudentDto>> GetStudentsAsync(int courseId);
        Task<int> CountAsync();
        Task<Course> CreateAsync(Course course);
        Task UpdateAsync(Course course);
        Task<bool> DeleteAsync(int id);
    }
}

