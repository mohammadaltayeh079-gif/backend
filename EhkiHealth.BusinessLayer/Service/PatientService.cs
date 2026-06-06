using EhkiHealth.BusinessLayer.DTO.Patient;
using EhkiHealth.BusinessLayer.Interfaces;
using EhkiHealth.DataAccessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _repo;

        public PatientService(IPatientRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<PatientDTO>> GetAllAsync()
            => _repo.GetAllAsync();

        public Task<PatientDTO?> GetByIdAsync(int id)
            => _repo.GetByIdAsync(id);

        public async Task<int> CreateAsync(CreatePatientDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nickname))
                throw new Exception("الاسم مطلوب");

            var exists = await _repo.NicknameExistsAsync(dto.Nickname);

            if (exists)
                throw new Exception("هذا الاسم مستخدم بالفعل، اختر اسمًا آخر");

            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nickname))
                throw new Exception("الاسم مطلوب");

            var exists = await _repo.NicknameExistsAsync(dto.Nickname);

            if (exists)
                throw new Exception("هذا الاسم مستخدم بالفعل، اختر اسمًا آخر");

            return await _repo.UpdateAsync(id, dto);
        }

        

        public Task<bool> DeleteAsync(int id)
            => _repo.DeleteAsync(id);
    }
}