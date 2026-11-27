using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pravinkumar_Stores
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(0, 122, 204);
        }

        private void purchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void suppliersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Suppliers frm = new Suppliers();
            frm.Show();
            frm.MdiParent = this;
            
            frm.WindowState = FormWindowState.Maximized;
        }

        private void orderEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Supplier_Bill frm = new Supplier_Bill();
            frm.Show();
            frm.MdiParent = this;
          
            frm.WindowState = FormWindowState.Maximized;
        }

        private void goodsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Goods frm=new Goods();
            frm.Show();
            frm.MdiParent = this;
            
            frm.WindowState= FormWindowState.Maximized;
        }

        private void Home_Load(object sender, EventArgs e)
        {

        }

        private void paymetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Suplliers_Payment frm= new Suplliers_Payment();
            frm.Show();
            frm.MdiParent = this;

            frm.WindowState=FormWindowState.Maximized;
        }

        private void billsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Customer_Bill frm= new Customer_Bill();
            frm.Show();
            frm.MdiParent = this;

            frm.WindowState = FormWindowState.Maximized;
        }

        private void creditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Customer_Payment frm = new Customer_Payment();
            frm.Show();
            frm.MdiParent = this;

            frm.WindowState = FormWindowState.Maximized;
        }

        private void productwiseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Productwise frm= new Productwise();
            frm.Show();
            frm.MdiParent = this;

            frm.WindowState = FormWindowState.Maximized;
        }

        private void customerwiseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Customerwise frm= new Customerwise();
            frm.Show();
            frm.MdiParent = this;

            frm.WindowState =FormWindowState.Maximized;
        }

        private void supplierwiseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Supplierwise frm= new Supplierwise();
            frm.Show();
            frm.MdiParent = this;

            frm.WindowState=FormWindowState.Maximized;
        }

        private void gSTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GST frm= new GST();
            frm.Show();
            frm.MdiParent = this;

            frm.WindowState = FormWindowState.Maximized;
        }

        private void productwiseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Productwise_Purchase frm= new Productwise_Purchase();
            frm.Show();
            frm.MdiParent = this;

            frm.WindowState = FormWindowState.Maximized;
        }
    }
}
