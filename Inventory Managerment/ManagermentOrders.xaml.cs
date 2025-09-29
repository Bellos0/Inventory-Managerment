using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Interaction logic for ManagermentOrders.xaml
    /// </summary>
    public partial class ManagermentOrders : Window
    {
        public ManagermentOrders()
        {
            InitializeComponent();
            table.Columns.Add("Num", typeof(int));
            table.Columns.Add("Product", typeof(string));
            table.Columns.Add("Qualities", typeof(int));
            table.Columns.Add("Uprice", typeof(double));
            table.Columns.Add("Total Price", typeof(double));
            
        }
        int num = 0;
        string product;
        int   qty;
        double uprice, totalprice;
        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Thanh-PC\Documents\inventoryDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        public void populate_cuslist()
        {
            connection.Open();
            string query = "select * from CusomerTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, connection);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            CusOrdDV.ItemsSource = ds.Tables[0].DefaultView;
            connection.Close();
        }
        public void filter_values_by_combobox_element()
        {
            string query = "select * from ProTbl where ProCat=@ProCat";
            SqlDataAdapter da = new SqlDataAdapter(query, connection);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.SelectCommand.Parameters.AddWithValue("@ProCat", cb_proCat_filter_Ord.SelectedValue); 
            da.Fill(ds);
            ManProDV_Ord.ItemsSource=ds.Tables[0].DefaultView;
           
        }

        public void populateProduct()
        {
            connection.Open();
            string query = "select * from ProTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, connection);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();

            da.Fill(ds);
            ManProDV_Ord.ItemsSource = ds.Tables[0].DefaultView;
            connection.Close();
        }

            public void fillCategory()
            {

                string query = "select Catname from CatTbl";
                SqlCommand cmd = new SqlCommand(query, connection);
                SqlDataReader reader;
                try
                {
                    connection.Open();
                    DataTable dt = new DataTable(); //taoj doi tuong dt trong datatabale
                    dt.Columns.Add("@Catname", typeof(string)); // them cot catname vao doi tuong dt trong datatable
                    reader = cmd.ExecuteReader(); // thuc hien truy van va luu gia tri vao bien reader
                    dt.Load(reader); // truyen thong tin duoc luu trong reader sang cho bien dt
                    cb_proCat_filter_Ord.ItemsSource = dt.DefaultView; // hien thi cac chi muc duoc luu trong dt sang combobox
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



        private void Man_Ord_Loaded(object sender, RoutedEventArgs e)
        {
            populate_cuslist();
            populateProduct();
            fillCategory();
            //update_product_after_pull();
        }

        private void CusOrdDV_MouseUp(object sender, MouseButtonEventArgs e)
        {
            DataRowView dataRowView = CusOrdDV.SelectedItem as DataRowView;
            if (dataRowView != null)
            {
                //txb_OrdID.Text = dataRowView.Row[0].ToString();
                txb_CusID_Ord.Text = dataRowView.Row[0].ToString();
                txb_CusName_Ord.Text = dataRowView.Row[1].ToString();
                //timepicker.Text = dataRowView.Row[3].ToString();
                //txb_totalAmount.Text = dataRowView.Row[4].ToString();
            }


        }
        int flag = 0;
        int stock ;
        private void ManProDV_Ord_MouseUp(object sender, MouseButtonEventArgs e)
        {
            //populateProduct();
            DataRowView dataRow = ManProDV_Ord.SelectedItem as DataRowView;
            if (dataRow != null) //tro chuot de input gia tri tu bang manprodv de input gia tri cho bien product va uprice
            {
                product = dataRow.Row[1].ToString();
               stock=int.Parse(dataRow.Row[2].ToString());
                uprice = int.Parse(dataRow.Row[3].ToString());
                flag = 1;
            }
        }

        private void dg_order_detail_MouseUp(object sender, MouseButtonEventArgs e)
        {
            but_addOrder_pro_Click(sender, e);
        }

        private void cb_proCat_filter_Ord_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            filter_values_by_combobox_element();
        }
        DataTable table = new DataTable();

        double sum = 0;

        private void but_addOrder_pro_Click(object sender, RoutedEventArgs e)
        {
                      
            if (txb_input_Qty.Text == "")
            {
                MessageBox.Show("input quality");

            }
            else if(flag == 0)
            {
                MessageBox.Show("select product from product table");

            }
            else if (int.Parse(txb_input_Qty.Text) >  stock)
            {
                MessageBox.Show("stock is not enough right now");
            }
            else if (int.Parse(txb_input_Qty.Text) < 0)
            {
                MessageBox.Show("input value > 0, please");
            }
            else
            {
                num +=1;
                qty=int.Parse(txb_input_Qty.Text);
                totalprice = uprice * qty;
                sum = sum + totalprice;
                
                table.Rows.Add(num,product,qty,uprice,totalprice);
                flag = 0;
                dg_order_detail.ItemsSource = table.DefaultView;
                txb_totalAmount.Text=sum.ToString();
                update_product_after_pull();
            }
        }

        private void but_insertOrder_Click(object sender, RoutedEventArgs e)
        {
            if (txb_CusID_Ord.Text == "" || txb_OrdID.Text == "" || txb_CusName_Ord.Text == "" || txb_totalAmount.Text == "" || timepicker.Text == "")
            {
                MessageBox.Show("Input information fully, please");
                return;
            }
            else
            {
                string query_input_ordertbl = "insert into OrderTbl (OderID, CusID, CusName, OrderDate, TotalAmou) values (@OderID, @CusID, @CusName, @OrderDate, @TotalAmou)";
                SqlCommand cmd = new SqlCommand(query_input_ordertbl,connection);
                cmd.Parameters.AddWithValue("@OderID", txb_OrdID.Text);
                cmd.Parameters.AddWithValue("@CusID", txb_CusID_Ord.Text);
                cmd.Parameters.AddWithValue("@CusName", txb_CusName_Ord.Text);
                cmd.Parameters.AddWithValue("@OrderDate", timepicker.Text);
                cmd.Parameters.AddWithValue("@TotalAmou", txb_totalAmount.Text);
                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Fill Order successful");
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
        }

        private void but_viewOrder_Click(object sender, RoutedEventArgs e)
        {
            ViewOrder view = new ViewOrder();
            view.Show();
            
        } 

        private int generation_OrderID()
        {
            string strOrderID, day, month, year;
            int rd_value, OrderID;
            Random rd = new Random();
            rd_value = rd.Next(0, 9999);
            day = DateTime.Today.Day.ToString();
            month = DateTime.Today.Month.ToString();
            year = DateTime.Today.Year.ToString();
            year = year.Remove(0, 2);
            strOrderID = string.Format("{0}{1}{2}{3}", day, month, year, rd_value);
            OrderID = int.Parse(strOrderID);
            txb_OrdID.Text = OrderID.ToString();
            return OrderID;
        }

        private void CheckOrderID(int orderID)
        {
            //orderID = int.Parse(txb_OrdID.Text);
            string query = "select OderID from OrderTbl where OderID=@OderID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OderID", orderID);
            try
            {
                connection.Open();
                object result;
                result = cmd.ExecuteScalar();
                if (result != null)
                {
                    MessageBox.Show("value is exist in database, chek again please");
                }
                else
                {
                    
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

        private void but_creatOrderID_Click(object sender, RoutedEventArgs e)
        {
            generation_OrderID();
        }

        private void but_checkOrderID_Click(object sender, RoutedEventArgs e)
        {
            CheckOrderID(int.Parse(txb_OrdID.Text));
        }

        private void but_home_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            HomePage home = new HomePage();
            home.Show();
        }

        void update_product_after_pull()
        {
            DataRowView dataRow= ManProDV_Ord.SelectedItem as DataRowView;
            connection.Open();
            string proname = product = dataRow.Row[1].ToString();
            int newQty = stock - qty;
            string update_product_after_pull = "update ProTbl set ProQty=@ProQty where ProName=@ProName ";
            SqlCommand cmd = new SqlCommand(update_product_after_pull, connection);
            cmd.Parameters.AddWithValue("@ProQty", newQty); //update lai gia tri cho ProQty
            cmd.Parameters.AddWithValue("@ProName", proname); // update lai gia tri cho Proname
            cmd.ExecuteNonQuery();
            connection.Close();
            populateProduct();
        }
    }
}
