using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Inventory_Managerment
{
    /// <summary>
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : Window
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void but_user_Click(object sender, RoutedEventArgs e)
        {
            ManagementUser user = new ManagementUser();
            this.Hide();
            user.Show();

        }

        private void but_cus_Click(object sender, RoutedEventArgs e)
        {
            Manager_Guess guess = new Manager_Guess();
            this.Hide();
            guess.Show();
        }

        private void but_cat_Click(object sender, RoutedEventArgs e)
        {
            ManagerCategories categories = new ManagerCategories();
            this.Hide();
            categories.Show();
        }

        private void but_order_Click(object sender, RoutedEventArgs e)
        {
            ManagermentOrders order = new ManagermentOrders();
            this.Hide();
            order.Show();
        }

        private void but_prod_Click(object sender, RoutedEventArgs e)
        {
            ManagerProduct product = new ManagerProduct();
            this.Hide();
            product.Show();
        }

        private void but_View_Click(object sender, RoutedEventArgs e)
        {
            ViewOrder order =new ViewOrder();
            this.Hide();
            order.Show();
        }
    }
}
