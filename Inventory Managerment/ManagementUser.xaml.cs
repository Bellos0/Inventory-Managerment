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
using System.Data.SqlClient;
using System.Data;
using System.DirectoryServices;

namespace Inventory_Managerment
{
    /// <summary>
    /// Interaction logic for ManagementUser.xaml
    /// </summary>
    public partial class ManagementUser : Window
    {
        private string strconnection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Thanh-PC\Documents\inventoryDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        // SqlConnection SqlConnection = new SqlConnection(strconnection);


        public ManagementUser()
        {
            InitializeComponent();
        }
        SqlConnection SqlConnection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Thanh-PC\Documents\inventoryDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        //private void ConnectToDatabase()
        //{

        //    using (SqlConnection sqlConnection = new SqlConnection(strconnection))
        //    {
        //        try
        //        {
        //            sqlConnection.Open();

        //            //MessageBox.Show("Connection successful");
        //        }
        //        catch (SqlException ex)
        //        {
        //            MessageBox.Show("Connection to Database False" + ex.Message);
        //        }
        //    }
        //}

        private void txb_username_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_username.Text = "";
        }

        private void but_add_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection.Open();//ket noi den database
            string queryAdd = 
                "insert into UserTbl (Uname, Ufullname, Upassword, UPhone) VALUES (@Uname, @Ufullname, @Upassword, @UPhone)";
            SqlCommand cmd = new SqlCommand(queryAdd, SqlConnection);
            cmd.Parameters.AddWithValue("@Uname", txb_username.Text);
            cmd.Parameters.AddWithValue("@Ufullname", txb_fullname.Text);
            cmd.Parameters.AddWithValue("@Upassword", txb_pass.Text);
            cmd.Parameters.AddWithValue("@UPhone", txb_phoneNum.Text);


            try
            {
                //cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Adding successfully");

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error " + ex.Message);
            }
            finally
            {
                cmd.Connection.Close();
                populate(); //hien thi data trong database ngay sua khi add
            }
        }

        private void txb_fullname_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_fullname.Text = "";
        }

        private void txb_pass_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_pass.Text = "";
        }

        private void txb_phoneNum_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            txb_phoneNum.Text = "";
        }
        void populate()
        // ham populate() hien thi data trong database, in len datagrid. code chuan, cu theo ma lam 
        {
            try
            {

                string myquery = "select*from UserTbl";
                SqlDataAdapter da = new SqlDataAdapter(myquery, new SqlConnection(strconnection));
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                var ds = new DataSet();
                da.Fill(ds);
                usersDV.ItemsSource = ds.Tables[0].DefaultView;
                SqlConnection.Close();

            }
            catch
            {

            }
        }

        private void ManagermentUser_Loaded(object sender, RoutedEventArgs e)
        {
            populate();
        }

        private void but_delate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txb_phoneNum.Text))
            {
                MessageBox.Show("Enter User Phone Number");
                return;
            }

            string query = "DELETE FROM UserTbl WHERE Uphone=@UPhone";

            try
            {
                //SqlConnection.Open();
                using (SqlConnection connection = new SqlConnection(strconnection))
                {


                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@UPhone", txb_phoneNum.Text);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("User successfully deleted.");
                        SqlConnection.Close();
                        populate();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void usersDV_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (usersDV.SelectedItem != null)
            {
                DataRowView dataRowView = usersDV.SelectedItem as DataRowView;
                if (dataRowView != null)
                {
                    txb_username.Text = dataRowView[0].ToString();
                    txb_fullname.Text = dataRowView[1].ToString();
                    txb_pass.Text = dataRowView[2].ToString();
                    txb_phoneNum.Text = dataRowView[3].ToString();
                }
            }
        }

        private void but_edit_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection.Open();
            string queryEdit = "UPDATE UserTbl SET Uname=@Uname, Ufullname=@Ufullname, Upassword=@Upassword WHERE UPhone=@UPhone";
                
            SqlCommand cmd = new SqlCommand(queryEdit, SqlConnection);
            {
                cmd.Parameters.AddWithValue("@Uname", txb_username.Text);
                cmd.Parameters.AddWithValue("@Ufullname", txb_fullname.Text);
                cmd.Parameters.AddWithValue("@Upassword", txb_pass.Text);
                cmd.Parameters.AddWithValue("@UPhone", txb_phoneNum.Text);
            }
            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Editing successfully");
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Error : " + ex.Message);
            }
            finally
            {
                cmd.Connection.Close();
                populate();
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
