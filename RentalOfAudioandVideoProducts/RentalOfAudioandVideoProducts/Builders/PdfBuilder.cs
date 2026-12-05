using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MigraDocCore.Rendering;
using MigraDocCore.DocumentObjectModel;
using MigraDocCore.DocumentObjectModel.Shapes.Charts;

namespace RentalOfAudioandVideoProducts.Builders
{
    internal class PdfBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;

        public PdfBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentNullException(nameof(filePath));
            }

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            _filePath = filePath;
            _document = new Document();
            DefineStyles();
        }

        private void DefineStyles()
        {
            var style = _document.Styles["Normal"];
            style.Font.Name = "Arial";
        }

        public PdfBuilder AddHeader(string header)
        {
            var section = _document.AddSection();
            var paragraph = section.AddParagraph(header);
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Font.Size = 16;
            return this;
        }

        public PdfBuilder AddParagraph(string text)
        {
            _document.LastSection.AddParagraph(text);
            return this;
        }

        public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
        {
            if (data == null || data.Count == 0) return this;

            var chart = _document.LastSection.AddChart(ChartType.Pie2D);

            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(12);

            var series = chart.SeriesCollection.AddSeries();
            series.Add(data.Select(d => d.Value).ToArray());

            var xSeries = chart.XValues.AddXSeries();
            xSeries.Add(data.Select(d => d.Caption).ToArray());

            chart.DataLabel.Type = DataLabelType.Percent;
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;

            var titleParagraph = chart.TopArea.AddParagraph(title);
            titleParagraph.Format.Font.Bold = true;

            chart.TopArea.AddLegend();

            return this;
        }

        public void Build()
        {
            var renderer = new PdfDocumentRenderer(true) { Document = _document };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(_filePath);
        }
    }

}
