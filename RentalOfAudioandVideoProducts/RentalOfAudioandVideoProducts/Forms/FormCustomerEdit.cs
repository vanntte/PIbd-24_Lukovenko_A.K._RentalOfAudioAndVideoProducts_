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
    public partial class FormCustomerEdit : Form
    {
        private readonly ICustomerRepository _customerRepository;
        private int? _customerId;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var customer = _customerRepository.ReadCustomerById(value);
                    if (customer == null)
                    {
                        throw new InvalidDataException(nameof(customer));
                    }

                    textBoxName.Text = customer.Name;
                    textBoxPhone.Text = customer.Phone;
                    dateTimePickerRegistration.Value = customer.RegistrationDate;
                    _customerId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        public FormCustomerEdit(ICustomerRepository customerRepository)
        {
            InitializeComponent();
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxName.Text) ||
                    string.IsNullOrWhiteSpace(textBoxPhone.Text))
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                if (_customerId.HasValue)
                {
                    _customerRepository.UpdateCustomer(CreateCustomer(_customerId.Value));
                }
                else
                {
                    _customerRepository.CreateCustomer(CreateCustomer(0));
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();

        private Customer CreateCustomer(int id) => Customer.CreateEntity(id, textBoxName.Text, textBoxPhone.Text, dateTimePickerRegistration.Value, null, 0);
    }
}
