using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using LayerEntity;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerBusiness.Utils
{
    public static class QuotationReportBuilder
    {
        public static XLWorkbook Build(Venta venta, Negocio negocio, Cliente cliente)
        {
            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Cotizacion");

            var cultura = new CultureInfo("es-NI");

            /* title */
            ws.Range("A2:K2").Merge();
            ws.Cell("A2").Value = "COTIZACIÓN";
            ws.Cell("A2").Style.Font.Bold = true;
            ws.Cell("A2").Style.Font.FontSize = 16;
            ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            string path = negocio.UrlLogo;
            var exitsPath = File.Exists(path);

            /* logo negocio */
            ws.Range("A4:D9").Merge();
            if (exitsPath)
            {
                (double heigth, double width) estimatedSize = CalculateCellSize(ws.Range("A4:D9"));
                int maxWidth = (int)(estimatedSize.width * 7);
                int maxHeight = (int)(estimatedSize.heigth * 1.15);
                ws.AddPicture(path)
                    .MoveTo(ws.Cell("A4"))
                    .WithSize(maxWidth, maxHeight);
            }


            /* datos cliente */
            ws.Range("F4:F7").Style.Font.Bold = true;
            ws.Cell("F4").Value = "CLIENTE: " + cliente.Nombre;
            ws.Cell("F5").Value = "DIRECCION: " + cliente.Direccion;
            ws.Cell("F6").Value = "RUC: " + cliente.Documento;
            ws.Cell("F7").Value = "CONTACTO: " + cliente.Telefono;
            //border para datos cliente
            ws.Range("F4:K9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            /* datos negocio */
            ws.Cell("A10").Value = negocio.Nombre;
            ws.Cell("A11").Value = negocio.NumeroDocumento;
            ws.Cell("A12").Value = negocio.Direccion;
            ws.Cell("A13").Value = "TEL: " + negocio.Telefono;

            /* border para numero cotización y fecha */
            //column
            ws.Range("F11:H11").Merge().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range("F11:H11").Merge().Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Range("F11:H11").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell("F11").Value = "FECHA";

            ws.Range("I11:K11").Merge().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range("I11:K11").Merge().Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Range("I11:K11").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell("I11").Value = "NUMERO DE PREFORMA";

            //value
            ws.Range("F12:H13").Merge().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range("F12:H13").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("F12:H13").Merge().Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            ws.Range("I12:K13").Merge().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range("I12:K13").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("I12:K13").Merge().Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            ws.Cell("F12").Value = DateTime.Now.ToString("yyyy/mm/dd hh:mm");
            ws.Cell("I12").Value = "";


            /* table */
            // columns
            var detailsSale = venta.DetalleVenta;
            ws.Range("A16:B17").Merge().Style.Fill.BackgroundColor = XLColor.LightGray; // item
            ws.Range("A16:B17").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("A16:B17").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell("A16").Value = "ITEM";

            ws.Range("C16:H17").Merge().Style.Fill.BackgroundColor = XLColor.LightGray; // concepto
            ws.Range("C16:H17").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("C16:H17").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell("C16").Value = "CONCEPTO";

            ws.Range("I16:I17").Merge().Style.Fill.BackgroundColor = XLColor.LightGray; // cantidad
            ws.Range("I16:I17").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("I16:I17").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell("I16").Value = "CANTIDAD";

            ws.Range("J16:J17").Merge().Style.Fill.BackgroundColor = XLColor.LightGray; // precio
            ws.Range("J16:J17").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("J16:J17").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell("J16").Value = "PRECIO";

            ws.Range("K16:K17").Merge().Style.Fill.BackgroundColor = XLColor.LightGray; // total
            ws.Range("K16:K17").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("K16:K17").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell("K16").Value = "TOTAL";


            //values
            int currentRow = 18;
            int i = 0;
            foreach (var item in detailsSale.ToList())
            {
                // hacer merge de las celdas de item y concepto

                ws.Range($"A{currentRow}:B{currentRow}").Merge();
                ws.Range($"A{currentRow}:B{currentRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell($"A{currentRow}").Value = i + 1;

                ws.Range($"C{currentRow}:H{currentRow}").Merge();
                ws.Range($"C{currentRow}:H{currentRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                ws.Cell($"C{currentRow}").Value = item.DescripcionProducto;

                ws.Range($"I{currentRow}:I{currentRow}").Merge();
                ws.Range($"I{currentRow}:I{currentRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell($"I{currentRow}").Value = item.Cantidad;

                ws.Range($"J{currentRow}:J{currentRow}").Merge();
                ws.Range($"J{currentRow}:J{currentRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell($"J{currentRow}").Value = item.Precio;
                ws.Cell($"J{currentRow}").Style.NumberFormat.Format = cultura.NumberFormat.CurrencySymbol + "#,##0.00";

                ws.Range($"K{currentRow}:K{currentRow}").Merge();
                ws.Range($"K{currentRow}:K{currentRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell($"K{currentRow}").Value = item.Cantidad * item.Precio;
                ws.Cell($"K{currentRow}").Style.NumberFormat.Format = cultura.NumberFormat.CurrencySymbol + "#,##0.00";

                currentRow++;
            }

            ws.Cell($"K{currentRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell($"K{currentRow}").Style.NumberFormat.Format = cultura.NumberFormat.CurrencySymbol + "#,##0.00";
            ws.Cell($"K{currentRow}").Value = detailsSale.Sum(d => d.Cantidad * d.Precio);


            ws.Range($"A{currentRow}:B{currentRow}").Merge();
            ws.Range($"C{currentRow}:H{currentRow}").Merge();
            ws.Range($"I{currentRow}:I{currentRow}").Merge();
            ws.Range($"J{currentRow}:J{currentRow}").Merge();
            ws.Range($"K{currentRow}:K{currentRow}").Merge();

            // agregar bordes a celda de la tabla
            ws.Range($"A16:K{currentRow}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range($"A16:K{currentRow}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            currentRow = currentRow + 1;
            var lastRow = currentRow;

            // condiciones de pago
            ws.Cell($"C{lastRow + 2}").Value = "Oferta valida por 30 dias";
            ws.Cell($"C{lastRow + 3}").Value = "Tiempo de entrega: 6 Semanas";

            /* subtotal */
            //column
            ws.Range($"I{lastRow + 2}:J{lastRow + 2}").Merge().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Cell($"I{lastRow + 2}").Style.Font.Bold = true;
            ws.Cell($"I{lastRow + 2}").Value = "SUB TOTAL";
            ws.Range($"I{lastRow + 2}:J{lastRow + 2}").Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Range($"I{lastRow + 2}:J{lastRow + 2}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            //value
            ws.Cell($"k{lastRow + 2}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Cell($"K{lastRow + 2}").Value = venta.SubTotal;
            ws.Cell($"K{lastRow + 2}").Style.NumberFormat.Format = cultura.NumberFormat.CurrencySymbol + "#,##0.00";

            /* impuesto */
            // column
            ws.Range($"I{lastRow + 4}:J{lastRow + 4}").Merge().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Cell($"I{lastRow + 4}").Style.Font.Bold = true;
            ws.Cell($"I{lastRow + 4}").Value = "IVA 15%";
            ws.Range($"I{lastRow + 4}:J{lastRow + 4}").Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Range($"I{lastRow + 4}:J{lastRow + 4}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            //value
            ws.Cell($"k{lastRow + 4}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Cell($"K{lastRow + 4}").Value = venta.ImpuestoTotal;
            ws.Cell($"K{lastRow + 4}").Style.NumberFormat.Format = cultura.NumberFormat.CurrencySymbol + "#,##0.00";


            /* total */
            // column
            ws.Range($"G{lastRow + 6}:I{lastRow + 8}").Merge().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range($"G{lastRow + 6}:I{lastRow + 8}").Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Range($"G{lastRow + 6}:I{lastRow + 8}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range($"G{lastRow + 6}:I{lastRow + 8}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell($"G{lastRow + 6}").Style.Font.Bold = true;
            ws.Cell($"G{lastRow + 6}").Value = "TOTAL COTIZACIÓN";
            //value
            ws.Range($"J{lastRow + 6}:K{lastRow + 8}").Merge().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range($"J{lastRow + 6}:K{lastRow + 8}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range($"J{lastRow + 6}:K{lastRow + 8}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell($"J{lastRow + 6}").Value = venta.Total;
            ws.Cell($"J{lastRow + 6}").Style.NumberFormat.Format = cultura.NumberFormat.CurrencySymbol + "#,##0.00";



            /* condiciones */
            //column
            ws.Range($"A{lastRow + 10}:C{lastRow + 10}").Merge().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range($"A{lastRow + 10}:C{lastRow + 10}").Style.Fill.BackgroundColor = XLColor.LightGray;
            //value
            ws.Cell($"A{lastRow + 10}").Style.Font.Bold = true;
            ws.Cell($"A{lastRow + 10}").Value = "CONDICIONES DE PAGO";
            ws.Cell($"D{lastRow + 10}").Value = "50% Anticipo 50% contra entrega";
            ws.Cell($"D{lastRow + 11}").Value = "Realizar Cheque a nombre de " + negocio.Nombre;
            ws.Cell($"D{lastRow + 12}").Value = "Se nos retiene el 2% de IR y 1% de IMI";


            /* fima */
            //column
            ws.Range($"F{lastRow + 18}:I{lastRow + 18}").Merge().Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            ws.Range($"F{lastRow + 19}:I{lastRow + 19}").Merge();
            ws.Range($"F{lastRow + 20}:I{lastRow + 20}").Merge();
            //value
            ws.Cell($"F{lastRow + 19}").Value = negocio.Responsable;
            ws.Cell($"F{lastRow + 19}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            
            ws.Cell($"F{lastRow + 20}").Value = negocio.Nombre;
            ws.Cell($"F{lastRow + 20}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            return wb;
        }

        private static (double alto, double ancho) CalculateCellSize(IXLRange range)
        {
            double width = 0;
            double height = 0;

            foreach (var col in range.Columns())
            {
                width += col.WorksheetColumn().Width;
            }
            foreach (var row in range.Rows())
            {
                height += row.WorksheetRow().Height;
            }
            return (height, width);
        }
    }
}


