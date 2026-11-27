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
using System.Windows.Forms.VisualStyles;

namespace Pravinkumar_Stores
{
    public partial class Suppliers : Form
    {
        SqlConnection con;
        SqlCommand cmd;
        public Suppliers()
        {
            InitializeComponent();
            
            try
            {
                con = new SqlConnection(
    ConfigurationManager.ConnectionStrings[
        "Pravinkumar_Stores.Properties.Settings.StoredataConnectionString"
    ].ConnectionString
);
                showTable();
                showid();
               
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public void showid()
        {
            string cmdstr = "";
            try
            {
                cmdstr = "Select isnull(max(sup_id),0) from suppliers";
                cmd = new SqlCommand(cmdstr, con);
                con.Open();
                int bid = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();
                tb_sid.Text = "" + (bid + 1);
            }
            catch(Exception ex)
            { 
                MessageBox.Show(ex.ToString());
            }
        }
        private void showTable()
        {
            try
            {
                String sqlstr = "Select * from Suppliers";
                cmd= new SqlCommand(sqlstr, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dg_suppliers.DataSource = dt;
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btn_add_Click_1(object sender, EventArgs e)
        {
            if (lbl_ph_var.Visible == false && lbl_ph_var1.Visible == false)
            {
                try
                {
                    con.Open();

                    string sqlstr = "INSERT INTO suppliers (sup_id,sup_name, sup_prsn_name ,sup_phn_no ,sup_phn_no2 ,sup_address ,sup_email)" +
                        "VALUES(@Sup_id,@SupName,@SupPrsn,@SupPhn,@SupPhn2,@SupAddr,@SupEmail)";
                    SqlCommand cmd = new SqlCommand(sqlstr, con);

                    cmd.Parameters.AddWithValue("@Sup_id", tb_sid.Text);
                    cmd.Parameters.AddWithValue("@SupName", tb_sup_name.Text);
                    cmd.Parameters.AddWithValue("@SupPrsn", tb_sup_prsn.Text);
                    cmd.Parameters.AddWithValue("@SupPhn", tb_sup_phn.Text);
                    cmd.Parameters.AddWithValue("@SupPhn2", tb_sup_phn2.Text);
                    cmd.Parameters.AddWithValue("@SupAddr", tb_sup_addr.Text);
                    cmd.Parameters.AddWithValue("@SupEmail", tb_sup_email.Text);

                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("1 Record Entered");
                    showTable();

                    tb_sup_name.Text = "";
                    tb_sup_prsn.Text = "";
                    tb_sup_phn.Text = "";
                    tb_sup_phn2.Text = "";
                    tb_sup_addr.Text = "";
                    tb_sup_email.Text = "";
                    showid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    MessageBox.Show("An error occurred while inserting the record. Please try again.");
                }
                finally
                {
                    if (con != null)
                        con.Close();
                }
            }
        }

        private void btn_remove_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string suppliersIdToRemove = tb_sid.Text;

                string sqlstr = "DELETE FROM suppliers WHERE sup_id = @SuppliersId";

                SqlCommand cmd = new SqlCommand(sqlstr, con);

                cmd.Parameters.AddWithValue("@SuppliersId", suppliersIdToRemove);

                int rowsAffected = cmd.ExecuteNonQuery();

                con.Close();
               
                tb_sup_name.Text = "";
                tb_sup_prsn.Text = "";
                tb_sup_phn.Text = "";
                tb_sup_phn2.Text = "";
                tb_sup_addr.Text = "";
                tb_sup_email.Text = "";
                btn_add.Enabled = true;
                btn_remove.Enabled = false;
                btn_edit.Enabled = false;
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Item removed successfully");
                    showTable();
                }
                else
                {
                    MessageBox.Show("Item not found or couldn't be removed");
                }
                showid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                MessageBox.Show("An error occurred while removing the item. Please try again.");
            }
        }
        private void btn_edit_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string sqlstr = "Update suppliers set sup_name=@SupName, sup_prsn_name=@SupPrsnName, sup_phn_no=@SupPhnNo,";
                sqlstr += "sup_phn_no2=@SupPhnNo2, sup_address=@SupAddress, sup_email=@SupEmails where sup_id=@sup_id";

                SqlCommand cmd = new SqlCommand(sqlstr, con);
                cmd.Parameters.AddWithValue("@SupName", tb_sup_name.Text);
                cmd.Parameters.AddWithValue("@SupPrsnName", tb_sup_prsn.Text);
                cmd.Parameters.AddWithValue("@SupPhnNo", tb_sup_phn.Text);
                cmd.Parameters.AddWithValue("@SupPhnNo2", tb_sup_phn2.Text);
                cmd.Parameters.AddWithValue("@SupAddress", tb_sup_addr.Text);
                cmd.Parameters.AddWithValue("@SupEmails", tb_sup_email.Text);
                cmd.Parameters.AddWithValue("@sup_id",tb_sid.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Record Updated");
                showTable();

                
                tb_sup_name.Text = "";
                tb_sup_prsn.Text = "";
                tb_sup_phn.Text = "";
                tb_sup_phn2.Text = "";
                tb_sup_addr.Text = "";
                tb_sup_email.Text = "";
                btn_add.Enabled = true;
                btn_remove.Enabled = false;
                btn_edit.Enabled = false;
                showid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

            private void dg_suppliers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < dg_suppliers.Rows.Count-1)
            {
                DataGridViewRow row = dg_suppliers.CurrentRow;
                tb_sid.Text = row.Cells[0].Value.ToString();
                tb_sup_name.Text = row.Cells[1].Value.ToString();
                tb_sup_prsn.Text = row.Cells[2].Value.ToString();
                tb_sup_phn.Text = row.Cells[3].Value.ToString();
                tb_sup_phn2.Text = row.Cells[4].Value.ToString();
                tb_sup_addr.Text = row.Cells[5].Value.ToString();
                tb_sup_email.Text = row.Cells[6].Value.ToString();
               
                    btn_add.Enabled = false;
                    btn_remove.Enabled = true;
                    btn_edit.Enabled = true;
               
                
            }
        }


        private void Suppliers_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'storedataDataSet1.Suppliers' table. You can move, or remove it, as needed.
           // this.suppliersTableAdapter.Fill(this.storedataDataSet1.Suppliers);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_sup_email_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_sup_phn2_TextChanged(object sender, EventArgs e)
        {
            if (tb_sup_phn2.Text.Trim().Length == 10||tb_sup_phn2.Text.Trim().Length==0)
            {

                foreach (var str in tb_sup_phn2.Text)
                {
                    if (!char.IsDigit(str))
                    {
                        lbl_ph_var1.Visible = true;
                        break;
                    }
                    lbl_ph_var1.Visible = false;
                }
            }
            else
            {
                lbl_ph_var1.Visible = true;
            }
        }

        private void tb_sup_phn_TextChanged(object sender, EventArgs e)
        {
            if(tb_sup_phn.Text.Trim().Length==10||tb_sup_phn.Text.Trim().Length==0)
            {
                
                foreach (var str in tb_sup_phn.Text)
                {
                    if(!char.IsDigit(str))
                    {
                        lbl_ph_var.Visible = true;
                        break;
                    }
                    lbl_ph_var.Visible=false;
                }
            }
            else
            {
                lbl_ph_var.Visible = true;
            }
        }

        private void tb_sup_prsn_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void tb_sup_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void Suppliers_MouseClick(object sender, MouseEventArgs e)
        {
          
            tb_sup_name.Text = "";
            tb_sup_prsn.Text = "";
            tb_sup_phn.Text = "";
            tb_sup_phn2.Text = "";
            tb_sup_addr.Text = "";
            tb_sup_email.Text = "";
            btn_add.Enabled = true;
            btn_remove.Enabled = false;
            btn_edit.Enabled = false;
            showid();
        }

        private void dg_suppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < dg_suppliers.Rows.Count-1)
            {
                DataGridViewRow row = dg_suppliers.CurrentRow;
                tb_sid.Text = row.Cells[0].Value.ToString();
                tb_sup_name.Text = row.Cells[1].Value.ToString();
                tb_sup_prsn.Text = row.Cells[2].Value.ToString();
                tb_sup_phn.Text = row.Cells[3].Value.ToString();
                tb_sup_phn2.Text = row.Cells[4].Value.ToString();
                tb_sup_addr.Text = row.Cells[5].Value.ToString();
                tb_sup_email.Text = row.Cells[6].Value.ToString();
                
                    btn_add.Enabled = false;
                    btn_remove.Enabled = true;
                    btn_edit.Enabled = true;
                
            }
        }

        private void dg_suppliers_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void lbl_ph_var_Click(object sender, EventArgs e)
        {

        }
    }
}
