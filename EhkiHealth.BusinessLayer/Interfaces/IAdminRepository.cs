using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EhkiHealth.BusinessLayer.DTO.Admin;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface IAdminRepository
    {
        Task<AdminDTO?> LoginAsync(AdminLoginDTO dto);
        Task<AdminDashboardStatsDTO> GetDashboardStatsAsync();
    }
}
