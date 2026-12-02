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
    public partial class WordReportForm : Form
    {
        private readonly IUnityContainer _container;

        public WordReportForm(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!checkBoxGenres.Checked && !checkBoxPerformers.Checked
                    && !checkBoxActors.Checked && !checkBoxSellers.Checked
                    && !checkBoxCustomers.Checked && !checkBoxProducts.Checked
                    && !checkBoxRentalItems.Checked)
                {
                    throw new Exception("Не выбран ни один справочник для выгрузки!");
                }

                var sfd = new SaveFileDialog { Filter = "Word Files|*.docx" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var report = _container.Resolve<WordDirectoryReport>();

                if (report.CreateDoc(sfd.FileName,
                    checkBoxGenres.Checked,
                    checkBoxPerformers.Checked,
                    checkBoxActors.Checked,
                    checkBoxSellers.Checked,
                    checkBoxCustomers.Checked,
                    checkBoxProducts.Checked,
                    checkBoxRentalItems.Checked))
                {
                    MessageBox.Show("Отчет сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Возникли ошибки при формировании. Подробности в логах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
