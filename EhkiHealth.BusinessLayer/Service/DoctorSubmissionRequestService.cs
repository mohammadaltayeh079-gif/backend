using EhkiHealth.BusinessLayer.DTO.DoctorSubmissionRequest;
using EhkiHealth.DataAccessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class DoctorSubmissionRequestService
    {
        private readonly IDoctorSubmissionRequestRepository _repository;

        public DoctorSubmissionRequestService(IDoctorSubmissionRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateSubmissionRequestAsync(CreateDoctorSubmissionRequestDTO dto)
        {
            if (dto.DoctorId <= 0)
                throw new ArgumentException("DoctorId is required.");

            if (string.IsNullOrWhiteSpace(dto.RequestType))
                throw new ArgumentException("RequestType is required.");

            return await _repository.CreateSubmissionRequestAsync(dto);
        }

        public async Task<DoctorSubmissionRequestDTO?> GetByIdAsync(int requestId)
        {
            return await _repository.GetByIdAsync(requestId);
        }

        public async Task<List<DoctorSubmissionRequestDTO>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<List<DoctorSubmissionRequestDTO>> GetByDoctorIdAsync(int doctorId)
        {
            return await _repository.GetByDoctorIdAsync(doctorId);
        }

        public async Task<bool> ReviewRequestAsync(int requestId, ReviewDoctorSubmissionRequestDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Status))
                throw new ArgumentException("Status is required.");

            return await _repository.ReviewRequestAsync(requestId, dto);
        }
    }
}