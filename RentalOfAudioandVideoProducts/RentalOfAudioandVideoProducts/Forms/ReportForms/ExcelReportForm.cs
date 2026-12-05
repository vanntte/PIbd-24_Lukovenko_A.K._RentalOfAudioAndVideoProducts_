using RentalOfAudioandVideoProducts.Reports;
using RentalOfAudioandVideoProducts.Repositories;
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
    public partial class ExcelReportForm : Form
    {
        private readonly IUnityContainer _container;

        public ExcelReportForm(IUnityContainer container, IProductRepository productRepo)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));

            comboBoxProduct.DataSource = productRepo.ReadProducts();
            comboBoxProduct.DisplayMember = "Title";
            comboBoxProduct.ValueMember = "Id";
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dateTimePickerStart.Value >= dateTimePickerEnd.Value)
                {
                    throw new Exception("Дата начала должна быть раньше даты окончания!");
                }

                var sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var report = _container.Resolve<ExcelOperationsReport>();
                int? productId = comboBoxProduct.SelectedValue as int?;

                if (report.CreateReport(sfd.FileName, dateTimePickerStart.Value, dateTimePickerEnd.Value, productId))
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
