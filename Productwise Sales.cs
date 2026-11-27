using System;
using System.Configuration;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pravinkumar_Stores
{
    //total amount of product purchased from customers for selected particular period 
    public partial class Productwise : Form
    {
        SqlConnection con;
        public Productwise()
        {
            InitializeComponent();
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            showtable();
        }
        public void showtable()
        {
            try
            {
                DateTime dtfrm = dateTimePicker1.Value;
                DateTime dtto = dateTimePicker2.Value;
                string dtfrmstr = dtfrm.Year + "-" + dtfrm.Month + "-" + dtfrm.Day;
                string dttostr = dtto.Year + "-" + dtto.Month + "-" + dtto.Day;
                if(dtfrm<=dtto)
                {
                    // Query joing Goods, bill details on goods_id and bill detais and customer bill on cust_bill_id
                    String sqlstr = "Select goods_name, isnull(sum(sales_rate*sales_qty), 0) 'Bill Amount' from Goods, [customer bill], [bill details]";
                    sqlstr += " where [bill details].bill_id=[customer bill].cust_bill_id and [bill details].goods_id=goods.goods_id  ";
                    sqlstr += " and cust_bill_date between '"+ dtfrmstr+"' and '"+dttostr+"' group by goods_name ";


                    con = new SqlConnection(
    ConfigurationManager.ConnectionStrings[
        "Pravinkumar_Stores.Properties.Settings.StoredataConnectionString"
    ].ConnectionString
); 
                    con.Open();
                    SqlCommand cmd = new SqlCommand(sqlstr, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void lbl_title_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Productwise_Load(object sender, EventArgs e)
        {

        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            try
            {
                showtable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
