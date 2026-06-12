using EhkiHealth.BusinessLayer.DTO.ChangePassword;
using EhkiHealth.BusinessLayer.DTO.Doctor;
using EhkiHealth.BusinessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class DoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IDoctorReviewRepository _reviewRepository;

        public DoctorService(
            IDoctorRepository doctorRepository,
            IDoctorReviewRepository reviewRepository)
        {
            _doctorRepository = doctorRepository;
            _reviewRepository = reviewRepository;
        }

        public async Task<DoctorDTO?> LoginAsync(DoctorLoginDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new Exception("Email is required");

            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new Exception("Password is required");

            var doctor = await _doctorRepository.LoginAsync(dto);



            if (doctor == null)
                throw new Exception("Invalid email or password");

            if (!doctor.IsActive)
                throw new Exception("Doctor account is not active");

            return doctor;
        }

        public async Task<DoctorDTO?> GetDoctorByIdAsync(int doctorId)
        {
            return await _doctorRepository.GetByIdAsync(doctorId);
        }

        public async Task<IEnumerable<DoctorListDTO>> GetAllDoctorsAsync()
        {
            return await _doctorRepository.GetAllAsync();
        }

        public async Task<bool> UpdateDoctorAsync(UpdateDoctorDTO dto)
        {
            bool exists = await _doctorRepository.ExistsAsync(dto.DoctorId);

            if (!exists)
                throw new Exception("Doctor not found");

            return await _doctorRepository.UpdateAsync(dto);
        }

        public async Task<IEnumerable<DoctorReviewDTO>> GetDoctorReviewsAsync(int doctorId)
        {
            bool exists = await _doctorRepository.ExistsAsync(doctorId);

            if (!exists)
                throw new Exception("Doctor not found");

            return await _reviewRepository.GetDoctorReviewsAsync(doctorId);
        }

        public async Task<double> GetDoctorAverageRatingAsync(int doctorId)
        {
            bool exists = await _doctorRepository.ExistsAsync(doctorId);

            if (!exists)
                throw new Exception("Doctor not found");

            return await _reviewRepository.GetAverageRatingAsync(doctorId);
        }
        public async Task<List<DoctorPatientDTO>> GetDoctorPatientsAsync(int doctorId)
        {
            return await _doctorRepository.GetDoctorPatientsAsync(doctorId);
        }
        public async Task<List<DoctorPatientDTO>> GetDoctorCoursePatientsAsync(int doctorId)
        {
            return await _doctorRepository.GetDoctorCoursePatientsAsync(doctorId);
        }

        public async Task<List<DoctorPatientDTO>> GetDoctorPlanPatientsAsync(int doctorId)
        {
            return await _doctorRepository.GetDoctorPlanPatientsAsync(doctorId);
        }

        public async Task<List<DoctorPatientDTO>> GetDoctorSessionPatientsAsync(int doctorId)
        {
            return await _doctorRepository.GetDoctorSessionPatientsAsync(doctorId);
        }
        public async Task<DoctorDTO?> GetDoctorByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email is required");

            email = email.Trim().ToLower();

            return await _doctorRepository.GetByEmailAsync(email);
        }
        public async Task<bool> ChangePasswordAsync(int doctorId, ChangePasswordDTO dto)
        {
            return await _doctorRepository.ChangePasswordAsync(doctorId, dto);
        }

    }

}