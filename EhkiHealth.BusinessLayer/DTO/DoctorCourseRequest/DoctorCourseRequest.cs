using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorCourseRequest
{
    public class DoctorCourseRequestDTO
    {
        public int CourseRequestId { get; set; }
        public int RequestId { get; set; }

        public string Title { get; set; }
        public string? Description { get; set; }
        public string? ImagePath { get; set; }

        public string? GoalsText { get; set; }

        public decimal? Price { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Status { get; set; }

        public List<DoctorCourseStageDTO> Stages { get; set; } = new();
    }
}
