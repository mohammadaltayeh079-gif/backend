using EhkiHealth.BusinessLayer.DTO.DoctorCourseRequest;
using EhkiHealth.DataAccessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class DoctorCourseRequestService
    {
        private readonly IDoctorCourseRequestRepository _repository;

        public DoctorCourseRequestService(IDoctorCourseRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateCourseRequestAsync(CreateDoctorCourseRequestDTO dto)
        {
            if (dto.DoctorId <= 0)
                throw new ArgumentException("DoctorId is required.");

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Title is required.");

            if (dto.Stages == null || dto.Stages.Count == 0)
                throw new ArgumentException("At least one stage is required.");

            foreach (var stage in dto.Stages)
            {
                if (stage.StageNumber <= 0)
                    throw new ArgumentException("StageNumber is required.");

                if (string.IsNullOrWhiteSpace(stage.StageTitle))
                    throw new ArgumentException("StageTitle is required.");

                if (stage.VideosCount < 0)
                    throw new ArgumentException("VideosCount cannot be negative.");

                if (stage.Videos.Count != stage.VideosCount)
                    throw new ArgumentException("Videos count must match VideosCount.");

                foreach (var video in stage.Videos)
                {
                    if (video.VideoNumber <= 0)
                        throw new ArgumentException("VideoNumber is required.");

                    if (string.IsNullOrWhiteSpace(video.VideoTitle))
                        throw new ArgumentException("VideoTitle is required.");
                }
            }

            return await _repository.CreateCourseRequestAsync(dto);
        }

        public async Task<DoctorCourseRequestDTO?> GetByIdAsync(int courseRequestId)
        {
            return await _repository.GetByIdAsync(courseRequestId);
        }

        public async Task<List<DoctorCourseRequestDTO>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<List<DoctorCourseRequestDTO>> GetByDoctorIdAsync(int doctorId)
        {
            return await _repository.GetByDoctorIdAsync(doctorId);
        }
        public async Task<bool> ApproveAsync(int courseRequestId)
        {
            if (courseRequestId <= 0)
                throw new ArgumentException("CourseRequestId is required.");

            return await _repository.UpdateStatusAsync(courseRequestId, "Approved");
        }

        public async Task<bool> RejectAsync(int courseRequestId)
        {
            if (courseRequestId <= 0)
                throw new ArgumentException("CourseRequestId is required.");

            return await _repository.UpdateStatusAsync(courseRequestId, "Rejected");
        }

        public async Task<bool> PublishAsync(int courseRequestId)
        {
            if (courseRequestId <= 0)
                throw new ArgumentException("CourseRequestId is required.");

            return await _repository.UpdateStatusAsync(courseRequestId, "published");
        }
        public async Task<int> GetPublishedCoursesCountAsync(int doctorId)
        {
            return await _repository.GetPublishedCoursesCountAsync(doctorId);
        }
        public async Task<bool> UpdateCourseImageAsync(
            int courseRequestId,
            string imagePath)
        {
            if (courseRequestId <= 0)
                throw new ArgumentException("CourseRequestId is required.");

            if (string.IsNullOrWhiteSpace(imagePath))
                throw new ArgumentException("ImagePath is required.");

            return await _repository.UpdateImageAsync(courseRequestId, imagePath);
        }
    }
    
}