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
    public partial class FormActorEdit : Form
    {
        private readonly IActorRepository _actorRepository;
        private int? _actorId;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var actor = _actorRepository.ReadActorById(value);
                    if (actor == null)
                    {
                        throw new InvalidDataException(nameof(actor));
                    }

                    textBoxName.Text = actor.Name;
                    _actorId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        public FormActorEdit(IActorRepository actorRepository)
        {
            InitializeComponent();
            _actorRepository = actorRepository ?? throw new ArgumentNullException(nameof(actorRepository));
        }


        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxName.Text))
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                if (_actorId.HasValue)
                {
                    _actorRepository.UpdateActor(CreateActor(_actorId.Value));
                }
                else
                {
                    _actorRepository.CreateActor(CreateActor(0));
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();

        private Actor CreateActor(int id) => Actor.CreateEntity(id, textBoxName.Text);
    }
}
