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
    public partial class GST : Form
    {
        SqlConnection con;
        SqlCommand cmd;
        public GST()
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void showTable()
        {
            try
            {
                string sqlstr = "SELECT category_name, GSTpercentage FROM GST_Percentage";
                cmd = new SqlCommand(sqlstr, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dg_gst.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex<dg_gst.Rows.Count)
            {
                DataGridViewRow row = dg_gst.Rows[e.RowIndex];
                tb_category.Text = row.Cells[0].Value.ToString();
                tb_gst.Text = row.Cells[1].Value.ToString();
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string sqlstr = "INSERT INTO GST_Percentage (category_name, GSTpercentage) " +
                                "VALUES (@CategoryName, @GSTPercentage)";

                SqlCommand cmd = new SqlCommand(sqlstr, con);
                cmd.Parameters.AddWithValue("@CategoryName", tb_category.Text);
                cmd.Parameters.AddWithValue("@GSTPercentage", Convert.ToDecimal(tb_gst.Text));

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Record added successfully.");
                showTable();

                tb_category.Text = "";
                tb_gst.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while inserting the record. Please try again." + ex.Message);
            }
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string sqlstr = "UPDATE GST_Percentage SET GSTpercentage = @GSTPercentage " +
                                "WHERE category_name = @CategoryName";

                SqlCommand cmd = new SqlCommand(sqlstr, con);
                cmd.Parameters.AddWithValue("@CategoryName", tb_category.Text);
                cmd.Parameters.AddWithValue("@GSTPercentage", Convert.ToDecimal(tb_gst.Text));

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Record Updated");
                showTable();

                tb_category.Text = "";
                tb_gst.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating the record. Please try again." + ex.Message);
            }
        }

        private void btn_remove_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string categoryNameToRemove = tb_category.Text;

                string sqlstr = "DELETE FROM GST_Percentage WHERE category_name = @CategoryName";

                SqlCommand cmd = new SqlCommand(sqlstr, con);
                cmd.Parameters.AddWithValue("@CategoryName", categoryNameToRemove);

                int rowsAffected = cmd.ExecuteNonQuery();

                con.Close();
                tb_category.Text = "";
                tb_gst.Text = "";
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Item removed successfully");
                    showTable();
                }
                else
                {
                    MessageBox.Show("Item not found or couldn't be removed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while removing the item. Please try again." + ex.Message);
            }
        }

        private void dg_gst_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < dg_gst.Rows.Count)
            {
                DataGridViewRow row = dg_gst.Rows[e.RowIndex];
                tb_category.Text = row.Cells[0].Value.ToString();
                tb_gst.Text = row.Cells[1].Value.ToString();
            }
        }

        private void GST_Load(object sender, EventArgs e)
        {

        }

        private void GST_MouseClick(object sender, MouseEventArgs e)
        {
            tb_category.Text = tb_gst.Text = "";
        }
    }
}
