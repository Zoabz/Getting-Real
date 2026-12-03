using Vekto.Models;
using Vekto.ViewModels;

namespace Vekto.Tests
{
    // Usecase 6: Udtag reservedel
    [TestClass]
    public class PartsGrabTests
    {
        [TestInitialize]
        public void Setup()
        {
            File.WriteAllText("Parts.csv", "Bremseklods,Shimano,20,5");
            File.Delete("Withdrawals.csv");
        }

        [TestMethod]
        public void Save_UdtagReservedel_LagerTrækkesFra()
        {
            // Arrange
            PartsGrabController controller = new PartsGrabController();
            controller.SelectedService = new ServiceRow { Number = 1 };
            controller.SelectedEmployee = new Employee("Test", "TE");
            controller.SelectedPart = controller.Parts[0];
            controller.AddPart("3");

            // Act
            controller.Save();

            // Assert
            Part? part = new PartRepository().Get("Bremseklods");
            Assert.AreEqual(17, part!.Quantity);
        }

        [TestMethod]
        public void Save_UdtagReservedel_VisesSomRegistreretPåServicen()
        {
            // Arrange
            PartsGrabController controller = new PartsGrabController();
            controller.SelectedService = new ServiceRow { Number = 1 };
            controller.SelectedEmployee = new Employee("Test", "TE");
            controller.SelectedPart = controller.Parts[0];
            controller.AddPart("3");

            // Act
            controller.Save();

            // Assert
            Assert.HasCount(1, controller.Withdrawals);
            Assert.AreEqual(DateTime.Today, controller.Withdrawals[0].Date.Date);
            Assert.AreEqual("Bremseklods", controller.Withdrawals[0].PartName);
            Assert.AreEqual(3, controller.Withdrawals[0].Amount);
            Assert.AreEqual("TE", controller.Withdrawals[0].Employee);
        }

        [TestMethod]
        public void SelectedService_EfterGenstart_ViserKunUdtagPåDenValgteService()
        {
            // Arrange
            WithdrawalRepository repository = new WithdrawalRepository();
            repository.Add(new Withdrawal(DateTime.Now, 1, "Bremseklods", 3, "TE"));
            repository.Add(new Withdrawal(DateTime.Now, 2, "Bremseklods", 5, "TE"));

            // En ny controller læser udtagene fra filen, ligesom når programmet startes igen
            PartsGrabController controller = new PartsGrabController();

            // Act
            controller.SelectedService = new ServiceRow { Number = 2 };

            // Assert
            Assert.HasCount(1, controller.Withdrawals);
            Assert.AreEqual(5, controller.Withdrawals[0].Amount);
        }
    }
}
