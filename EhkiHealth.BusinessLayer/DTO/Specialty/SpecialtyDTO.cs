using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Specialty
{
    public class SpecialtyDTO
    {
        //يمثل التخصص الذي يرجع من قاعدة البيانات
        /*1 - الطب النفسي
2 - علم النفس الإكلينيكي
3 - علم النفس الإرشادي*/
        public int SpecialtyId { get; set; }
        public string SpecialtyName { get; set; } = string.Empty;
    }
}
