using System;
using System.Collections.Generic;

namespace Epi.Windows.MakeView.Excel
{
    public interface IFormTemplateWorkbookReader
    {
        IFormTemplateWorkbook Open(string fileName);
    }

    public interface IFormTemplateWorkbook : IDisposable
    {
        int RowCount { get; }

        // One-based cells on the first sheet, using displayed text (including number formatting).
        string GetCellText(int row, int column);

        // Nonempty values in the first used column of the named sheet, without display formatting.
        List<string> ReadList(string sheetName);
    }
}
