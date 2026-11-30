using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Service;
using DalilAcademy.Core.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static DalilAcademy.Core.DTOs.CourseDto;

namespace DalilAcademy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CoursesController(ICourseService courseService, IImageService images, IEnrollmentService enrollmentService) : ControllerBase
    {
        // Inject Service Layer (CourseService)
        //================================================================

        // Primary Constructor (the modern approach):
        //CoursesController(ICourseService courseService)

        // Traditional Constructor (The traditional method):
        //private readonly ICourseService _courseService;
        //public CoursesController(ICourseService courseService)
        //{
        //    _courseService = courseService;
        //}

        //================================================================


        // GetAll
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResult<CourseResponseDto>>> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);                         // from 1-50 only
            return Ok(await courseService.GetPageAsync(page, pageSize, minPrice, maxPrice));
        }

        // GetById
        [HttpGet]
        [Route("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<CourseResponseDto>> GetById(int id)
        {
            var course = await courseService.GetByIdAsync(id);
            return course is null ? NotFound() : Ok(course);
        }

        [Authorize(Roles = $"{Roles.Admin},{Roles.Instructor}")]
        [HttpGet("my-courses")]
        public async Task<IActionResult> GetMyCourses()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await courseService.GetMyCoursesAsync(userId);

            return Ok(result);
        }

        [Authorize(Roles = $"{Roles.Admin},{Roles.Instructor}")]
        [HttpGet("{courseId:int}/students")]
        public async Task<IActionResult> GetStudents(int courseId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole(Roles.Admin);
            var result = await courseService.GetStudentsAsync(courseId, userId, isAdmin);

            return Ok(result);
        }

        // Count
        [HttpGet]
        [Route("count")]
        [AllowAnonymous]
        public async Task<ActionResult<int>> Count()
        {
            return Ok(await courseService.CountAsync());
        }
        //Create
        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<CourseResponseDto>> Create(CreateCourseDto createCourseDto)
        {
                var createdCourse = await courseService.CreateAsync(createCourseDto);
                return CreatedAtAction(nameof(GetById), new { id = createdCourse.Id }, createdCourse);
        }

        // Update
        [HttpPut]
        [Route("{id:int}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Instructor}")]
        public async Task<IActionResult> Update(int id, UpdateCourseDto updateCourseDto)
        {
            await courseService.UpdateAsync(id, updateCourseDto);
            return NoContent();
        }

        //Delete
        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            await courseService.DeleteAsync(id);
            return NoContent();
        }

        //UploadImage
        [HttpPost("upload-image")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult> UploadImage(IFormFile file)
        {
            await using var stream = file.OpenReadStream();
            var url = await images.SaveCourseImageAsync(stream, file.FileName, file.Length);
            return Ok(new { imageUrl = url });
        }

        //GetPaidStudents
        [Authorize(Roles = Roles.Admin)]
        [HttpGet("{courseId:int}/paid-students")]
        public async Task<IActionResult> GetPaidStudents(int courseId)
        {
            var result = await enrollmentService.GetPaidStudentsByCourseIdAsync(courseId);
            return Ok(result);
        }
    }
}

