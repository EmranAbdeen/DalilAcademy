using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using static DalilAcademy.Core.DTOs.CourseDto;
using static DalilAcademy.Core.DTOs.EnrollmentDto;

namespace DalilAcademy.Core.Service
{
    public interface ICourseService
    {
        Task<PagedResult<CourseResponseDto>> GetPageAsync(int page, int pageSize, decimal? minPrice, decimal? maxPrice);
        Task<CourseResponseDto?> GetByIdAsync(int id);
        Task<List<Course>> GetMyCoursesAsync(int userId);
        Task<List<CourseStudentDto>> GetStudentsAsync(int courseId,  int userId, bool isAdmin);
        Task<int> CountAsync();
        Task<CourseResponseDto> CreateAsync(CreateCourseDto createCourseDto);
        Task UpdateAsync(int id, UpdateCourseDto updateCourseDto);
        Task DeleteAsync(int id);
    }
}

