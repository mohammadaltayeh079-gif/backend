using EhkiHealth.BusinessLayer.DTO.Course;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface ICourseService
    {
        Task<int> CreateCourseAsync(CreateCourseDTO createCourseDTO);
        Task<IEnumerable<CourseResponseDTO>> GetAllCoursesAsync();
        Task<CourseDetailsDTO?> GetCourseByIdAsync(int courseId);
        Task<int> UpdateVideosCountAsync(int courseId, int videosCount);
    }
}