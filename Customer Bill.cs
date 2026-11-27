using System;
using System.Configuration;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace Pravinkumar_Stores
{
    public partial class Customer_Bill : Form
    {
        SqlConnection con;
        SqlCommand cmd;
        string cid;
        AutoCompleteStringCollection sc = new AutoCompleteStringCollection();
        AutoCompleteStringCollection itemlist = new AutoCompleteStringCollection();
        public Customer_Bill()
        {
            InitializeComponent();
            try
            {

                string sqlstr = "SELECT isnull(max(cust_bill_id),0) FROM [Customer bill]";

                // Establish the connection
                string constr = ConfigurationManager.ConnectionStrings["Pravinkumar_Stores.Properties.Settings.StoredataConnectionString"].ConnectionString;
                SqlConnection con = new SqlConnection(constr);
                cmd=new SqlCommand(sqlstr, con);
                con.Open();
                int bid = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();
                tb_cid.Text=""+ (bid+1);
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void tb_cust_TextChanged(object sender, EventArgs e)
        {
            if (rb_ex.Checked)
            {
                if (tb_cust.Text != "")
                {
                    try
                    {

                        string sqlstr = "SELECT * FROM Customer WHERE cust_name LIKE @custName";

                        // Establish the connection
                        string constr = ConfigurationManager.ConnectionStrings["StoredataConnectionString"].ConnectionString;
                        SqlConnection con = new SqlConnection(constr);

                        con.Open();
                        using (SqlCommand cmd = new SqlCommand(sqlstr, con))
                        {
                            // Use parameterized query to prevent SQL injection
                            cmd.Parameters.AddWithValue("@custName", tb_cust.Text + "%");

                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                while (dr.Read())
                                {
                                    cid = dr["cust_id"].ToString();
                                    sc.Add(dr["cust_name"].ToString()); // Assuming "cust_name" is the column name
                                    tb_phn.Text = dr["cust_phn"].ToString(); // Assuming "phone_number" is the column name
                                }
                            }
                        }
                        con.Close();


                        tb_cust.AutoCompleteMode = AutoCompleteMode.Suggest;
                        tb_cust.AutoCompleteCustomSource = sc;
                        tb_cust.AutoCompleteSource = AutoCompleteSource.CustomSource;


                        sqlstr = "Select isnull(sum(cust_bill_amt),0) from [Customer Bill] where cust_id= " + cid;
                        con.Open();
                        cmd = new SqlCommand(sqlstr, con);
                        Decimal billamt = Convert.ToDecimal(cmd.ExecuteScalar());
                        con.Close();

                        sqlstr = "Select isnull(sum(cust_pay_amt),0) from customer_payments where cust_id= " + cid;
                        con.Open();
                        cmd = new SqlCommand(sqlstr, con);
                        Decimal payamt = Convert.ToDecimal(cmd.ExecuteScalar());
                        con.Close();

                        decimal bal = billamt - payamt;
                        tb_bal.Text = bal.ToString();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
                else
                {

                    // Disable auto-complete if rb_ex is not checked
                    tb_cust.AutoCompleteSource = AutoCompleteSource.None;
                    sc.Clear();
                }

            }
            else
            {
                
                // Disable auto-complete if rb_ex is not checked
                tb_cust.AutoCompleteSource = AutoCompleteSource.None;
                sc.Clear();
            }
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
                    sqlstr = "Select goods_name,price,stk_qty from goods where goods_name like '" + tb_item.Text + "%'";
                    con = new SqlConnection(ConfigurationManager.ConnectionStrings["StoredataConnectionString"].ConnectionString);
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            itemlist.Add(reader[0].ToString());
                            tb_rate.Text = reader[1].ToString();
                            tb_stkqty.Text = reader[2].ToString();
                            
                        }
                        tb_item.AutoCompleteMode = AutoCompleteMode.Suggest;
                        tb_item.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        tb_item.AutoCompleteCustomSource = itemlist;


                    }
                    else
                    {
                        tb_item.AutoCompleteSource= AutoCompleteSource.None;
                        itemlist.Clear();
                        tb_rate.Text = "0";
                        tb_stkqty.Text = "0";
                    }
                    reader.Close();
                    con.Close();
                    if (tb_qty.Text.Trim().Length > 0)
                    {
                        if (Convert.ToInt16(tb_qty.Text) > Convert.ToInt16(tb_stkqty.Text) || tb_qty.Text == "0")
                        {
                            btn_add.Enabled = false;
                        }
                        else
                        {
                            btn_add.Enabled = true;
                        }
                    }
                }
                else
                {
                    tb_item.AutoCompleteSource = AutoCompleteSource.None;
                    itemlist.Clear();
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

                decimal totalPrice = Convert.ToDecimal(tb_qty.Text) * Convert.ToDecimal(tb_rate.Text);
                row.Cells[3].Value = totalPrice.ToString();

                dataGridView1.Rows.Add(row);

                decimal total = 0;
                foreach (DataGridViewRow drow in dataGridView1.Rows)
                {
                    total += Convert.ToDecimal(drow.Cells[3].Value);
                }
                tb_total.Text = total.ToString(); 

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
        

        private void btn_save_Click_1(object sender, EventArgs e)
        {
            String sqlstr = "";
            try
                {
                    con = new SqlConnection(ConfigurationManager.ConnectionStrings["StoredataConnectionString"].ConnectionString);
                    if (rb_new.Checked)
                    {
                        sqlstr = "Insert into Customer(cust_phn,cust_name) values('" + tb_phn.Text + "','" + tb_cust.Text + "')";
                        cmd = new SqlCommand(sqlstr, con);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    string cust_bill_id = "";
                    string cust_id = "";
                    

                    sqlstr = "SELECT cust_id FROM Customer WHERE cust_name='" + tb_cust.Text + "'";
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    cust_id = cmd.ExecuteScalar().ToString();
                    con.Close();

                    DateTime billDateTime = DateTime.Now; 
                    string billDate = billDateTime.Date.ToString("yyyy-MM-dd"); 
                    string billTime = billDateTime.TimeOfDay.ToString(); 

                    sqlstr = "INSERT INTO [Customer bill] (cust_bill_amt, cust_bill_date, cust_bill_time, cust_id) " +
                                           "VALUES ("+tb_total.Text+",'" + billDate + "', '" + billTime + "', " + cust_id + ")";
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    sqlstr = "SELECT MAX(cust_bill_id) FROM [Customer bill]";
                    con.Open();
                    cmd = new SqlCommand(sqlstr, con);
                    cust_bill_id = cmd.ExecuteScalar().ToString();
                    con.Close();

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells[0].Value != null)
                        {
                            string gid = ""; 

                             sqlstr = "SELECT goods_id FROM Goods WHERE goods_name='" + row.Cells[0].Value + "'";
                            con.Open();
                            cmd = new SqlCommand(sqlstr, con);
                            gid = cmd.ExecuteScalar().ToString();
                            con.Close();

                            sqlstr = "INSERT INTO [Bill details] (bill_id, goods_id, sales_rate, sales_qty) " +
                                                      "VALUES (" + cust_bill_id + ", " + gid + ", " + row.Cells[2].Value + ", " + row.Cells[1].Value + ")";
                            con.Open();
                            cmd = new SqlCommand(sqlstr, con);
                            cmd.ExecuteNonQuery();
                            con.Close();

                            sqlstr = "Update goods set stk_qty =stk_qty-" + row.Cells[1].Value + " where goods_id=" + gid;
                            tb_stkqty.Text = "";
                            con.Open();
                            cmd = new SqlCommand(sqlstr, con);
                            cmd.ExecuteNonQuery();
                            con.Close();

                    }
                    }

                    if (cb_status.SelectedIndex == 0)
                    {
                         sqlstr = "INSERT INTO Customer_payments (cust_id, cust_pay_date, cust_pay_amt, cust_paymode, cust_paydet) " +
                                                  "VALUES (" + cust_id + ", '" + billDate + "'," + tb_total.Text + ", '" + cb_paymode.SelectedItem + "', '" + tb_details.Text + "')";
                        con.Open();
                        cmd = new SqlCommand(sqlstr, con);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                    MessageBox.Show("New Customer Bill Entered Successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString() + " " + sqlstr);
                }
                dataGridView1.Rows.Clear();
                tb_total.Text = "0";            }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        

        private void cb_paymode_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void Customer_Bill_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;

        }
        private void Customer_Bill_Resize(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        private void cb_status_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_status.SelectedIndex == 0)
            {
                cb_paymode.Enabled = tb_details.Enabled = true;
            }
            else
            {
                cb_paymode.Enabled = tb_details.Enabled = false;
            }
        }



        private void btn_print_Click(object sender, EventArgs e)
        {
            panel5.Visible=panel2.Visible = false;
           
            printDialog1.Document = printDocument1;
            
            // Show the print dialog.
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                // Print the document.
                printDocument1.Print();
            }
            panel5.Visible= panel2.Visible = true;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // Get the panel to print.
            Panel panel = this.panel3;

            // Create a bitmap to store the panel contents.
            Bitmap bitmap = new Bitmap(panel.Width, panel.Height);

            // Draw the panel contents to the bitmap.
            panel.DrawToBitmap(bitmap, panel.ClientRectangle);

            // Draw the bitmap to the print page.
            e.Graphics.DrawImage(bitmap, 0, 0);
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tb_qty_TextChanged(object sender, EventArgs e)
        {
            if (tb_qty.Text.Trim()!="")
            {
                if (Convert.ToInt16(tb_qty.Text) > Convert.ToInt16(tb_stkqty.Text) || tb_qty.Text == "0")
                {
                    btn_add.Enabled = false;
                }
                else
                {
                    btn_add.Enabled = true;
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lbl_total_Click(object sender, EventArgs e)
        {

        }

        private void tb_total_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_item_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tb_cid_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_phn_TextChanged(object sender, EventArgs e)
        {
            if (tb_phn.Text.Trim().Length == 10 || tb_phn.Text.Trim().Length == 0)
            {

                foreach (var str in tb_phn.Text)
                {
                    if (!char.IsDigit(str))
                    {
                        lbl_ph_var.Visible = true;
                        break;
                    }
                    lbl_ph_var.Visible = false;
                }
            }
            else
            {
                lbl_ph_var.Visible = true;
            }
        }

        private void tb_stkqty_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_addr_Click(object sender, EventArgs e)
        {

        }
    }
}
