using System.IO;

namespace Vekto.Models
{
    public class WithdrawalRepository
    {
        private string fileName = "Withdrawals.csv";
        private List<Withdrawal> withdrawals = new List<Withdrawal>();

        public WithdrawalRepository()
        {
            Load();
        }

        // Henter udtag fra csv-filen. Ét udtag pr. linje:
        // dato,servicenummer,reservedel,antal,medarbejderens initialer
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
                    if (parts.Length == 5)
                        withdrawals.Add(new Withdrawal(DateTime.Parse(parts[0]), int.Parse(parts[1]),
                            parts[2], int.Parse(parts[3]), parts[4]));

                    line = sr.ReadLine();
                }
            }
        }

        private void Save()
        {
            using (StreamWriter sw = new StreamWriter(fileName))
            {
                foreach (Withdrawal w in withdrawals)
                    sw.WriteLine(w.Date + "," + w.ServiceId + "," + w.PartName + "," + w.Amount + "," + w.Employee);
            }
        }

        public void Add(Withdrawal withdrawal)
        {
            withdrawals.Add(withdrawal);
            Save();
        }

        // Finder de udtag, der er registreret på én bestemt service
        public List<Withdrawal> GetByService(int serviceId)
        {
            List<Withdrawal> result = new List<Withdrawal>();
            foreach (Withdrawal w in withdrawals)
            {
                if (w.ServiceId == serviceId)
                    result.Add(w);
            }
            return result;
        }
    }
}
