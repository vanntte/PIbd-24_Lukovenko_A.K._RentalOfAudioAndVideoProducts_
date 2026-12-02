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
    public partial class FormRentalEdit : Form
    {
        private readonly IRentalRepository _rentalRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ISellerRepository _sellerRepository;
        private readonly IProductRepository _productRepository;

        public FormRentalEdit(IRentalRepository rentalRepository, ICustomerRepository customerRepository, ISellerRepository sellerRepository, IProductRepository productRepository)
        {
            InitializeComponent();
            _rentalRepository = rentalRepository ?? throw new ArgumentNullException(nameof(rentalRepository));
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
            _sellerRepository = sellerRepository ?? throw new ArgumentNullException(nameof(sellerRepository));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));

            comboBoxCustomer.DataSource = _customerRepository.ReadCustomers();
            comboBoxCustomer.DisplayMember = "Name";
            comboBoxCustomer.ValueMember = "Id";

            comboBoxSeller.DataSource = _sellerRepository.ReadSellers();
            comboBoxSeller.DisplayMember = "Name";
            comboBoxSeller.ValueMember = "Id";

            ColumnProduct.DataSource = _productRepository.ReadProducts();
            ColumnProduct.DisplayMember = "Title";
            ColumnProduct.ValueMember = "Id";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxCustomer.SelectedIndex < 0 || comboBoxSeller.SelectedIndex < 0)
                {
                    throw new Exception("Выберите клиента и продавца!");
                }

                var rental = Rental.CreateOperation(0, (int)comboBoxCustomer.SelectedValue!, (int)comboBoxSeller.SelectedValue!, dateTimePickerReturnPlan.Value, "Active");

                var items = new List<RentalItem>();
                foreach (DataGridViewRow row in dataGridViewItems.Rows)
                {

                    if (row.Cells["ColumnProduct"].Value == null || row.Cells["ColumnQuantity"].Value == null)
                        continue;

                    int productId = Convert.ToInt32(row.Cells["ColumnProduct"].Value);
                    int quantity = Convert.ToInt32(row.Cells["ColumnQuantity"].Value);

                    var product = _productRepository.ReadProductById(productId);

                    items.Add(RentalItem.CreateElement(0, productId, quantity, product.RentalPrice));
                }

                if (items.Count == 0)
                {
                    throw new Exception("Добавьте хотя бы один диск в аренду!");
                }

                _rentalRepository.CreateRental(rental, items);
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
