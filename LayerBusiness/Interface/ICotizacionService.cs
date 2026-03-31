using LayerDataBase.Interface;
using LayerEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerBusiness.Interface
{
    public interface ICotizacionService
    {
        Task<Stream> GenerateCotizacionStreamAsync(Venta venta);
    }
}
