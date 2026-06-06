using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Admin
{
    public class AdminDashboardStatsDTO
    {
        public int DoctorsCount { get; set; }

        public int PendingDoctorRequestsCount { get; set; }
        public int ApprovedDoctorRequestsCount { get; set; }
        public int RejectedDoctorRequestsCount { get; set; }

        public int PendingArticlesCount { get; set; }
        public int ApprovedArticlesCount { get; set; }
        public int RejectedArticlesCount { get; set; }

        public int PendingCoursesCount { get; set; }
        public int ApprovedCoursesCount { get; set; }
        public int RejectedCoursesCount { get; set; }

        public int PendingTreatmentPlansCount { get; set; }
        public int ApprovedTreatmentPlansCount { get; set; }
        public int RejectedTreatmentPlansCount { get; set; }

        public List<RejectedItemDTO> RejectedItems { get; set; } = new();
    }

    public class RejectedItemDTO
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public string Reason { get; set; }
        public DateTime? RejectedAt { get; set; }
    }
}
