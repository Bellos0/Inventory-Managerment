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
    /// Interaction logic for ManagerCategories.xaml
    /// </summary>
    public partial class ManagerCategories : Window
    {
        public ManagerCategories()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename=C:\Users\Thanh-PC\Documents\inventoryDB.mdf;Integrated Security = True; Connect Timeout = 30; Encrypt=False");

        private void txb_catID_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_catID.Text = "";
        }

        private void txb_catname_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_catname.Text="";
        }

        private void ManCatDV_MouseUp(object sender, MouseButtonEventArgs e)
        {
            connection.Open();
            DataRowView dataRowView = ManCatDV.SelectedItem as DataRowView;
            if (dataRowView != null) 
            { 
            txb_catID.Text = dataRowView.Row[0].ToString();
                txb_catname.Text = dataRowView.Row[1].ToString();
            }
            connection.Close();
            populate_MC();

        }

        private void but_add_cat_Click(object sender, RoutedEventArgs e)
        {
            string addQuery = "insert into CatTbl (CatID, CatName) values (@CatID, @CatName)";
            SqlCommand cmd = new SqlCommand(addQuery, connection);
            cmd.Parameters.AddWithValue("@CatID", txb_catID.Text);
            cmd.Parameters.AddWithValue("@CatName", txb_catname.Text);

            try
            {
                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Adding successful");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                cmd.Connection.Close();
                populate_MC();
            }
        }

        private void but_edit_cat_Click(object sender, RoutedEventArgs e)
        {
            string editQuery = 
                "update CatTbl set CatID = @CatID, CatName=@CatName where CatID=@CatID";
            SqlCommand cmd = new SqlCommand(editQuery, connection);
            cmd.Parameters.AddWithValue("@CatID", txb_catID.Text);
            cmd.Parameters.AddWithValue("@CatName", txb_catname.Text);

            try
            {
                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Editing successfull");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: "+ex.Message);
            }
            finally
            {
                cmd.Connection.Close();
                populate_MC();
            }
        }

        private void but_delete_cat_Click(object sender, RoutedEventArgs e)
        {
            string delQuery = "delete from CatTbl where CatID=@CatID";
            SqlCommand cmd = new SqlCommand(delQuery, connection);
            cmd.Parameters.AddWithValue("@CatID", txb_catID.Text);
            
            try
            {
                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Deleted successfull");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                cmd.Connection.Close();
                populate_MC();
            }
        }

        private void ManCatogories_Loaded(object sender, RoutedEventArgs e)
        {
            populate_MC();
        }

        private void populate_MC()
        {
            connection.Open();
            string displayquery = "select * from CatTbl";
            SqlDataAdapter da = new SqlDataAdapter(displayquery, connection);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            ManCatDV.ItemsSource=ds.Tables[0].DefaultView;
            connection.Close();
        }

        private void but_home_cat_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            HomePage home = new HomePage();
            home.Show();
        }
    }
}
