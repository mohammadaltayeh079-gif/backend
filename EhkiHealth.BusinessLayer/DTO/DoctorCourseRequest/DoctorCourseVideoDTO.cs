using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorCourseRequest
{
    public class DoctorCourseVideoDTO
    {
        public int PlannedVideoId { get; set; }

        public int VideoNumber { get; set; }

        public string VideoTitle { get; set; }
        public string? VideoDescription { get; set; }
        public string? VideoPlan { get; set; }
    }
}
