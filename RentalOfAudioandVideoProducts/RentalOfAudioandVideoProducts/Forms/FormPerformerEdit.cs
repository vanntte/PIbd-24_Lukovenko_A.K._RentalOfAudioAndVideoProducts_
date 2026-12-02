using RentalOfAudioandVideoProducts.Entities;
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

namespace RentalOfAudioandVideoProducts.Forms
{
    public partial class FormPerformerEdit : Form
    {
        private readonly IPerformerRepository _performerRepository;
        private int? _performerId;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var performer = _performerRepository.ReadPerformerById(value);
                    if (performer == null)
                    {
                        throw new InvalidDataException(nameof(performer));
                    }

                    textBoxName.Text = performer.Name;
                    _performerId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        public FormPerformerEdit(IPerformerRepository performerRepository)
        {
            InitializeComponent();
            _performerRepository = performerRepository ?? throw new ArgumentNullException(nameof(performerRepository));
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();

        private Performer CreatePerformer(int id) => Performer.CreateEntity(id, textBoxName.Text);

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxName.Text))
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                if (_performerId.HasValue)
                {
                    _performerRepository.UpdatePerformer(CreatePerformer(_performerId.Value));
                }
                else
                {
                    _performerRepository.CreatePerformer(CreatePerformer(0));
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
