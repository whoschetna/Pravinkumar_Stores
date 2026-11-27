using System;
using System.Configuration;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pravinkumar_Stores
{
    public partial class Suplliers_Payment : Form
    {
        SqlConnection con;
        SqlCommand cmd;
        string sid;

        public Suplliers_Payment()
        {
            InitializeComponent();
            showtable();
        }

        private void Suplliers_Payment_Load(object sender, EventArgs e)
        {

        }

        private void lbl_sup_Click(object sender, EventArgs e)
        {

        }

        void calcbalance()
        {
            try 
            {
                if (sid != "")
                {
                    string sqlstr = "Select isnull(sum(batch_amt),0) from sup_batch where sup_id= " + sid;
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    Decimal billamt = Convert.ToDecimal(cmd.ExecuteScalar());
                    con.Close();

                    sqlstr = "Select isnull(sum(sup_pay_amt),0) from sup_payments where sup_id= " + sid;
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    Decimal payamt = Convert.ToDecimal(cmd.ExecuteScalar());
                    con.Close();

                    decimal bal = billamt - payamt;
                    tb_bal.Text = bal.ToString();
                }
                else
                {
                    tb_bal.Text = "0";
                }
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.ToString());
            }
        }
        void showtable()
        {
            try
            {
                String sqlstr = "Select x.sup_name, x.sup_phn_no,(Select isnull(sum(batch_amt), 0) from Sup_batch where sup_id = x.sup_id)";
                sqlstr += " -(Select isnull(sum(sup_pay_amt), 0) from Sup_payments where sup_id = x.sup_id) Balance ";
                sqlstr += " from Suppliers x where (Select isnull(sum(batch_amt), 0) from Sup_batch where sup_id = x.sup_id)";
                sqlstr += " - (Select isnull(sum(sup_pay_amt), 0) from Sup_payments where sup_id = x.sup_id) >0";

                con = new SqlConnection(
    ConfigurationManager.ConnectionStrings[
        "Pravinkumar_Stores.Properties.Settings.StoredataConnectionString"
    ].ConnectionString
);

                con.Open();
                cmd = new SqlCommand(sqlstr, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dg_sup_pay.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());

            }
        }
        private void tb_sup_TextChanged(object sender, EventArgs e)
        {
            AutoCompleteStringCollection suplist = new AutoCompleteStringCollection();
            try
            {

                if (tb_sup.Text.Length > 0)
                {

                    suplist.Clear();
                    String sqlstr = "Select sup_name from suppliers where sup_name like '" + tb_sup.Text + "%'";
                    con = new SqlConnection(
    ConfigurationManager.ConnectionStrings[
        "Pravinkumar_Stores.Properties.Settings.StoredataConnectionString"
    ].ConnectionString
); con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            suplist.Add(reader.GetString(0));
                       
                        }
                        tb_sup.AutoCompleteMode = AutoCompleteMode.Suggest;
                        tb_sup.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        tb_sup.AutoCompleteCustomSource = suplist;
                    }
                    else
                    {
                        suplist.Clear();
                        tb_bal.Text = "0";
                    }
                    con.Close();
                    sqlstr = "Select sup_id from suppliers where sup_name = '" + tb_sup.Text+"'";
                    cmd= new SqlCommand(sqlstr, con);
                    con.Open() ;
                    reader= cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        sid = reader[0].ToString();
                    }
                    else 
                    { 
                        sid = ""; 
                    }
                    con.Close() ;
                    calcbalance();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btn_pay_Click(object sender, EventArgs e)
        {
            string sqlstr = "";
            try
            {
                if (Convert.ToDecimal(tb_bal.Text) >= Convert.ToDecimal(tb_amt.Text))
                {
                    DateTime dt = dt_purchase.Value;
                    string purdt = dt.Year + "-" + dt.Month + "-" + dt.Day;

                    sqlstr = "Insert into sup_payments(sup_id,sup_pay_date,sup_pay_amt,sup_paymode,sup_paydet) values(";
                    sqlstr += sid + ",'" + purdt + "'," + tb_amt.Text + ",'" + cb_pay_mode.SelectedItem + "','" + tb_paydet.Text + "')";
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    cmd.ExecuteNonQuery();
                    con.Close();



                    MessageBox.Show("Payment Successfull!");
                    tb_sup.Text = "";
                    tb_amt.Text = "0";
                    tb_paydet.Text = "";
                    tb_bal.Text = "0";
                    cb_pay_mode.SelectedIndex = -1;
                    showtable();
                    
                }
                else
                    MessageBox.Show("Please Do not enter amount more than balance");
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.ToString()+" "+sqlstr);
            }

        }

        private void tb_bal_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_amt_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < dg_sup_pay.Rows.Count)
                {
                    DataGridViewRow row = dg_sup_pay.Rows[e.RowIndex];
                    
                    tb_sup.Text = row.Cells[0].Value.ToString();
                }
            } 
            catch(Exception ex) 
            {
                MessageBox.Show(ex.ToString()+e.RowIndex);
            }
        }

        private void dg_sup_pay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < dg_sup_pay.Rows.Count)
                {
                    DataGridViewRow row = dg_sup_pay.Rows[e.RowIndex];

                    tb_sup.Text = row.Cells[0].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString() + e.RowIndex);
            }
        }

        private void Suplliers_Payment_MouseClick(object sender, MouseEventArgs e)
        {
            tb_sup.Text = "";
            tb_amt.Text = "0";
            tb_paydet.Text = "";
            tb_bal.Text = "0";
            cb_pay_mode.SelectedIndex = -1;
        }
    }
}
