using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace RentalOfAudioandVideoProducts.Builders
{
    internal class ExcelBuilder
    {
        private readonly string _filePath;
        private readonly SheetData _sheetData;
        private readonly MergeCells _mergeCells;
        private readonly Columns _columns;
        private uint _rowIndex = 1;

        private const uint StyleNormal = 0;
        private const uint StyleBold = 1;

        public ExcelBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));
            if (File.Exists(filePath))
                File.Delete(filePath);

            _filePath = filePath;
            _sheetData = new SheetData();
            _mergeCells = new MergeCells();
            _columns = new Columns();
        }

        public ExcelBuilder AddHeader(string header, int startIndex, int count)
        {
            CreateCell(startIndex, _rowIndex, header, StyleBold);
            for (int i = startIndex + 1; i < startIndex + count; i++)
                CreateCell(i, _rowIndex, "", StyleBold);

            _mergeCells.Append(new MergeCell
            {
                Reference = new StringValue($"{GetColumnName(startIndex)}{_rowIndex}:{GetColumnName(startIndex + count - 1)}{_rowIndex}")
            });
            _rowIndex++;
            return this;
        }

        public ExcelBuilder AddParagraph(string text, int columnIndex)
        {
            CreateCell(columnIndex, _rowIndex++, text, StyleNormal);
            return this;
        }

        public ExcelBuilder AddTable(int[] widths, List<string[]> data)
        {
            if (widths == null || widths.Length == 0)
                throw new ArgumentNullException(nameof(widths));
            if (data == null || data.Count == 0)
                throw new ArgumentNullException(nameof(data));
            if (data.Any(x => x.Length != widths.Length))
                throw new InvalidOperationException("Количество колонок не совпадает с количеством данных.");

            uint colCounter = 1;
            _columns.Append(widths.Select(w => new Column
            {
                Min = colCounter,
                Max = colCounter++,
                Width = w,
                CustomWidth = true
            }));

            for (int i = 0; i < data.First().Length; i++)
            {
                CreateCell(i, _rowIndex, data.First()[i], StyleBold);
            }
            _rowIndex++;

            var rows = data.Skip(1).ToList();
            for (int r = 0; r < rows.Count - 1; r++)
            {
                for (int c = 0; c < rows[r].Length; c++)
                {
                    CreateCell(c, _rowIndex, rows[r][c], StyleNormal);
                }
                _rowIndex++;
            }

            if (rows.Count > 0)
            {
                var lastRow = rows.Last();
                for (int c = 0; c < lastRow.Length; c++)
                {
                    CreateCell(c, _rowIndex, lastRow[c], StyleBold);
                }
                _rowIndex++;
            }

            return this;
        }

        public void Build()
        {
            using var spreadsheetDocument = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = spreadsheetDocument.AddWorkbookPart();

            GenerateStyles(workbookPart);

            workbookPart.Workbook = new Workbook();
            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            worksheetPart.Worksheet = new Worksheet();

            if (_columns.HasChildren)
                worksheetPart.Worksheet.Append(_columns);

            worksheetPart.Worksheet.Append(_sheetData);

            if (_mergeCells.HasChildren)
                worksheetPart.Worksheet.InsertAfter(_mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

            var sheets = spreadsheetDocument.WorkbookPart!.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });
        }

        private void CreateCell(int columnIndex, uint rowIndex, string text, uint styleIndex)
        {
            var columnName = GetColumnName(columnIndex);
            var cellReference = columnName + rowIndex;

            var row = _sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex == rowIndex);
            if (row == null)
            {
                row = new Row { RowIndex = rowIndex };
                _sheetData.Append(row);
            }

            var cell = new Cell
            {
                CellReference = cellReference,
                DataType = CellValues.String,
                StyleIndex = styleIndex
            };
            cell.CellValue = new CellValue(text);
            row.Append(cell);
        }

        private static void GenerateStyles(WorkbookPart workbookPart)
        {
            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = new Stylesheet();

            var fonts = new Fonts();

            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font(
                new FontSize { Val = 11 },
                new FontName { Val = "Calibri" }
            ));

            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font(
                new FontSize { Val = 11 },
                new FontName { Val = "Calibri" },
                new Bold()
            ));
            stylesPart.Stylesheet.Append(fonts);

            var fills = new Fills();
            fills.Append(new Fill(new PatternFill { PatternType = PatternValues.None }));
            stylesPart.Stylesheet.Append(fills);

            var borders = new Borders();
            borders.Append(new Border(
                new LeftBorder(), new RightBorder(), new TopBorder(), new BottomBorder(), new DiagonalBorder()
            ));
            stylesPart.Stylesheet.Append(borders);


            var cellFormats = new CellFormats();

            cellFormats.Append(new CellFormat { FontId = 0, FillId = 0, BorderId = 0 });

            cellFormats.Append(new CellFormat { FontId = 1, FillId = 0, BorderId = 0 });

            cellFormats.Append(new CellFormat
            {
                FontId = 0,
                FillId = 0,
                BorderId = 0,
                Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center }
            });

            stylesPart.Stylesheet.Append(cellFormats);

            stylesPart.Stylesheet.Save();
        }

        private static string GetColumnName(int columnNumber)
        {
            columnNumber += 1;
            int dividend = columnNumber;
            string columnName = string.Empty;
            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }
    }
}
