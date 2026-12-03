using System.Windows;
using System.Windows.Controls;
using Vekto.ViewModels;

namespace Vekto.Views
{
    public partial class CreateCustomer : UserControl
    {
        private CreateCustomerController controller = new CreateCustomerController();

        public CreateCustomer()
        {
            InitializeComponent();
            DataContext = controller;
            ShowCount();
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            tbError.Text = "";

            try
            {
                controller.CreateCustomer(tbName.Text, tbPhone.Text);

                tbName.Text = "";
                tbPhone.Text = "";
                ShowCount();
            }
            catch (Exception ex)
            {
                tbError.Text = ex.Message;
            }
        }

        private void ShowCount()
        {
            lblCustomerCount.Content = "Kunder (" + controller.Customers.Count + ")";
        }
    }
}
