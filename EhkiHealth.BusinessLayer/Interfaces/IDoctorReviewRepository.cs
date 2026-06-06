using EhkiHealth.BusinessLayer.DTO.Doctor;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface IDoctorReviewRepository
    {
        Task<int> AddReviewAsync(CreateDoctorReviewDTO dto);
        Task<IEnumerable<DoctorReviewDTO>> GetDoctorReviewsAsync(int doctorId);
        Task<double> GetAverageRatingAsync(int doctorId);
        Task<bool> HasPatientReviewedAsync(int doctorId, int patientId);
    }
}