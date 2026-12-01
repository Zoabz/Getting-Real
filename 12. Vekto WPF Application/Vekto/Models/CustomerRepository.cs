using System.IO;

namespace Vekto.Models
{
    public class CustomerRepository
    {
        private string fileName = "Customer.csv";
        private List<Customer> customers = new List<Customer>();

        public CustomerRepository()
        {
            Load();
        }

        private void Load()
        {
            if (!File.Exists(fileName))
                return;

            using (StreamReader sr = new StreamReader(fileName))
            {
                string? line = sr.ReadLine();

                while (line != null)
                {
                    string[] parts = line.Split(',');
                    if (parts.Length == 2)
                        customers.Add(new Customer(parts[0], parts[1]));

                    line = sr.ReadLine();
                }
            }
        }

        private void Save()
        {
            using (StreamWriter sw = new StreamWriter(fileName))
            {
                foreach (Customer c in customers)
                    sw.WriteLine(c.Name + "," + c.PhoneNumber);
            }
        }

        public void Add(Customer customer)
        {
            customers.Add(customer);
            Save();
        }

        public Customer? Get(string phoneNumber)
        {
            foreach (Customer c in customers)
            {
                if (c.PhoneNumber == phoneNumber)
                    return c;
            }
            return null;
        }

        public List<Customer> GetAll()
        {
            return customers;
        }
    }
}
