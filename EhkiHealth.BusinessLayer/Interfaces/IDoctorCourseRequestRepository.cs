using EhkiHealth.BusinessLayer.DTO.DoctorCourseRequest;

namespace EhkiHealth.DataAccessLayer.Interfaces
{
    public interface IDoctorCourseRequestRepository
    {
        Task<int> CreateCourseRequestAsync(
            CreateDoctorCourseRequestDTO dto
        );

        Task<DoctorCourseRequestDTO?> GetByIdAsync(
            int courseRequestId
        );

        Task<List<DoctorCourseRequestDTO>> GetAllAsync();
        Task<bool> UpdateImageAsync(int courseRequestId, string imagePath);
        Task<List<DoctorCourseRequestDTO>> GetByDoctorIdAsync(
            int doctorId
        );
        Task<bool> UpdateStatusAsync(
    int courseRequestId,
    string status
            );
        //Task<bool> UpdateStatusAsync(int courseRequestId, string status);
        Task<int> GetPublishedCoursesCountAsync(int doctorId);
    }
}