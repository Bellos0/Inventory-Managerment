using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Quic;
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
    /// Interaction logic for Manager_Guess.xaml
    /// </summary>
    public partial class Manager_Guess : Window
    {
        public Manager_Guess()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Thanh-PC\Documents\inventoryDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        private void txb_cusID_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_cusID.Text = "";
        }

        private void txb_cusname_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_cusname.Text = "";
        }

        private void txb_cusphone_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_cusphone.Text = "";
        }
        private void populate_MG()
        {
            connection.Open();
            string mg_query = "select * from CusomerTbl";
            SqlDataAdapter da = new SqlDataAdapter(mg_query, connection);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            MG_DV.ItemsSource = ds.Tables[0].DefaultView;
            connection.Close();

        }

        private void MG_DV_MouseUp(object sender, MouseButtonEventArgs e)
        {
            DataRowView dataRowView = MG_DV.SelectedItem as DataRowView;
            if (dataRowView != null)
            {
                txb_cusID.Text = dataRowView.Row[0].ToString();
                txb_cusname.Text = dataRowView.Row[1].ToString();
                txb_cusphone.Text = dataRowView.Row[2].ToString();

            }
            // odng lenh tro vao bang khach hang doc ra so luong don
            string query_count = "select count(*) from OrderTbl where CusID = @CusID";
            SqlCommand cmd = new SqlCommand(query_count, connection);
            cmd.Parameters.AddWithValue("@CusID", txb_cusID.Text);
            int count_value;
            connection.Open();
            count_value = (int)cmd.ExecuteScalar();
            txb_count_guessForm.Text = count_value.ToString();
            connection.Close();

            // dong lenh hien thi tong so tien ma khach hang da tung dat
            string query_amount = "SELECT SUM(TotalAmou) FROM OrderTbl WHERE CusID = @CusID";
            SqlCommand cmdAmout = new SqlCommand(query_amount, connection);
            cmdAmout.Parameters.AddWithValue("@CusID", txb_cusID.Text);
            try
            {
                connection.Open();
                object amout = cmdAmout.ExecuteScalar();

                if (amout != DBNull.Value)
                {
                    
                    txb_orderAmount.Text = amout.ToString();
                }
                else
                {
                    MessageBox.Show("no record found Total amount for the given Custumer ID");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close(); 
            }

            string query_date_order = "select max(OrderDate) from OrderTbl where CusID=@CusID";
            SqlCommand cmdDate = new SqlCommand(query_date_order, connection);
            cmdDate.Parameters.AddWithValue("@cusID", txb_cusID.Text);
            try
            {
                connection.Open();
                object date_value = cmdDate.ExecuteScalar();
                if (date_value != DBNull.Value)
                {
                    string stramout, strDate;
                    stramout = Convert.ToString(date_value);
                    int a = stramout.IndexOf(' ');
                    strDate = stramout.Remove(a, stramout.Length - a);
                    txb_date.Text = strDate;
                }
                else
                {
                    MessageBox.Show("no record found last date for the given CUstumer ID");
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

        private void but_addMG_Click(object sender, RoutedEventArgs e)
        {
            connection.Open();
            string addMG_query =
                "insert into CusomerTbl (CusID, CusName, CusPhone) values (@CusID,@CusName,@CusPhone)";
            SqlCommand cmdMG = new SqlCommand(addMG_query, connection);
            cmdMG.Parameters.AddWithValue("@CusID", txb_cusID.Text);
            cmdMG.Parameters.AddWithValue("@CusName", txb_cusname.Text);
            cmdMG.Parameters.AddWithValue("@CusPhone", txb_cusphone.Text);
            try
            {
                cmdMG.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                cmdMG.Connection.Close();
                populate_MG();
            }

        }

        private void but_editMG_Click(object sender, RoutedEventArgs e)
        {
            string editMGquery =
                "update CusomerTbl set CusID=@CusID, CusName=@CusName, CusPhone = @CusPhone where CusID=@CusID";
            //connection.Open();
            SqlCommand cmdMG = new SqlCommand(editMGquery, connection);
            cmdMG.Parameters.AddWithValue("@CusID", txb_cusID.Text);
            cmdMG.Parameters.AddWithValue("@CusName", txb_cusname.Text);
            cmdMG.Parameters.AddWithValue("@CusPhone", txb_cusphone.Text);
            try
            {
                cmdMG.Connection.Open();
                cmdMG.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                cmdMG.Connection.Close();
                populate_MG();
            }
        }

        private void ManagerGuess_Loaded(object sender, RoutedEventArgs e)
        {
            populate_MG();
        }

        private void but_deleteMG_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txb_cusID.Text))
            {

                MessageBox.Show("Enter Customer ID");
                return;
            }
            string delMDquery = "delete from CusomerTbl where CusID=@CusID";

            SqlCommand cmdMG = new SqlCommand(delMDquery, connection);
            cmdMG.Parameters.AddWithValue("@CusID", txb_cusID.Text);
            try
            {
                cmdMG.Connection.Open();
                cmdMG.ExecuteNonQuery();
                MessageBox.Show("Deleted Customer successfull");

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                cmdMG.Connection.Close();
                populate_MG();
            }

        }

        private void but_homeMG_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            HomePage home = new HomePage();
            home.Show();
        }
    }
}
