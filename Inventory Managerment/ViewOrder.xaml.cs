using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
    /// Interaction logic for ViewOrder.xaml
    /// </summary>
    public partial class ViewOrder : Window
    {
        public ViewOrder()
        {
            InitializeComponent();
            View_order_table();
        }

        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Thanh-PC\Documents\inventoryDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        void View_order_table()
        {
            connection.Open();
            string query = "select * from OrderTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, connection);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            //connection.Open();
            da.Fill(ds);
            order_detail.ItemsSource = ds.Tables[0].DefaultView;
            connection.Close();
        }

        private void View_order_Loaded(object sender, RoutedEventArgs e)
        {
            View_order_table();
        }

        private void but_print_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog()==true)
            {
                FlowDocument fd = new FlowDocument();
                foreach (var item in order_detail.Items)
                {
                    fd.Blocks.Add(new Paragraph(new Run(item.ToString())));
                }
                fd.PagePadding = new Thickness(50);
                fd.FontSize = 14;
                fd.FontFamily = new FontFamily("arial");

                IDocumentPaginatorSource document = fd;
                printDialog.PrintDocument(document.DocumentPaginator, "Print datagrid");
            }
            
            
        }

        private void but_home_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            HomePage home = new HomePage();
            home.Show();
        }
    }
}
