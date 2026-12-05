using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace RentalOfAudioandVideoProducts.Builders
{
    internal class WordBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;
        private readonly Body _body;

        public WordBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));
            if (File.Exists(filePath))
                File.Delete(filePath);

            _filePath = filePath;
            _document = new Document();
            _body = _document.AppendChild(new Body());
        }

        public WordBuilder AddHeader(string header)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new RunProperties(new Bold(), new FontSize { Val = "32" }));
            run.AppendChild(new Text(header));
            return this;
        }

        public WordBuilder AddParagraph(string text)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new Text(text));
            return this;
        }

        public WordBuilder AddTable(int[] widths, List<string[]> data)
        {
            if (data == null || data.Count == 0) return this;

            var table = new Table();
            table.AppendChild(new TableProperties(
                new TableWidth { Width = "100%", Type = TableWidthUnitValues.Pct },
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 12 },
                    new BottomBorder { Val = BorderValues.Single, Size = 12 },
                    new LeftBorder { Val = BorderValues.Single, Size = 12 },
                    new RightBorder { Val = BorderValues.Single, Size = 12 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 12 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 12 }
                )
            ));

            var headerRow = new TableRow();
            for (int i = 0; i < widths.Length; i++)
            {
                headerRow.Append(new TableCell(new Paragraph(new Run(new RunProperties(new Bold()), new Text(data.First()[i])))));
            }
            table.Append(headerRow);

            var rows = data.Skip(1).Select(rowData =>
            {
                var row = new TableRow();
                foreach (var cellText in rowData)
                    row.Append(new TableCell(new Paragraph(new Run(new Text(cellText)))));
                return row;
            });
            table.Append(rows);
            _body.Append(table);
            return this;
        }

        public void Build()
        {
            using var wordDocument = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = _document;
        }
    }
}
