using EhkiHealth.BusinessLayer.DTO.ChangePassword;
using EhkiHealth.BusinessLayer.DTO.Doctor;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface IDoctorRepository
    {
        Task<int> CreateAsync(CreateDoctorDTO dto);

        Task<DoctorDTO?> GetByIdAsync(int doctorId);

        Task<DoctorDTO?> GetByEmailAsync(string email);

        Task<IEnumerable<DoctorListDTO>> GetAllAsync();

        Task<bool> UpdateAsync(UpdateDoctorDTO dto);

        Task<bool> ExistsAsync(int doctorId);

        Task<DoctorDTO?> LoginAsync(DoctorLoginDTO dto);
        Task<List<DoctorPatientDTO>> GetDoctorPatientsAsync(int doctorId);
        Task<List<DoctorPatientDTO>> GetDoctorCoursePatientsAsync(int doctorId);
        Task<List<DoctorPatientDTO>> GetDoctorPlanPatientsAsync(int doctorId);
        Task<List<DoctorPatientDTO>> GetDoctorSessionPatientsAsync(int doctorId);
        Task<bool> ChangePasswordAsync(int doctorId, ChangePasswordDTO dto);
    }
}