using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Course
{
    public class CourseSectionDTO
    {
        public int SectionId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public int? OrderIndex { get; set; }
    }
}
