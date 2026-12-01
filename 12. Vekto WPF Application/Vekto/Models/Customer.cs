namespace Vekto.Models
{
    public class Customer
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }

        public Customer(string name, string phoneNumber)
        {
            Name = name;
            PhoneNumber = phoneNumber;
        }

        // Det er den tekst, der vises i kundelisten
        public override string ToString()
        {
            return Name + " (" + PhoneNumber + ")";
        }
    }
}
