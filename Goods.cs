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
    public partial class Goods : Form
    {
        SqlConnection con;
        SqlCommand cmd;

        public Goods()
        {
            InitializeComponent();

            try
            {
                con = new SqlConnection(
    ConfigurationManager.ConnectionStrings[
        "Pravinkumar_Stores.Properties.Settings.StoredataConnectionString"
    ].ConnectionString
); 
                con.Open();
                

                cb_category.Items.Clear();
                cmd = new SqlCommand("Select category_name from GST_Percentage", con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cb_category.Items.Add(dr[0].ToString());
                }
                dr.Close();
               
                showTable();
                showid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                con.Close();
            }
        }

        public void showid()
        {
            try 
            {
                con = new SqlConnection(
    ConfigurationManager.ConnectionStrings[
        "Pravinkumar_Stores.Properties.Settings.StoredataConnectionString"
    ].ConnectionString
); 
                con.Open();
                string sqlstr = "SELECT isnull(max(goods_id),0) FROM Goods";
                SqlCommand cmd = new SqlCommand(sqlstr, con);
                int bid = Convert.ToInt32(cmd.ExecuteScalar());
                tb_gid.Text = (bid + 1).ToString();
                con.Close() ;

            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void showTable()
        {
            try
            {
                String sqlstr = "Select * from Goods";
                cmd = new SqlCommand(sqlstr, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dg_goods.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            string sqlstr = "";
            try
            {
                con.Open();
                sqlstr = "Select gstpercentage from gst_percentage where category_name='" + cb_category.SelectedItem.ToString() + "'";
                SqlCommand cmd = new SqlCommand(sqlstr, con);
                Decimal gstval = Convert.ToDecimal(cmd.ExecuteScalar());
                con.Close();

                sqlstr = "INSERT INTO goods (goods_id,goods_name, category, manufacturer, price,cgst,sgst) " +
                    "VALUES (@goods_id,@GoodsName, @Category, @Manufacturer, @Price,@cgst,@sgst)";

                cmd = new SqlCommand(sqlstr, con);
                con.Open();
                cmd.Parameters.AddWithValue("@goods_id", tb_gid.Text);
                cmd.Parameters.AddWithValue("@GoodsName", tb_gname.Text);
                cmd.Parameters.AddWithValue("@Category", cb_category.SelectedItem?.ToString() ?? DBNull.Value.ToString());
                cmd.Parameters.AddWithValue("@Manufacturer", cb_mfg.SelectedItem?.ToString() ?? DBNull.Value.ToString());
                cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(tb_price.Text));
                cmd.Parameters.AddWithValue("@cgst", gstval / 2);
                cmd.Parameters.AddWithValue("@sgst", gstval / 2);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("1 Record Entered");
                showTable();

                tb_gname.Text = "";
                cb_category.SelectedIndex = -1;
                cb_mfg.SelectedIndex = -1;
                tb_price.Text = "";
                showid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString() + sqlstr);
            }
        }

        private void btn_remove_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string goodsIdToRemove = tb_gid.Text;

                string sqlstr = "DELETE FROM goods WHERE goods_id = @GoodsId";

                SqlCommand cmd = new SqlCommand(sqlstr, con);

                cmd.Parameters.AddWithValue("@GoodsId", goodsIdToRemove);

                int rowsAffected = cmd.ExecuteNonQuery();

                con.Close();
                tb_gname.Text = "";
                cb_category.SelectedIndex = -1;
                cb_mfg.SelectedIndex = -1;
                tb_price.Text = "";
                tb_gid.Text = "";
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
                string sqlstr = "Select gstpercentage from gst_percentage where category_name='" + cb_category.SelectedItem.ToString() + "'";
                SqlCommand cmd = new SqlCommand(sqlstr, con);
                Decimal gstval = Convert.ToDecimal(cmd.ExecuteScalar());
                con.Close();

                con.Open();

                sqlstr = "Update goods set goods_name=@GoodsName, category=@Category, manufacturer=@Manufacturer," +
                    "price=@Price,cgst=@cgst,sgst=@sgst where goods_id=@Goods_id";

                cmd = new SqlCommand(sqlstr, con);
                cmd.Parameters.AddWithValue("@GoodsName", tb_gname.Text);
                cmd.Parameters.AddWithValue("@Category", cb_category.SelectedItem?.ToString() ?? DBNull.Value.ToString());
                cmd.Parameters.AddWithValue("@Manufacturer", cb_mfg.SelectedItem?.ToString() ?? DBNull.Value.ToString());
                cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(tb_price.Text));
                cmd.Parameters.AddWithValue("@cgst", gstval / 2);
                cmd.Parameters.AddWithValue("@sgst", gstval / 2);
                cmd.Parameters.AddWithValue("@Goods_id", tb_gid.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Record Updated");
                showTable();

                tb_gname.Text = "";
                cb_category.SelectedIndex = -1;
                cb_mfg.SelectedIndex = -1;
                tb_price.Text = "";
                tb_gid.Text = "";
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

        private void dg_goods_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < dg_goods.Rows.Count-1)
            {
                DataGridViewRow row = dg_goods.CurrentRow;
                tb_gid.Text = row.Cells[0].Value.ToString();
                tb_gname.Text = row.Cells[1].Value.ToString();
                cb_category.SelectedIndex = cb_category.FindString(row.Cells[2].Value.ToString());
                cb_mfg.SelectedIndex = cb_mfg.FindString(row.Cells[3].Value.ToString());
                tb_price.Text = row.Cells[4].Value.ToString();
               
                    btn_add.Enabled = false;
                    btn_remove.Enabled = true;
                    btn_edit.Enabled = true;
               
            }
        }

        private void dg_goods_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < dg_goods.Rows.Count - 1)
            {
                DataGridViewRow row = dg_goods.CurrentRow;
                tb_gid.Text = row.Cells[0].Value.ToString();
                tb_gname.Text = row.Cells[1].Value.ToString();
                cb_category.SelectedIndex = cb_category.FindString(row.Cells[2].Value.ToString());
                cb_mfg.SelectedIndex = cb_mfg.FindString(row.Cells[3].Value.ToString());
                tb_price.Text = row.Cells[4].Value.ToString();
                
                    btn_add.Enabled = false;
                    btn_remove.Enabled = true;
                    btn_edit.Enabled = true;
                
            }
           
        }
        private void Goods_MouseClick(object sender, MouseEventArgs e)
        {
            tb_gid.Text = "";
            tb_gname.Text = "";
            cb_category.SelectedIndex = -1;
            cb_mfg.SelectedIndex = -1;
            tb_price.Text = "";
            btn_add.Enabled = true;
            btn_remove.Enabled = false;
            btn_edit.Enabled = false;
            showid();
        }
        private void Goods_Load(object sender, EventArgs e)
        {
            showTable();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void lbl_category_Click(object sender, EventArgs e)
        {

        }

        private void tb_gid_TextChanged(object sender, EventArgs e)
        {

        }


    }
}
