//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace EhkiHealth.BusinessLayer.DTO.Course
//{
//    public class CourseResponseDTO
//    {
//        public int CourseId { get; set; }

//        public string Title { get; set; }

//        public decimal? Price { get; set; }

//        public int? VideosCount { get; set; }
//    }
//}
namespace EhkiHealth.BusinessLayer.DTO.Course
{
    public class CourseResponseDTO
    {
        public int CourseId { get; set; }

        public string Title { get; set; }

        public decimal? Price { get; set; }

        public int? VideosCount { get; set; }

        public string CoverImage { get; set; }
    }
}