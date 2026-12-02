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
    public partial class FormSellerEdit : Form
    {
        private readonly ISellerRepository _sellerRepository;
        private int? _sellerId;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var seller = _sellerRepository.ReadSellerById(value);
                    if (seller == null)
                    {
                        throw new InvalidDataException(nameof(seller));
                    }

                    TextBoxName.Text = seller.Name;
                    _sellerId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        public FormSellerEdit(ISellerRepository sellerRepository)
        {
            InitializeComponent();
            _sellerRepository = sellerRepository ?? throw new ArgumentNullException(nameof(sellerRepository));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TextBoxName.Text))
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                if (_sellerId.HasValue)
                {
                    _sellerRepository.UpdateSeller(CreateSeller(_sellerId.Value));
                }
                else
                {
                    _sellerRepository.CreateSeller(CreateSeller(0));
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();

        private Seller CreateSeller(int id) => Seller.CreateEntity(id, TextBoxName.Text);
    }
}
