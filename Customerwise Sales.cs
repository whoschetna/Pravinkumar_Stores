using System;
using System.Configuration;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Pravinkumar_Stores
{
   //billing of each customer for selected particular period   
    public partial class Customerwise : Form
    {
        SqlConnection con;
        public Customerwise()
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
                    String sqlstr = "Select cust_name, isnull(sum(cust_bill_amt), 0) 'Bill Amount' from customer, [customer bill]";
                    sqlstr += " where customer.cust_id=[customer bill].cust_id  ";
                    sqlstr += " and cust_bill_date between '"+ dtfrmstr+"' and '"+dttostr+"' group by cust_name ";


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
        private void btn_ok_Click(object sender, EventArgs e)
        {
            try
            {
                showtable();
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Customerwise_Load(object sender, EventArgs e)
        {

        }

        private void lbl_title_Click(object sender, EventArgs e)
        {

        }
    }
}
