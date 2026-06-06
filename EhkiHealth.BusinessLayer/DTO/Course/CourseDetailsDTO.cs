using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Course
{
    public class CourseDetailsDTO
    {
        public int CourseId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string CoverImage { get; set; }

        public decimal? Price { get; set; }

        public int? VideosCount { get; set; }

        public List<CourseSectionDTO> Sections { get; set; }

        public List<CourseGoalDTO> Goals { get; set; }
    }
}
