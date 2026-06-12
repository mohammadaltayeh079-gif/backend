using EhkiHealth.BusinessLayer.DTO.ChangePassword;
using EhkiHealth.BusinessLayer.DTO.Patient;

namespace EhkiHealth.DataAccessLayer.Interfaces
{
    public interface IPatientRepository
    {
        Task<IEnumerable<PatientDTO>> GetAllAsync();
        Task<PatientDTO?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreatePatientDTO dto);
        Task<bool> UpdateAsync(int id, UpdatePatientDTO dto);
        Task<bool> DeleteAsync(int id);
        

        Task<bool> NicknameExistsAsync(string nickname);
        Task<bool> ChangePasswordAsync(int patientId, ChangePasswordDTO dto);
    }
}