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
    /// Interaction logic for ManagerProduct.xaml
    /// </summary>
    public partial class ManagerProduct : Window
    {
        public ManagerProduct()
        {
            InitializeComponent();

        }

        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Thanh-PC\Documents\inventoryDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        public void fillComboCat()
            // link value tu CatName sang vi tri combobox 
            //code mau cu the lam theo
        {
            string fillquery = "select * from CatTbl";
            SqlCommand cmd = new SqlCommand(fillquery, connection);
            SqlDataReader read;

            try
            {
                connection.Open();
                DataTable dt = new DataTable();
                dt.Columns.Add("@Catname", typeof(string));
                read = cmd.ExecuteReader();
                dt.Load(read);
                cb_proCat.ItemsSource = dt.DefaultView;
                cb_proCat_filter.ItemsSource = dt.DefaultView;
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        public void FilterByCat()
            //hien thi gia tri luon su dung sqlcmddataadapter va sqlcmdbuilder
            // ham nay loc data trong datagrid su dung de loc
        {
            string query = "select * from ProTbl where ProCat=@ProCat";
            SqlDataAdapter da= new SqlDataAdapter(query,connection);
            da.SelectCommand.Parameters.AddWithValue("@ProCat", cb_proCat_filter.SelectedValue);
            SqlCommandBuilder builder=new SqlCommandBuilder(da);
            var ds = new DataSet();
            
            try
            {
                connection.Open();
                da.Fill(ds);
                ManProDV.ItemsSource = ds.Tables[0].DefaultView;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
                
            }
        }
        private void txb_proID_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_proID.Text = "";
        }

        private void txb_proname_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_proname.Text = "";
        }

        private void ManPro_Loaded(object sender, RoutedEventArgs e)
        {
            //fillcb_filter();
            fillComboCat();
            populate_Pro();
        }

        private void txb_proQty_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_proQty.Text = "";
        }

        private void txb_proprice_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_proprice.Text = "";
        }

        private void ManProDV_MouseUp(object sender, MouseButtonEventArgs e)
        {
            DataRowView dataRowView = ManProDV.SelectedItem as DataRowView;
            if (dataRowView != null)
            {
                txb_proID.Text = dataRowView.Row[0].ToString();
                txb_proname.Text = dataRowView.Row[1].ToString();
                txb_proQty.Text = dataRowView.Row[2].ToString();
                txb_proprice.Text = dataRowView.Row[3].ToString();
                txb_ProDes.Text = dataRowView.Row[4].ToString();
                cb_proCat.SelectedValue = dataRowView.Row[5].ToString();
            }
        }

        private void but_add_pro_Click(object sender, RoutedEventArgs e)
        {
            string addquery = "insert into ProTbl (ProID, ProName, ProQty, ProPrice, ProDes, ProCat) values (@ProID, @ProName,@ProQty,@ProPrice,@ProDes,@ProCat)";
            SqlCommand cmd = new SqlCommand(addquery, connection);
            cmd.Parameters.AddWithValue("@ProID", txb_proID.Text);
            cmd.Parameters.AddWithValue("@ProName", txb_proname.Text); //txb day la cach declare bien va nguon goc gan gia tri cho bien
            cmd.Parameters.AddWithValue("@ProQty", txb_proQty.Text);
            cmd.Parameters.AddWithValue("@ProPrice", txb_proprice.Text);
            cmd.Parameters.AddWithValue("@ProDes", txb_ProDes.Text);

            if (cb_proCat.SelectedValue != null)
            {
                cmd.Parameters.AddWithValue("@ProCat", cb_proCat.SelectedValue);
            }
            else
            {
                MessageBox.Show("select category");
                return;
            }

            try
            {
                connection.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("ADding successfull");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
                populate_Pro();
            }
        }
        private void populate_Pro()
        {
            connection.Open();
            string myquery = "select * from ProTbl";
            SqlDataAdapter da = new SqlDataAdapter(myquery, connection);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            ManProDV.ItemsSource = ds.Tables[0].DefaultView;
            connection.Close();
        }

        private void but_edit_pro_Click(object sender, RoutedEventArgs e)
        {
            string addquery = "update ProTbl set  ProID=@ProID, ProName=@ProName, ProQty=@ProQty, ProPrice=@ProPrice, ProDes=@ProDes, ProCat=@ProCat where ProID=@ProID";
            SqlCommand cmd = new SqlCommand(addquery, connection);
            cmd.Parameters.AddWithValue("@ProID", txb_proID.Text);
            cmd.Parameters.AddWithValue("@ProName", txb_proname.Text);
            cmd.Parameters.AddWithValue("@ProQty", txb_proQty.Text);
            cmd.Parameters.AddWithValue("@ProPrice", txb_proprice.Text);
            cmd.Parameters.AddWithValue("@ProDes", txb_ProDes.Text);
            cmd.Parameters.AddWithValue("@ProCat", cb_proCat.SelectedValue);

            try
            {
                connection.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Editing successfull");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
                populate_Pro();
            }
        }

        private void but_delete_pro_Click(object sender, RoutedEventArgs e)
        {
            string delquery = "delete from ProTbl where ProID=@ProID";
            SqlCommand cmd = new SqlCommand(delquery, connection);
            cmd.Parameters.AddWithValue("@ProID", txb_proID.Text);

            try
            {
                connection.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("deleted successful");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
                populate_Pro();
            }
        }

        private void txb_ProDes_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_ProDes.Text = "";
        }

        private void butfilter_Click(object sender, RoutedEventArgs e)
        {
            FilterByCat();
        }

        private void but_refesh_Click(object sender, RoutedEventArgs e)
        {
            populate_Pro();
        }

        private void but_home_cat_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            HomePage home = new HomePage();
            home.Show();
        }
    }
}
