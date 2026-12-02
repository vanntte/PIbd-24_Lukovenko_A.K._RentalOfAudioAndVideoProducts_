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
    public partial class FormRentalItemEdit : Form
    {
        private readonly IRentalItemRepository _rentalItemRepository;
        private readonly IRentalRepository _rentalRepository;
        private readonly IProductRepository _productRepository;
        private int? _rentalItemId;

        public FormRentalItemEdit(
            IRentalItemRepository rentalItemRepository,
            IRentalRepository rentalRepository,
            IProductRepository productRepository)
        {
            InitializeComponent();
            _rentalItemRepository = rentalItemRepository ?? throw new ArgumentNullException(nameof(rentalItemRepository));
            _rentalRepository = rentalRepository ?? throw new ArgumentNullException(nameof(rentalRepository));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));

            comboBoxRental.DataSource = _rentalRepository.ReadRentals();
            comboBoxRental.DisplayMember = "Id";
            comboBoxRental.ValueMember = "Id";

            comboBoxProduct.DataSource = _productRepository.ReadProducts();
            comboBoxProduct.DisplayMember = "Title";
            comboBoxProduct.ValueMember = "Id";
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var item = _rentalItemRepository.ReadRentalItemById(value);
                    if (item == null)
                    {
                        throw new InvalidDataException(nameof(item));
                    }

                    comboBoxRental.SelectedValue = item.RentalId;
                    comboBoxProduct.SelectedValue = item.ProductId;
                    numericUpDownQuantity.Value = item.Quantity;
                    numericUpDownPrice.Value = item.PriceAtRental;
                    _rentalItemId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxRental.SelectedIndex < 0 || comboBoxProduct.SelectedIndex < 0)
                {
                    throw new Exception("Выберите аренду и продукт!");
                }

                var item = RentalItem.CreateElement(
                    _rentalItemId ?? 0,
                    (int)comboBoxProduct.SelectedValue!,
                    (int)numericUpDownQuantity.Value,
                    numericUpDownPrice.Value);

                item.RentalId = (int)comboBoxRental.SelectedValue!;

                if (_rentalItemId.HasValue)
                {
                    _rentalItemRepository.UpdateRentalItem(item);
                }
                else
                {
                    _rentalItemRepository.CreateRentalItem(item);
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();
    }
}
