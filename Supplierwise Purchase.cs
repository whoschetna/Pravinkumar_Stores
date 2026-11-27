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
    public partial class Supplierwise : Form
    {
        SqlConnection con;
        public Supplierwise()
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
                string mn = "", dd = "";
                if (dtfrm.Month < 10)
                    mn = "0"+ dtfrm.Month;
                else
                     mn=""+ dtfrm.Month;

                if (dtfrm.Day < 10)
                    dd = "0" + dtfrm.Day;
                else
                    dd = "" + dtfrm.Day;

                string dtfrmstr = dtfrm.Year + "-" + mn + "-" + dd;

                if (dtto.Month < 10)
                    mn = "0" + dtto.Month;
                else
                    mn = "" + dtto.Month;

                if (dtto.Day < 10)
                    dd = "0" + dtto.Day;
                else
                    dd = "" + dtto.Day;

                string dttostr = dtto.Year + "-" + mn + "-" + dd;
                if (dtfrm <= dtto)
                {
                    String sqlstr = "Select sup_name, isnull(sum(batch_amt), 0) 'Purchase Amount' from Suppliers, Sup_batch";
                    sqlstr += " where Suppliers.sup_id=Sup_batch.sup_id  ";
                    sqlstr += " and batch_date between '" + dtfrmstr + "' and '" + dttostr + "' group by sup_name ";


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

        private void Supplierwise_Load(object sender, EventArgs e)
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
