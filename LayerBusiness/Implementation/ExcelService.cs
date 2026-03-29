using ClosedXML.Excel;
using LayerBusiness.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerBusiness.Implementation
{
    public class ExcelService : IExcelService
    {
        public async Task<List<T>> ReaderExcel<T>(
            Stream stream,
            Dictionary<string, string> columns
        ) where T : new()
        {
            var resultado = new List<T>();

            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);

            var headerRow = worksheet.FirstRowUsed();
            var headers = headerRow.Cells()
                .ToDictionary(
                    c => c.GetString().Trim(),
                    c => c.Address.ColumnNumber
                );

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                var item = new T();
                var props = typeof(T).GetProperties();

                foreach (var map in columns)
                {
                    var nombreColumnaExcel = map.Key;
                    var nombrePropiedad = map.Value;

                    if (!headers.ContainsKey(nombreColumnaExcel))
                        continue;

                    var colIndex = headers[nombreColumnaExcel];
                    var cellValue = row.Cell(colIndex).Value;

                    var prop = props.FirstOrDefault(p =>
                        p.Name.Equals(nombrePropiedad, StringComparison.OrdinalIgnoreCase));

                    if (prop == null || cellValue.IsBlank)
                        continue;

                    var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                    try
                    {
                        var getValueMethod = typeof(IXLCell).GetMethod("GetValue", Type.EmptyTypes);
                        object valorConvertido;
                        if(getValueMethod != null)
                        {
                            var genericGetValue = getValueMethod.MakeGenericMethod(targetType);
                            valorConvertido = genericGetValue.Invoke(row.Cell(colIndex), null);
                        }
                        else
                        {
                            valorConvertido = Convert.ChangeType(cellValue, targetType);
                        }

                        prop.SetValue(item, valorConvertido);
                    }
                    catch
                    {
                        // opcional: log de error por columna
                    }
                }

                resultado.Add(item);
            }

            return resultado;
        }
    }
}
