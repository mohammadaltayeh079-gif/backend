using EhkiHealth.BusinessLayer.DTO.CourseVideo;
using EhkiHealth.DataAccessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class CourseVideoService
    {
        private readonly ICourseVideoRepository _repository;

        public CourseVideoService(ICourseVideoRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> UploadVideoAsync(CourseVideoDTO dto)
        {
            if (dto.CourseRequestId <= 0)
                throw new ArgumentException("CourseRequestId is required.");

            if (dto.StageId <= 0)
                throw new ArgumentException("StageId is required.");

            if (string.IsNullOrWhiteSpace(dto.VideoTitle))
                throw new ArgumentException("VideoTitle is required.");

            if (string.IsNullOrWhiteSpace(dto.VideoPath))
                throw new ArgumentException("VideoPath is required.");

            if (dto.VideoOrder <= 0)
                throw new ArgumentException("VideoOrder is required.");

            return await _repository.UploadVideoAsync(dto);
        }

        public async Task<List<CourseVideoDTO>> GetByCourseRequestIdAsync(
            int courseRequestId)
        {
            return await _repository.GetByCourseRequestIdAsync(courseRequestId);
        }
    }
}