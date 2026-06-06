using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class CreateDoctorRequestFileDTO
    {
        public int RequestId { get; set; }//هذا يربط الملف مع الطلب

        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;//مكان تخزين الملف

        public string FileType { get; set; } = string.Empty;//نوع الملف
    }
}
