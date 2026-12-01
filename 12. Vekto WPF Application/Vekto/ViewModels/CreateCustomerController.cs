using System.Collections.ObjectModel;
using Vekto.Models;

namespace Vekto.ViewModels
{
    public class CreateCustomerController
    {
        private CustomerRepository customerRepository = new CustomerRepository();

        // Listen, som ListBox'en er bundet til (ItemsSource="{Binding Customers}")
        public ObservableCollection<Customer> Customers { get; }

        public CreateCustomerController()
        {
            Customers = new ObservableCollection<Customer>(customerRepository.GetAll());
        }

        public Customer CreateCustomer(string name, string phoneNumber)
        {
            name = name.Trim();
            phoneNumber = phoneNumber.Trim();

            if (name == "" || phoneNumber == "")
                throw new Exception("Udfyld navn og telefonnummer.");

            if (name.Contains(',') || phoneNumber.Contains(','))
                throw new Exception("Navn og telefonnummer må ikke indeholde komma.");

            if (customerRepository.Get(phoneNumber) != null)
                throw new Exception("Telefonnummer " + phoneNumber + " findes allerede. Indtast et andet telefonnummer.");

            Customer customer = new Customer(name, phoneNumber);
            customerRepository.Add(customer);
            Customers.Add(customer); // ListBox'en opdateres selv
            return customer;
        }
    }
}
