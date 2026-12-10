//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.IO;
//using System.Web;
//using OfficeOpenXml;
//using iTextSharp.text.pdf;
//using iTextSharp.text;
//using System.ComponentModel;

//namespace VoterLookUp.Utilities
//{
//    public class Utility
//    {
//        // Convert Get method List to DataTable
//        public DataTable ConvertListToDataTable<T>(IList<T> data) 
//        {
//            PropertyDescriptorCollection properties =
//            TypeDescriptor.GetProperties(typeof(T));
//            DataTable table = new DataTable();
//            foreach (PropertyDescriptor prop in properties)
//                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
//            foreach (T item in data)
//            {
//                DataRow row = table.NewRow();
//                foreach (PropertyDescriptor prop in properties)
//                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
//                table.Rows.Add(row);
//            }
//            return table;
//        }
       
//        // Generate the Excel        
//        public void ExportAllRecordstoExcel<T>(IList<T> reportList, HttpResponseBase response)
//        {
//            ExcelPackage excel = new ExcelPackage();
//            var workSheet = excel.Workbook.Worksheets.Add("BOESheet");
//            workSheet.Cells[1, 1].LoadFromCollection(reportList, true);
//            using (var memoryStream = new MemoryStream())
//            {               
//                response.ContentType =  "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
//                response.AddHeader("content-disposition", "attachment;  filename=BOEReport.xlsx");
//                excel.SaveAs(memoryStream);
//                memoryStream.WriteTo(response.OutputStream);
//                response.Flush();
//                response.End();
//            }
//        }

//        // Generate the PDFs 
//        public void Uti_ExportToPDF<T>(IList<T> reportList, HttpResponseBase Response)
//        {
//            DataTable dataTable = ConvertListToDataTable(reportList);

//            Document document = new Document(PageSize.A4, 25, 25, 25, 15);
//            PdfWriter writer = PdfWriter.GetInstance(document, Response.OutputStream);
//            document.Open();

//            PdfPTable table = new PdfPTable(dataTable.Columns.Count);
//            table.WidthPercentage = 100;

//            //Set columns names in the pdf file
//            for (int k = 0; k < dataTable.Columns.Count; k++)
//            {
//                PdfPCell cell = new PdfPCell(new Phrase(dataTable.Columns[k].ColumnName));

//                cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
//                cell.VerticalAlignment = PdfPCell.ALIGN_CENTER;
//                cell.BackgroundColor = new iTextSharp.text.BaseColor(51, 102, 102);
//                table.AddCell(cell);
//            }
//            //Add values of DataTable in pdf file
//            for (int i = 0; i < dataTable.Rows.Count; i++)
//            {
//                for (int j = 0; j < dataTable.Columns.Count; j++)
//                {
//                    PdfPCell cell = new PdfPCell(new Phrase(dataTable.Rows[i][j].ToString()));

//                    //Align the cell in the center
//                    cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
//                    cell.VerticalAlignment = PdfPCell.ALIGN_CENTER;
//                    table.AddCell(cell);
//                }
//            }

//            document.Add(table);
//            document.Close();

//            Response.Buffer = true;
//            Response.ContentType = "application/pdf";
//            Response.AddHeader("content-disposition", "attachment;filename=BOEPdfReport.pdf");
//            Response.Cache.SetCacheability(HttpCacheability.NoCache);
//            Response.Write(document);
//            Response.End();
//        }
//    }
//}