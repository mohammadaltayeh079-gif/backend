using EhkiHealth.BusinessLayer.DTO.CourseVideo;

namespace EhkiHealth.DataAccessLayer.Interfaces
{
    public interface ICourseVideoRepository
    {
        Task<int> UploadVideoAsync(CourseVideoDTO dto);

        Task<List<CourseVideoDTO>> GetByCourseRequestIdAsync(
            int courseRequestId
        );
    }
}