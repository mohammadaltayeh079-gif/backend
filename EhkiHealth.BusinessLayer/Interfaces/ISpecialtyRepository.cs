using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EhkiHealth.BusinessLayer.DTO.Specialty;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface ISpecialtyRepository
    {
        Task<IEnumerable<SpecialtyDTO>> GetAllAsync();
        Task<SpecialtyDTO?> GetByIdAsync(int specialtyId);
    }
}