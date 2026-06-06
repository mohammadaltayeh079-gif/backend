using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EhkiHealth.BusinessLayer.DTO.Doctor;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface IDoctorRegistrationRequestRepository
    {

        Task<bool> EmailExistsAsync(string email);

        Task<bool> AddRequestFilesAsync(int requestId, List<CreateDoctorRequestFileDTO> files);//بضيف ملفات الدكتور(شهادات \صور وغيره
        Task<DoctorRegistrationRequestDetailsDTO?> GetByIdAsync(int requestId);//بستخدمها لما الادمن يضغط على طلب معين بتجيبله تفاصيل طلب معين

        Task<IEnumerable<DoctorRegistrationRequestListDTO>> GetPendingRequestsAsync();//تجيب كل الطلبات اللي حالتها Pending
        Task<IEnumerable<DoctorRegistrationRequestListDTO>> GetByStatusAsync(string status);//تجيب الطلبات حسب الحالة
                                                                                            //Pending                                                                                   
                                                                                            //Approved
                                                                                            //Rejected
        Task<bool> ApproveRequestAsync(int requestId, int reviewedByAdminId);//الأدمن يوافق على الطلب بتتحول الحالة لموافقة
        Task<bool> RejectRequestAsync(int requestId, int reviewedByAdminId, string rejectionReason);//بحالة رفض الطلب تخزين الحالة +سبب الرفض

        //ترتيب المهام 
        //الدكتور بسجل ->يرفه الملفات->الادمن بشوف الطلب->الادمن بفتح الطلب->يقرر الرفض او القبول

        Task<(int RequestId, string VerificationCode)> CreateRequestAsync(
    CreateDoctorRegistrationRequestDTO dto,
    string? profileImagePath
);
        Task<bool> VerifyEmailCodeAsync(string email, string code);
    }
}