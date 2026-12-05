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
    public partial class FormGenreEdit : Form
    {
        private readonly IGenreRepository _genreRepository;
        private int? _genreId;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var genre = _genreRepository.ReadGenreById(value);
                    if (genre == null)
                    {
                        throw new InvalidDataException(nameof(genre));
                    }

                    textBoxName.Text = genre.Name;
                    _genreId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        public FormGenreEdit(IGenreRepository genreRepository)
        {
            InitializeComponent();
            _genreRepository = genreRepository ?? throw new ArgumentNullException(nameof(genreRepository));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxName.Text))
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                if (_genreId.HasValue)
                {

                    _genreRepository.UpdateGenre(CreateGenre(_genreId.Value));
                }
                else
                {
                    _genreRepository.CreateGenre(CreateGenre(0));
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();

        private Genre CreateGenre(int id) => Genre.CreateEntity(id, textBoxName.Text);
    }
}
