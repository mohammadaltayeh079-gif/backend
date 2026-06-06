using EhkiHealth.BusinessLayer.DTO.DoctorSubmissionRequest;

namespace EhkiHealth.DataAccessLayer.Interfaces
{
    public interface IDoctorSubmissionRequestRepository
    {
        Task<int> CreateSubmissionRequestAsync(CreateDoctorSubmissionRequestDTO dto);

        Task<DoctorSubmissionRequestDTO?> GetByIdAsync(int requestId);

        Task<List<DoctorSubmissionRequestDTO>> GetAllAsync();

        Task<List<DoctorSubmissionRequestDTO>> GetByDoctorIdAsync(int doctorId);

        Task<bool> ReviewRequestAsync(
            int requestId,
            ReviewDoctorSubmissionRequestDTO dto
        );
    }
}