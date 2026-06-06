using EhkiHealth.BusinessLayer.DTO.Course;
using EhkiHealth.BusinessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<int> CreateCourseAsync(CreateCourseDTO dto)
        {
            ValidateCreateCourse(dto);
            return await _courseRepository.CreateCourseAsync(dto);
        }

        public async Task<IEnumerable<CourseResponseDTO>> GetAllCoursesAsync()
        {
            return await _courseRepository.GetAllCoursesAsync();
        }

        public async Task<CourseDetailsDTO?> GetCourseByIdAsync(int courseId)
        {
            if (courseId <= 0)
                throw new ArgumentException("Invalid Course Id");
            return await _courseRepository.GetCourseByIdAsync(courseId);
        }

        public async Task<int> UpdateVideosCountAsync(int courseId, int videosCount)
        {
            ValidateCourseId(courseId);
            if (videosCount < 0)
                throw new Exception("Videos count cannot be negative");
            return await _courseRepository.UpdateVideosCountAsync(courseId, videosCount);
        }

        private void ValidateCreateCourse(CreateCourseDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));
            if (dto.DoctorId <= 0)
                throw new Exception("Invalid Doctor Id");
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new Exception("Course title is required");
            if (string.IsNullOrWhiteSpace(dto.Description))
                throw new Exception("Course description is required");
            if (dto.Price.HasValue && dto.Price < 0)
                throw new Exception("Price cannot be negative");
        }

        private void ValidateCourseId(int courseId)
        {
            if (courseId <= 0)
                throw new Exception("Invalid Course Id");
        }
    }
}