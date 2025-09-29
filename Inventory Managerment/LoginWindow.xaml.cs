using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.SqlClient;
using System.Data;

namespace Inventory_Managerment
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Thanh-PC\Documents\inventoryDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        private void lb_clear_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_idinput.Clear();
            passbox.Clear();
        }

        private void cb_pass_Checked(object sender, RoutedEventArgs e)
        {
            if (cb_pass.IsChecked == false)
            {
                txb_pass.Text=passbox.Password;
                passbox.Visibility = Visibility.Visible;
                txb_pass.Visibility = Visibility.Collapsed;
            }
            else
            {
                txb_pass.Text = passbox.Password;
                txb_pass.Visibility = Visibility.Visible;
                passbox.Visibility = Visibility.Collapsed;
            }
        }

        private void txb_idinput_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_idinput.Text=string.Empty;
        }

        private void but_login_Click(object sender, RoutedEventArgs e)
        {
            string query_login = "select count(*) from UserTbl where UName=@Uname and Upassword = @Upassword";
            SqlCommand cmd = new SqlCommand(query_login, connection);
            cmd.Parameters.AddWithValue("@Uname", txb_idinput.Text);
            cmd.Parameters.AddWithValue("@Upassword", txb_pass.Text);
            try
            {
                connection.Open();
                int count = (int)cmd.ExecuteScalar();
                if (count > 0)
                {
                    HomePage home = new HomePage();
                    home.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("invalid ID or password");
                }
            }
            catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                connection.Close();
            }
        }

        private void passbox_PasswordChanged(object sender, RoutedEventArgs e)
        {
              txb_pass.Text = passbox.Password;
        }
    }
}