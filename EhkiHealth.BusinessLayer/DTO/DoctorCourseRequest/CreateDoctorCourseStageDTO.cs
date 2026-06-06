using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorCourseRequest
{
    public class CreateDoctorCourseStageDTO
    {
        public int StageNumber { get; set; }

        public string StageTitle { get; set; }
        public string? StageDescription { get; set; }
        public string? StageBenefit { get; set; }

        public int VideosCount { get; set; }

        public List<CreateDoctorCourseVideoDTO> Videos { get; set; } = new();
    }
}