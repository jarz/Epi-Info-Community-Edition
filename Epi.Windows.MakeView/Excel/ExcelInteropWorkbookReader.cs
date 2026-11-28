using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OfficeExcel = Microsoft.Office.Interop.Excel;

namespace Epi.Windows.MakeView.Excel
{
    public sealed class ExcelInteropWorkbookReader : IFormTemplateWorkbookReader
    {
        public IFormTemplateWorkbook Open(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                throw new ArgumentException("A workbook file name is required.", "fileName");
            }

            return new InteropWorkbook(fileName);
        }

        private sealed class InteropWorkbook : IFormTemplateWorkbook
        {
            private OfficeExcel.Application application;
            private OfficeExcel.Workbook workbook;
            private OfficeExcel.Worksheet worksheet;
            private readonly int rowCount;
            private bool disposed;

            public InteropWorkbook(string fileName)
            {
                try
                {
                    application = new OfficeExcel.Application();
                    OfficeExcel.Workbooks workbooks = application.Workbooks;
                    try
                    {
                        workbook = workbooks.Open(fileName);
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(workbooks);
                    }

                    worksheet = GetWorksheet(1);
                    OfficeExcel.Range usedRange = worksheet.UsedRange;
                    try
                    {
                        OfficeExcel.Range rows = usedRange.Rows;
                        try
                        {
                            rowCount = rows.Count;
                        }
                        finally
                        {
                            Marshal.ReleaseComObject(rows);
                        }
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(usedRange);
                    }
                }
                catch
                {
                    Dispose();
                    throw;
                }
            }

            public int RowCount
            {
                get
                {
                    ThrowIfDisposed();
                    return rowCount;
                }
            }

            public string GetCellText(int row, int column)
            {
                ThrowIfDisposed();
                if (row < 1) throw new ArgumentOutOfRangeException("row");
                if (column < 1) throw new ArgumentOutOfRangeException("column");

                OfficeExcel.Range cells = worksheet.Cells;
                try
                {
                    OfficeExcel.Range cell = (OfficeExcel.Range)cells[row, column];
                    try
                    {
                        return Convert.ToString(cell.Text);
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(cell);
                    }
                }
                finally
                {
                    Marshal.ReleaseComObject(cells);
                }
            }

            public List<string> ReadList(string sheetName)
            {
                ThrowIfDisposed();
                OfficeExcel.Worksheet listSheet = GetWorksheet(sheetName);
                try
                {
                    OfficeExcel.Range usedRange = listSheet.UsedRange;
                    try
                    {
                        object values = usedRange.get_Value(OfficeExcel.XlRangeValueDataType.xlRangeValueDefault);
                        object[,] rows = values as object[,];
                        List<string> result = new List<string>();
                        if (rows == null)
                        {
                            // Excel returns a scalar for a single-cell used range.
                            AddListValue(result, values);
                        }
                        else
                        {
                            for (int row = rows.GetLowerBound(0); row <= rows.GetUpperBound(0); row++)
                            {
                                AddListValue(result, rows[row, rows.GetLowerBound(1)]);
                            }
                        }
                        return result;
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(usedRange);
                    }
                }
                finally
                {
                    Marshal.ReleaseComObject(listSheet);
                }
            }

            private static void AddListValue(List<string> result, object value)
            {
                string text = Convert.ToString(value);
                if (!string.IsNullOrEmpty(text))
                {
                    result.Add(text);
                }
            }

            private OfficeExcel.Worksheet GetWorksheet(object index)
            {
                OfficeExcel.Sheets sheets = workbook.Sheets;
                try
                {
                    return (OfficeExcel.Worksheet)sheets.get_Item(index);
                }
                finally
                {
                    Marshal.ReleaseComObject(sheets);
                }
            }

            private void ThrowIfDisposed()
            {
                if (disposed) throw new ObjectDisposedException("InteropWorkbook");
            }

            public void Dispose()
            {
                if (disposed) return;
                disposed = true;

                try
                {
                    if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                }
                finally
                {
                    try
                    {
                        if (workbook != null)
                        {
                            try
                            {
                                workbook.Close(false);
                            }
                            finally
                            {
                                Marshal.ReleaseComObject(workbook);
                            }
                        }
                    }
                    finally
                    {
                        if (application != null)
                        {
                            try
                            {
                                application.Quit();
                            }
                            finally
                            {
                                Marshal.ReleaseComObject(application);
                            }
                        }
                    }
                }
            }
        }
    }
}
