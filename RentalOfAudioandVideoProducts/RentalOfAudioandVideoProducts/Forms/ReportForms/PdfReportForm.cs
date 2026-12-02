using RentalOfAudioandVideoProducts.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Unity;

namespace RentalOfAudioandVideoProducts.Forms.ReportForms
{
    public partial class PdfReportForm : Form
    {
        private readonly IUnityContainer _container;
        public PdfReportForm(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                var sfd = new SaveFileDialog { Filter = "PDF Files|*.pdf" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var report = _container.Resolve<PdfChartReport>();
                if (report.CreateChart(sfd.FileName, dateTimePickerDate.Value))
                {
                    MessageBox.Show("Отчет сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Возникли ошибки. Подробности в логах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
