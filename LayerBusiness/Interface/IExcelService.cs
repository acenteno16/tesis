using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerBusiness.Interface
{
    public interface IExcelService
    {
        Task<List<T>> ReaderExcel<T>(
            Stream stream,
            Dictionary<string, string> columns
        ) where T : new();
    }
}
