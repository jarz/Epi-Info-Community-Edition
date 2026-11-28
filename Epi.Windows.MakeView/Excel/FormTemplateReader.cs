using System;
using System.Collections.Generic;

namespace Epi.Windows.MakeView.Excel
{
    public static class FormTemplateReader
    {
        public static List<Card> Read(IFormTemplateWorkbook workbook)
        {
            if (workbook == null) throw new ArgumentNullException("workbook");

            List<Card> cards = new List<Card>();
            for (int row = 2; row <= workbook.RowCount; row++)
            {
                Card card = new Card();
                card.Question = ReadOptionalText(workbook, row, 1);
                card.Title = ReadOptionalText(workbook, row, 2);
                card.Description = ReadOptionalText(workbook, row, 3);

                string variableName = ReadOptionalText(workbook, row, 4);
                if (variableName != null) card.Variable_Name = variableName.Replace(" ", "_");

                card.Question_Type = GetFieldType(ReadOptionalText(workbook, row, 5));
                string required = ReadOptionalText(workbook, row, 6);
                if (required != null) card.Required = bool.Parse(required);

                string listSheet = ReadOptionalText(workbook, row, 7);
                if (listSheet != null) card.List_Values = workbook.ReadList(listSheet);

                card.If_Condition = ReadOptionalText(workbook, row, 8);
                card.Then_Question = ReadOptionalText(workbook, row, 9);
                card.Else_Question = ReadOptionalText(workbook, row, 10);
                card.PageId = row - 1;
                string pageId = ReadOptionalText(workbook, row, 11);
                if (pageId != null)
                {
                    int parsedPageId = card.PageId;
                    Int32.TryParse(pageId, out parsedPageId);
                    card.PageId = parsedPageId;
                }
                card.PageName = "Page " + card.PageId;
                cards.Add(card);
            }
            return cards;
        }

        private static string ReadOptionalText(IFormTemplateWorkbook workbook, int row, int column)
        {
            string text = workbook.GetCellText(row, column);
            return string.IsNullOrEmpty(text) ? null : text;
        }

        private static int GetFieldType(string fieldType)
        {
            switch (fieldType)
            {
                case "Checkbox":
                    return (int)FieldType.Types.Checkbox;
                case "Text":
                    return (int)FieldType.Types.Text;
                case "Numeric":
                    return (int)FieldType.Types.Numeric;
                case "Yes/No":
                    return (int)FieldType.Types.YesNo;
                case "Options":
                    return (int)FieldType.Types.Options;
                case "Dropdown":
                    return (int)FieldType.Types.Dropdown;
                case "Date":
                    return (int)FieldType.Types.Date;
                case "Time":
                    return (int)FieldType.Types.Time;
                case "GPS":
                    return (int)FieldType.Types.GPS;
                case "Label":
                    return (int)FieldType.Types.Label;
                default:
                    return 0;
            }
        }
    }
}
