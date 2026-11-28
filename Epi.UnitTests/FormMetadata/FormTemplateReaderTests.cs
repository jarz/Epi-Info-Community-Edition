using System;
using System.Collections.Generic;
using Epi.Windows.MakeView.Excel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Epi.UnitTests.FormMetadata
{
    [TestClass]
    public class FormTemplateReaderTests
    {
        [TestMethod]
        public void Read_UsesWorkbookAbstractionForFormTextAndNamedLists()
        {
            using (MemoryWorkbook workbook = new MemoryWorkbook(2))
            {
                workbook.SetRow(1, "Header must not become a card");
                workbook.SetRow(2, "00123", "Title", "Description", "Case number", "Dropdown",
                    "TRUE", "Answer choices", "Case_number = 1", "Next", "End", "7");
                workbook.Lists.Add("Answer choices", new List<string> { "1", "2" });

                List<Card> cards = FormTemplateReader.Read(workbook);

                Assert.AreEqual(1, cards.Count);
                Card card = cards[0];
                Assert.AreEqual("00123", card.Question, "Displayed text must not be converted to a number.");
                Assert.AreEqual("Title", card.Title);
                Assert.AreEqual("Description", card.Description);
                Assert.AreEqual("Case_number", card.Variable_Name);
                Assert.AreEqual(17, card.Question_Type);
                Assert.IsTrue(card.Required);
                CollectionAssert.AreEqual(new[] { "1", "2" }, card.List_Values);
                Assert.AreEqual("Case_number = 1", card.If_Condition);
                Assert.AreEqual("Next", card.Then_Question);
                Assert.AreEqual("End", card.Else_Question);
                Assert.AreEqual(7, card.PageId);
                Assert.AreEqual("Page 7", card.PageName);
            }
        }

        [TestMethod]
        public void Read_PreservesBlankRowsAndLegacyPageDefaults()
        {
            using (MemoryWorkbook workbook = new MemoryWorkbook(4))
            {
                workbook.SetRow(2, "Question", "", "", "Name", "Text");
                workbook.SetRow(4, "Question", "", "", "Name2", "Text", "", "", "", "", "", "invalid");

                List<Card> cards = FormTemplateReader.Read(workbook);

                Assert.AreEqual(3, cards.Count);
                Assert.AreEqual("Page 1", cards[0].PageName);
                Assert.IsNull(cards[1].Question);
                Assert.IsNull(cards[1].Title);
                Assert.IsNull(cards[1].List_Values);
                Assert.IsFalse(cards[1].Required);
                Assert.AreEqual("Page 2", cards[1].PageName);
                Assert.AreEqual(3, cards[2].PageId);
                Assert.AreEqual("Page 3", cards[2].PageName);
            }
        }

        [DataTestMethod]
        [DataRow("Text", 1)]
        [DataRow("Label", 2)]
        [DataRow("Numeric", 5)]
        [DataRow("Date", 7)]
        [DataRow("Time", 8)]
        [DataRow("Checkbox", 10)]
        [DataRow("Yes/No", 11)]
        [DataRow("Options", 12)]
        [DataRow("Dropdown", 17)]
        [DataRow("GPS", 31)]
        [DataRow("Unknown", 0)]
        [DataRow("", 0)]
        public void Read_PreservesFieldTypeMapping(string fieldType, int expected)
        {
            using (MemoryWorkbook workbook = new MemoryWorkbook(2))
            {
                workbook.SetRow(2, "Question", "", "", "Name", fieldType);
                Assert.AreEqual(expected, FormTemplateReader.Read(workbook)[0].Question_Type);
            }
        }

        [TestMethod]
        public void Read_RejectsInvalidRequiredValue()
        {
            using (MemoryWorkbook workbook = new MemoryWorkbook(2))
            {
                workbook.SetRow(2, "Question", "", "", "Name", "Text", "not a boolean");
                Assert.ThrowsException<FormatException>(() => FormTemplateReader.Read(workbook));
            }
        }

        [TestMethod]
        public void Read_DoesNotHideMissingListErrors()
        {
            using (MemoryWorkbook workbook = new MemoryWorkbook(2))
            {
                workbook.SetRow(2, "Question", "", "", "Name", "Dropdown", "", "Missing sheet");
                Assert.ThrowsException<KeyNotFoundException>(() => FormTemplateReader.Read(workbook));
            }
        }

        private sealed class MemoryWorkbook : IFormTemplateWorkbook
        {
            private readonly Dictionary<int, string[]> rows = new Dictionary<int, string[]>();
            public readonly Dictionary<string, List<string>> Lists = new Dictionary<string, List<string>>();

            public MemoryWorkbook(int rowCount)
            {
                RowCount = rowCount;
            }

            public int RowCount { get; private set; }

            public void SetRow(int row, params string[] cells)
            {
                rows.Add(row, cells);
            }

            public string GetCellText(int row, int column)
            {
                string[] cells;
                return rows.TryGetValue(row, out cells) && column <= cells.Length ? cells[column - 1] : "";
            }

            public List<string> ReadList(string sheetName)
            {
                return Lists[sheetName];
            }

            public void Dispose()
            {
            }
        }
    }
}
