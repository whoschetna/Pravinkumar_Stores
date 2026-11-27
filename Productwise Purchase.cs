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
    public partial class Productwise_Purchase : Form
    {
        SqlConnection con;
        public Productwise_Purchase()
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
                if (dtfrm <= dtto)
                {
                    // Query joing Goods, bill details on goods_id and bill detais and supplier batch on batch id
                    String sqlstr = "Select goods_name, isnull(sum(pur_rate*pur_qty), 0) 'Bill Amount' from Goods, Sup_batch, Batch_details";
                    sqlstr += " where Batch_details.batch_id=Sup_batch.batch_id and Batch_details.goods_id=goods.goods_id  ";
                    sqlstr += " and batch_date between '" + dtfrmstr + "' and '" + dttostr + "' group by goods_name ";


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
        private void Productwise_Purchase_Load(object sender, EventArgs e)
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lbl_title_Click(object sender, EventArgs e)
        {

        }
    }
}
