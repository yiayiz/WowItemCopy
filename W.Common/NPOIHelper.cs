using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace W.Common
{
    public static class NPOIHelper
    {
        /// <summary>
        /// 读取 Excel 第一个工作表为 DataTable（支持 .xls / .xlsx，扩展名不区分大小写）
        /// </summary>
        public static DataTable XlSToDataTable(string strFilePath, string strTableName, int iSheetIndex)
        {
            if (string.IsNullOrWhiteSpace(strFilePath))
                throw new ArgumentException("文件路径不能为空", nameof(strFilePath));
            if (!File.Exists(strFilePath))
                throw new FileNotFoundException("找不到 Excel 文件：" + strFilePath, strFilePath);

            var ext = Path.GetExtension(strFilePath).ToLowerInvariant();
            IWorkbook workbook;
            using (var file = new FileStream(strFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                if (ext == ".xls") workbook = new HSSFWorkbook(file);
                else if (ext == ".xlsx") workbook = new XSSFWorkbook(file);
                else throw new NotSupportedException("不支持的 Excel 格式：" + ext + "（仅支持 .xls / .xlsx）");
            }

            var dt = new DataTable();
            if (!string.IsNullOrEmpty(strTableName)) dt.TableName = strTableName;

            if (iSheetIndex < 0 || iSheetIndex >= workbook.NumberOfSheets)
                throw new InvalidOperationException($"Excel 文件没有第 {iSheetIndex + 1} 个工作表（共 {workbook.NumberOfSheets} 个）");

            var sheet = workbook.GetSheetAt(iSheetIndex);
            if (sheet == null || sheet.PhysicalNumberOfRows == 0)
                throw new InvalidOperationException("Excel 工作表为空");

            var headerRow = sheet.GetRow(sheet.FirstRowNum);
            if (headerRow == null || headerRow.LastCellNum <= 0)
                throw new InvalidOperationException("Excel 第一行没有表头");

            for (var c = 0; c < headerRow.LastCellNum; c++)
            {
                var cell = headerRow.GetCell(c);
                var name = cell == null ? "" : CellToString(cell).Trim();
                if (string.IsNullOrEmpty(name)) name = "Column" + (c + 1);
                var unique = name;
                var n = 1;
                while (dt.Columns.Contains(unique)) unique = name + "_" + (++n);
                dt.Columns.Add(unique, typeof(string));
            }

            for (var r = sheet.FirstRowNum + 1; r <= sheet.LastRowNum; r++)
            {
                var row = sheet.GetRow(r);
                if (row == null) continue;
                var values = new object[dt.Columns.Count];
                var hasValue = false;
                for (var c = 0; c < dt.Columns.Count; c++)
                {
                    var cell = row.GetCell(c);
                    var value = cell == null ? "" : CellToString(cell);
                    values[c] = value;
                    if (!string.IsNullOrWhiteSpace(value)) hasValue = true;
                }
                if (!hasValue) continue;
                dt.Rows.Add(values);
            }
            return dt;
        }

        private static string CellToString(ICell cell)
        {
            switch (cell.CellType)
            {
                case CellType.Boolean:
                    return cell.BooleanCellValue ? "1" : "0";
                case CellType.Error:
                    return ErrorEval.GetText(cell.ErrorCellValue);
                case CellType.Formula:
                    switch (cell.CachedFormulaResultType)
                    {
                        case CellType.Boolean:
                            return cell.BooleanCellValue ? "1" : "0";
                        case CellType.Error:
                            return ErrorEval.GetText(cell.ErrorCellValue);
                        case CellType.Numeric:
                            return DateUtil.IsCellDateFormatted(cell)
                                ? cell.DateCellValue.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                                : cell.NumericCellValue.ToString(CultureInfo.InvariantCulture);
                        case CellType.String:
                            return cell.StringCellValue ?? "";
                        default:
                            return "";
                    }
                case CellType.Numeric:
                    return DateUtil.IsCellDateFormatted(cell)
                        ? cell.DateCellValue.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                        : cell.NumericCellValue.ToString(CultureInfo.InvariantCulture);
                case CellType.String:
                    return cell.StringCellValue ?? "";
                default:
                    return "";
            }
        }
    }
}
