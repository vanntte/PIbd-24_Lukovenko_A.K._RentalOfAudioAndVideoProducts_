using RentalOfAudioandVideoProducts.Entities;
using RentalOfAudioandVideoProducts.Entities.Enums;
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
    public partial class FormProductEdit : Form
    {
        private readonly IProductRepository _productRepository;
        private int? _productId;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var product = _productRepository.ReadProductById(value);
                    if (product == null)
                    {
                        throw new InvalidDataException(nameof(product));
                    }

                    textBoxTitle.Text = product.Title;
                    comboBoxType.SelectedItem = product.ProductType;
                    comboBoxGenre.SelectedValue = product.GenreId;
                    numericUpDownPrice.Value = product.RentalPrice;
                    numericUpDownQuantity.Value = product.Quantity;

                    foreach (MediaFormat elem in Enum.GetValues(typeof(MediaFormat)))
                    {
                        if ((elem & product.MediaFormat) != 0)
                        {
                            checkedListBoxFormat.SetItemChecked(checkedListBoxFormat.Items.IndexOf(elem), true);
                        }
                    }

                    _productId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        public FormProductEdit(IProductRepository productRepository, IGenreRepository genreRepository)
        {
            InitializeComponent();
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));

            comboBoxType.DataSource = Enum.GetValues(typeof(ProductType));

            foreach (var elem in Enum.GetValues(typeof(MediaFormat)))
            {
                checkedListBoxFormat.Items.Add(elem);
            }

            comboBoxGenre.DataSource = genreRepository.ReadGenres();
            comboBoxGenre.DisplayMember = "Name";
            comboBoxGenre.ValueMember = "Id";
        }


        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxTitle.Text))
                {
                    throw new Exception("Введите название продукции!");
                }

                if (comboBoxGenre.SelectedIndex < 0)
                {
                    throw new Exception("Выберите жанр!");
                }

                if (_productId.HasValue)
                {
                    _productRepository.UpdateProduct(CreateProduct(_productId.Value));
                }
                else
                {
                    _productRepository.CreateProduct(CreateProduct(0));
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();

        private Product CreateProduct(int id)
        {
            MediaFormat format = MediaFormat.None;
            foreach (var elem in checkedListBoxFormat.CheckedItems)
            {
                if (Enum.TryParse<MediaFormat>(elem.ToString(), out MediaFormat result))
                {
                    format |= result;
                }
            }

            return Product.CreateEntity(id,
                textBoxTitle.Text,
                (ProductType)comboBoxType.SelectedItem!,
                format,
                (int)comboBoxGenre.SelectedValue!,
                numericUpDownPrice.Value,
                (int)numericUpDownQuantity.Value);
        }
    }
}
