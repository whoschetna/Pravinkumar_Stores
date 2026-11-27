using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Pravinkumar_Stores
{
    public partial class Supplier_Bill : Form
    {
        SqlConnection con;
        SqlCommand cmd;
        string sid;
        AutoCompleteStringCollection suplist = new AutoCompleteStringCollection();
        AutoCompleteStringCollection itemlist = new AutoCompleteStringCollection();
        public Supplier_Bill()
        {
            InitializeComponent();
            try
            {

                string sqlstr = "SELECT isnull(max(batch_id),0) FROM Sup_batch";

                // Establish the connection
                string constr = ConfigurationManager.ConnectionStrings["Pravinkumar_Stores.Properties.Settings.StoredataConnectionString"].ConnectionString;
                SqlConnection con = new SqlConnection(constr);
                cmd = new SqlCommand(sqlstr, con);
                con.Open();
                int bid = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();
                tb_sid.Text = "" + (bid + 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
            try
            {

                if (tb_sup.Text.Length > 0)
                {
                    
                    suplist.Clear();
                    String sqlstr = "Select sup_name,sup_id from suppliers where sup_name like '" + tb_sup.Text + "%'";
                    con = new SqlConnection(ConfigurationManager.ConnectionStrings["StoredataConnectionString"].ConnectionString);
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            suplist.Add(reader.GetString(0));
                            sid = reader[1].ToString();
                        }
                        tb_sup.AutoCompleteMode = AutoCompleteMode.Suggest;
                        tb_sup.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        tb_sup.AutoCompleteCustomSource = suplist;
                        
                    }
                    else
                    {
                        tb_sup.AutoCompleteSource = AutoCompleteSource.None;
                        suplist.Clear();
                    }
                    reader.Close();
                    con.Close();
                    sqlstr = "Select isnull(sum(batch_amt),0) from sup_batch where sup_id= " + sid;
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    Decimal billamt = Convert.ToDecimal(cmd.ExecuteScalar());
                    con.Close() ;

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
                    tb_sup.AutoCompleteSource = AutoCompleteSource.None;
                    suplist.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbl_qty_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void lbl_rate_Click(object sender, EventArgs e)
        {

        }

        private void tb_rate_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_item_Click(object sender, EventArgs e)
        {

        }

        private void tb_item_TextChanged(object sender, EventArgs e)
        {
            String sqlstr = "";
            SqlDataReader reader;
           
            try
            {

                if (tb_item.Text.Length > 0)
                {
                    itemlist.Clear();
                    sqlstr = "Select goods_name from goods where goods_name like '" + tb_item.Text + "%'";
                    con = new SqlConnection(ConfigurationManager.ConnectionStrings["StoredataConnectionString"].ConnectionString);
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            itemlist.Add(reader.GetString(0));
                        }
                        tb_item.AutoCompleteMode = AutoCompleteMode.Suggest;
                        tb_item.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        tb_item.AutoCompleteCustomSource = itemlist;
                        
                    }
                    else
                    {
                        tb_item.AutoCompleteSource = AutoCompleteSource.None;
                        itemlist.Clear ();
                    }
                    reader.Close();
                    con.Close();
                }
                else
                {
                    tb_item.AutoCompleteSource = AutoCompleteSource.None;
                    itemlist.Clear();
                }



                sqlstr = "Select cgst,sgst from goods where goods_name = '" + tb_item.Text + "'";
                con = new SqlConnection(ConfigurationManager.ConnectionStrings["StoredataConnectionString"].ConnectionString);
                con.Open();
                cmd = new SqlCommand(sqlstr, con);
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    tb_cgst.Text = reader.GetDecimal(0).ToString();
                    tb_sgst.Text = reader.GetDecimal(1).ToString();
                }
                else
                {
                    tb_cgst.Text = "0";
                    tb_sgst.Text = "0";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            try
            {

                DataGridViewRow row = (DataGridViewRow)dataGridView1.Rows[0].Clone();

                row.Cells[0].Value = tb_item.Text;
                row.Cells[1].Value = tb_qty.Text;
                row.Cells[2].Value = tb_rate.Text;

                row.Cells[3].Value = "" + (Convert.ToDecimal(tb_qty.Text) * Convert.ToDecimal(tb_rate.Text));
                row.Cells[4].Value = "" + (Convert.ToDecimal(tb_cgst.Text) / 100 * (Convert.ToDecimal(tb_qty.Text) * Convert.ToDecimal(tb_rate.Text)));
                row.Cells[5].Value = "" + (Convert.ToDecimal(tb_sgst.Text) / 100 * (Convert.ToDecimal(tb_qty.Text) * Convert.ToDecimal(tb_rate.Text)));
                row.Cells[6].Value = "" + (Convert.ToDecimal(row.Cells[3].Value) + Convert.ToDecimal(row.Cells[4].Value) + Convert.ToDecimal(row.Cells[5].Value));
                dataGridView1.Rows.Add(row);
                decimal tot = 0, cgst = 0, sgst = 0;
                foreach (DataGridViewRow drow in dataGridView1.Rows)
                {
                    tot += Convert.ToDecimal(drow.Cells[3].Value);
                    cgst += Convert.ToDecimal(drow.Cells[4].Value);
                    sgst += Convert.ToDecimal(drow.Cells[5].Value);
                }
                tb_total.Text = tot.ToString();
                tb_tot_cgst.Text = cgst.ToString();
                tb_tot_sgst.Text = sgst.ToString();

                tb_item.Text = "";
                tb_rate.Text = "";
                tb_qty.Text = "";


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                tb_item.Text = "";
                tb_rate.Text = "";
                tb_qty.Text = "";
            }
        }

        private void Supliers_Bill_Load(object sender, EventArgs e)
        {

        }

        private void lbl_bill_id_Click(object sender, EventArgs e)
        {

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            String sqlstr = "";
            try
            {
                string batid = "";
                sqlstr = "Select sup_id from suppliers where sup_name='"+tb_sup.Text+"'";
                con = new SqlConnection(
    ConfigurationManager.ConnectionStrings[
        "Pravinkumar_Stores.Properties.Settings.StoredataConnectionString"
    ].ConnectionString
); con.Open();
                cmd = new SqlCommand(sqlstr, con);
                sid=cmd.ExecuteScalar().ToString();
                con.Close();

                DateTime dtstr=dt_purchase.Value;
                string purdt = dtstr.Year+"-"+dtstr.Month+"-"+dtstr.Day;


                sqlstr = "Insert into sup_batch(sup_id,batch_date,batch_amt) values("+sid+",'"+purdt+"',"+tb_net.Text+")";
                con.Open();
                cmd = new SqlCommand(sqlstr, con);
                cmd.ExecuteNonQuery();
                con.Close() ;

                sqlstr = "Select max(batch_id) from sup_batch";
                con.Open();
                cmd = new SqlCommand(sqlstr, con);
                batid = cmd.ExecuteScalar().ToString();
                
                con.Close();

                foreach(DataGridViewRow row in dataGridView1.Rows) 
                {
                    if (row.Cells[0].Value!=null)
                    {
                        string gid = "";
                        sqlstr = "Select goods_id from Goods where goods_name='" + row.Cells[0].Value + "'";
                        con.Open();
                        cmd = new SqlCommand(sqlstr, con);
                        gid = cmd.ExecuteScalar().ToString();
                        con.Close();


                    
                        sqlstr = "Insert into batch_details(batch_id,goods_id,pur_rate,pur_qty)";
                        sqlstr += "values(" + batid + "," + gid + "," + row.Cells[2].Value + "," + row.Cells[1].Value + ")";
                        con.Open();
                        cmd = new SqlCommand(sqlstr, con);
                        cmd.ExecuteNonQuery();
                        con.Close();

                        sqlstr = "Update goods set stk_qty=stk_qty+" + row.Cells[1].Value + " where goods_id=" + gid;
                        con.Open();
                        cmd= new SqlCommand(sqlstr, con);
                        cmd.ExecuteNonQuery();
                        con.Close();



                    }

                }
                if (cb_status.SelectedIndex == 0)
                {
                    sqlstr = "Insert into sup_payments(sup_id,sup_pay_date,sup_pay_amt,sup_paymode,sup_paydet) values(";
                    sqlstr +=  sid + ",'" + purdt + "'," + tb_net.Text + ",'"+cb_paymode.SelectedItem+"',"+0+")";
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }


                MessageBox.Show("New Batch Entered Successfully!");
                tb_sup.Text = "";
                tb_bal.Text = "0";
                tb_gross.Text = "0";
                tb_net.Text = "0";
                cb_status.Text = "";
                cb_paymode.Text = "";
                

            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.ToString()+" "+sqlstr);
            }

            dataGridView1.Rows.Clear();
            tb_total.Text = tb_tot_cgst.Text = tb_tot_sgst.Text = tb_gross.Text = tb_disc.Text = tb_net.Text = "0";

        }

        private void lbl_gross_Click(object sender, EventArgs e)
        {

        }

        private void tb_total_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_disc_TextChanged(object sender, EventArgs e)
        {
            if (tb_disc.Text != "")
            {
                string str = tb_disc.Text;
                bool b = true;
                foreach (Char c in str)
                {
                    if (!char.IsDigit(c) && c != '.')
                        b = false;
                }
                if (b)
                    tb_net.Text = "" + (Convert.ToDecimal(tb_gross.Text) - Convert.ToDecimal(tb_disc.Text));
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tb_tot_sgst_TextChanged(object sender, EventArgs e)
        {
            tb_gross.Text = "" + (Convert.ToDecimal(tb_total.Text) + Convert.ToDecimal(tb_tot_cgst.Text) + Convert.ToDecimal(tb_tot_sgst.Text));
            tb_net.Text = "" + (Convert.ToDecimal(tb_gross.Text) - Convert.ToDecimal(tb_disc.Text));
        }

        private void tb_gross_TextChanged(object sender, EventArgs e)
        {

        }

        private void cb_status_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cb_status.SelectedIndex== 0)
            {
                cb_paymode.Enabled = tb_details.Enabled = true;
            }
            else
            {
                cb_paymode.Enabled = tb_details.Enabled = false;
            }
        }

        private void tb_cgst_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_bal_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_bal_Click(object sender, EventArgs e)
        {

        }

        private void tb_details_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_details_Click(object sender, EventArgs e)
        {

        }

        private void cb_paymode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lbl_mode_Click(object sender, EventArgs e)
        {

        }

        private void lbl_status_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Disc_Click(object sender, EventArgs e)
        {

        }

        private void tb_net_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_net_Click(object sender, EventArgs e)
        {

        }

        private void lblsgst_Click(object sender, EventArgs e)
        {

        }

        private void tb_tot_cgst_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblcgst_Click(object sender, EventArgs e)
        {

        }

        private void lbl_total_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tb_sgst_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_sgst_Click(object sender, EventArgs e)
        {

        }

        private void lbl_cgst_Click(object sender, EventArgs e)
        {

        }

        private void dt_purchase_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
