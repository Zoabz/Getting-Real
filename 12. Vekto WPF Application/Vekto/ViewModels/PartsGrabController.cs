using System.Collections.ObjectModel;
using System.ComponentModel;
using Vekto.Models;
using static Vekto.ViewModels.ServiceOverviewController;

namespace Vekto.ViewModels
{
    public class PartsGrabController : INotifyPropertyChanged
    {
        private PartRepository partRepository = new PartRepository();
        private ServiceRepository serviceRepository = new ServiceRepository();
        private CostumerRepository costumerRepository = new CostumerRepository();
        private EmployeeRepository employeeRepository = new EmployeeRepository();
        private WithdrawalRepository withdrawalRepository = new WithdrawalRepository();

        public List<ServiceRow> Services { get; } = new List<ServiceRow>();
        public List<Employee> Employees { get; }
        public List<Part> Parts { get; }
        public ObservableCollection<PartRow> PartsList { get; } = new ObservableCollection<PartRow>();

        // Udtag, der allerede er registreret på den valgte service
        public ObservableCollection<Withdrawal> Withdrawals { get; } = new ObservableCollection<Withdrawal>();

        private ServiceRow? selectedService;
        public ServiceRow? SelectedService
        {
            get { return selectedService; }
            set
            {
                selectedService = value;
                OnPropertyChanged(nameof(SelectedService));
                LoadWithdrawals();
            }
        }

        private Employee? selectedEmployee;
        public Employee? SelectedEmployee
        {
            get { return selectedEmployee; }
            set { selectedEmployee = value; OnPropertyChanged(nameof(SelectedEmployee)); }
        }

        private Part? selectedPart;
        public Part? SelectedPart
        {
            get { return selectedPart; }
            set { selectedPart = value; OnPropertyChanged(nameof(SelectedPart)); }
        }

        public PartsGrabController()
        {
            Employees = employeeRepository.GetAll();
            Parts = partRepository.GetAll();

            foreach (Service s in serviceRepository.GetAll())
            {
                if (s.Status == ServiceStatus.Closed)
                    continue;

                ServiceRow row = new ServiceRow();
                row.Number = s.ServiceId;
                row.Customer = GetCostumerName(s.Customer);
                row.Bike = s.Brand + " - " + s.Model;
                Services.Add(row);
            }
        }

        private string GetCostumerName(string phoneNumber)
        {
            Costumer? costumer = costumerRepository.Get(phoneNumber);
            if (costumer == null)
                return "Ukendt kunde";
            return costumer.Name;
        }

        // Viser den valgte services udtag med det nyeste øverst
        private void LoadWithdrawals()
        {
            Withdrawals.Clear();

            if (SelectedService == null)
                return;

            foreach (Withdrawal w in withdrawalRepository.GetByService(SelectedService.Number))
                Withdrawals.Insert(0, w);
        }

        public void AddPart(string amountText)
        {
            if (SelectedPart == null)
                throw new Exception("Vælg en reservedel.");

            if (!int.TryParse(amountText, out int amount) || amount < 1)
                throw new Exception("Amount skal være et tal større end 0.");

            PartRow? existing = null;
            foreach (PartRow r in PartsList)
            {
                if (r.Name == SelectedPart.Name)
                    existing = r;
            }

            if (existing != null)
                amount += existing.Amount;

            if (amount > SelectedPart.Quantity)
                throw new Exception("Der er kun " + SelectedPart.Quantity + " " + SelectedPart.Name + " på lager.");

            PartRow row = new PartRow();
            row.Name = SelectedPart.Name;
            row.Supplier = SelectedPart.Supplier;
            row.InStock = SelectedPart.Quantity;
            row.Amount = amount;

            if (existing == null)
                PartsList.Add(row);
            else
                PartsList[PartsList.IndexOf(existing)] = row;
        }

        public void RemovePart(PartRow row)
        {
            PartsList.Remove(row);
        }

        public int Save()
        {
            if (SelectedService == null)
                throw new Exception("Vælg en service.");

            if (SelectedEmployee == null)
                throw new Exception("Vælg en medarbejder.");

            if (PartsList.Count == 0)
                throw new Exception("Tilføj mindst én reservedel til listen.");

            foreach (PartRow row in PartsList)
            {
                partRepository.TakeOut(row.Name, row.Amount);

                Withdrawal withdrawal = new Withdrawal(DateTime.Now, SelectedService.Number,
                    row.Name, row.Amount, SelectedEmployee.Initials);
                withdrawalRepository.Add(withdrawal);
            }

            int serviceNr = SelectedService.Number;
            PartsList.Clear();
            LoadWithdrawals(); // Så det nye udtag vises med det samme
            return serviceNr;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
