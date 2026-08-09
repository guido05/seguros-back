using Application.Dtos.Tipo_poliza;
using Application.Services.Interfaces.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interfaces.ITipo_Poliza_Service
{
    public interface ITipoPolizaService: IGenericService<ListTipoPolizaDto, CreateTipoPolizaDto, UpdateTipoPolizaDto>
    {
    }
}
