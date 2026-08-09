using Application.Dtos.Tipo_seguro;
using Application.Services.Interfaces.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interfaces.ITipo_Seguro_Service
{
    public interface ITipoSeguroService: IGenericService<ListTipoSeguroDto, CreateTipoSeguroDto, UpdateTipoSeguroDto>
    {
    }
}
