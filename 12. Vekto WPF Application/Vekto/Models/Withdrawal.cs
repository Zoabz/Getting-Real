namespace Vekto.Models
{
    // Et udtag: et antal af én reservedel, som en medarbejder har taget til en service (UC6)
    public class Withdrawal
    {
        public DateTime Date { get; set; }
        public int ServiceId { get; set; }
        public string PartName { get; set; }
        public int Amount { get; set; }
        public string Employee { get; set; } // Medarbejderens initialer

        public Withdrawal(DateTime date, int serviceId, string partName, int amount, string employee)
        {
            Date = date;
            ServiceId = serviceId;
            PartName = partName;
            Amount = amount;
            Employee = employee;
        }
    }
}
