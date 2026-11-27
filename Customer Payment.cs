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
    public partial class Customer_Payment : Form
    {
        SqlConnection con;
        SqlCommand cmd;
        string cid;
        public Customer_Payment()
        {
            InitializeComponent();
            showtable();
        }
        private void Customer_Payment_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;

        }
        private void Customer_Payment_Resize(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }
        void showtable()
        {
            try 
            {
                String sqlstr = "Select x.cust_name, x.cust_phn,(Select isnull(sum(cust_bill_amt), 0) from[Customer bill] where cust_id = x.cust_id)";
                sqlstr += " -(Select isnull(sum(cust_pay_amt), 0) from Customer_payments where cust_id = x.cust_id) Balance ";
                sqlstr += " from customer x where (Select isnull(sum(cust_bill_amt), 0) from[Customer bill] where cust_id = x.cust_id)";
                sqlstr += " - (Select isnull(sum(cust_pay_amt), 0) from Customer_payments where cust_id = x.cust_id) >0";

                con = new SqlConnection(
    ConfigurationManager.ConnectionStrings[
        "Pravinkumar_Stores.Properties.Settings.StoredataConnectionString"
    ].ConnectionString
);
                con.Open();
                cmd = new SqlCommand(sqlstr, con);
                SqlDataAdapter da= new SqlDataAdapter(cmd);
                DataTable dt=new DataTable();
                da.Fill(dt);
                dg_sales_pay.DataSource = dt;

            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.ToString());

            }
        }
        void calcbalance()
        {
            try
            {
                if (cid != "")
                {
                    string sqlstr = "Select isnull(sum(cust_bill_amt),0) from [Customer bill] where cust_id= " + cid;
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    Decimal billamt = Convert.ToDecimal(cmd.ExecuteScalar());
                    con.Close();

                    sqlstr = "Select isnull(sum(cust_pay_amt),0) from Customer_payments where cust_id= " + cid;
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btn_pay_Click_1(object sender, EventArgs e)
        {
            string sqlstr = "";
            try
            {
                if (Convert.ToDecimal(tb_bal.Text) >= Convert.ToDecimal(tb_amt.Text))
                {
                    DateTime dt = dt_sales.Value;
                    string purdt = dt.Year + "-" + dt.Month + "-" + dt.Day;

                    sqlstr = "Insert into Customer_payments(cust_id,cust_pay_date,cust_pay_amt,cust_paymode,cust_paydet) values(";
                    sqlstr += cid + ",'" + purdt + "'," + tb_amt.Text + ",'" + cb_pay_mode.SelectedItem + "','" + tb_paydet.Text + "')";
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    cmd.ExecuteNonQuery();
                    con.Close();



                    MessageBox.Show("Payment Successfull!");
                    showtable();
                    tb_cust.Text = "";
                    tb_amt.Text = "0";
                    tb_paydet.Text = "";
                    tb_bal.Text = "0";
                    cb_pay_mode.SelectedIndex = -1;
                    
                }
                else
                    MessageBox.Show("Please Do not enter amount more than balance");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString() + " " + sqlstr);
            }
        }

        private void tb_cust_TextChanged(object sender, EventArgs e)
        {
            AutoCompleteStringCollection custlist = new AutoCompleteStringCollection();
            try
            {

                if (tb_cust.Text.Length > 0)
                {

                    custlist.Clear();
                    String sqlstr = "Select cust_name from customer where cust_name like '" + tb_cust.Text + "%'";
                    con = new SqlConnection(ConfigurationManager.ConnectionStrings["StoredataConnectionString"].ConnectionString);
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            custlist.Add(reader.GetString(0));

                        }
                        tb_cust.AutoCompleteMode = AutoCompleteMode.Suggest;
                        tb_cust.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        tb_cust.AutoCompleteCustomSource = custlist;
                    }
                    else
                    {
                        custlist.Clear();
                        tb_bal.Text = "0";
                    }
                    con.Close();
                    sqlstr = "Select cust_id from customer where cust_name = '" + tb_cust.Text + "'";
                    cmd = new SqlCommand(sqlstr, con);
                    con.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        cid = reader[0].ToString();
                    }
                    else
                    {
                        cid = "";
                    }
                    con.Close();
                    calcbalance();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < dg_sales_pay.Rows.Count)
                {
                    DataGridViewRow row = dg_sales_pay.Rows[e.RowIndex];

                    tb_cust.Text = row.Cells[0].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString() + e.RowIndex);
            }
        }

        private void dg_sales_pay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < dg_sales_pay.Rows.Count)
                {
                    DataGridViewRow row = dg_sales_pay.Rows[e.RowIndex];

                    tb_cust.Text = row.Cells[0].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString() + e.RowIndex);
            }
        }

        private void Customer_Payment_MouseClick(object sender, MouseEventArgs e)
        {
            tb_cust.Text = "";
            tb_amt.Text = "0";
            tb_paydet.Text = "";
            tb_bal.Text = "0";
            cb_pay_mode.SelectedIndex = -1;
        }
    }
}
