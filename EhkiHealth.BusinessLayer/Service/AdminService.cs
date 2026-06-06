using EhkiHealth.BusinessLayer.DTO.Admin;
using EhkiHealth.BusinessLayer.DTO.Doctor;
using EhkiHealth.BusinessLayer.DTO.Notification;
using EhkiHealth.BusinessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class AdminService
    {
        private readonly IDoctorRegistrationRequestRepository _requestRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly INotificationRepository _notificationRepository;
        private readonly IAdminRepository _adminRepository;

        public AdminService(
            IDoctorRegistrationRequestRepository requestRepository,
            IDoctorRepository doctorRepository,
            INotificationRepository notificationRepository,
            IAdminRepository adminRepository)
        {
            _requestRepository = requestRepository;
            _doctorRepository = doctorRepository;
            _notificationRepository = notificationRepository;
            _adminRepository = adminRepository;
        }

        public async Task<AdminDTO?> LoginAsync(AdminLoginDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new Exception("Email is required");

            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new Exception("Password is required");

            var admin = await _adminRepository.LoginAsync(dto);

            if (admin == null)
                throw new Exception("Invalid email or password");

            return admin;
        }

        public async Task<IEnumerable<DoctorRegistrationRequestListDTO>> GetPendingRequestsAsync()
        {
            return await _requestRepository.GetPendingRequestsAsync();
        }

        public async Task<DoctorRegistrationRequestDetailsDTO?> GetRequestByIdAsync(int requestId)
        {
            return await _requestRepository.GetByIdAsync(requestId);
        }

        public async Task<bool> ApproveDoctorRequestAsync(int requestId, int adminId)
        {
            var request = await _requestRepository.GetByIdAsync(requestId);

            if (request == null)
                throw new Exception("Request not found");

            bool approved = await _requestRepository.ApproveRequestAsync(
                requestId,
                adminId
            );

            if (!approved)
                return false;

            await _notificationRepository.CreateAsync(new CreateNotificationDTO
            {
                UserId = requestId.ToString(),
                UserType = "doctor",
                NotificationType = "doctor_registration_approved",
                Title = "تم قبول طلبك",
                Message = "تم قبول طلب تسجيلك في تطبيق احكِ"
            });

            return true;
        }

        public async Task<bool> RejectDoctorRequestAsync(int requestId, int adminId, string reason)
        {
            var request = await _requestRepository.GetByIdAsync(requestId);

            if (request == null)
                throw new Exception("Request not found");

            bool rejected = await _requestRepository.RejectRequestAsync(requestId, adminId, reason);

            await _notificationRepository.CreateAsync(new CreateNotificationDTO
            {
                UserId = requestId.ToString(),
                UserType = "doctor",
                NotificationType = "doctor_registration_rejected",
                Title = "تم رفض طلبك",
                Message = reason
            });

            return rejected;
        }
        public async Task<AdminDashboardStatsDTO> GetDashboardStatsAsync()
        {
            return await _adminRepository.GetDashboardStatsAsync();
        }
    }
}