using Application.Dtos.Generic;
using Application.Dtos.Tipo_vehiculo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interfaces.Generic
{
    public interface IGenericService <T1,T2, T3>
    {
        Task<ApiResponse<IEnumerable<T1>>> GetAllAsync();
        Task<ApiResponse<T1>> GetByIdAsync(int id);
        Task<ApiResponse<T1>> CreateAsync(T2 dto);
        Task<ApiResponse<T1>> UpdateAsync(T3 dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
