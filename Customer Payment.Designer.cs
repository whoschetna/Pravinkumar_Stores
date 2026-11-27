using System;

namespace Pravinkumar_Stores
{
    partial class Customer_Payment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_details = new System.Windows.Forms.Label();
            this.dt_sales = new System.Windows.Forms.DateTimePicker();
            this.cb_pay_mode = new System.Windows.Forms.ComboBox();
            this.lbl_pay_mode = new System.Windows.Forms.Label();
            this.lbl_amt = new System.Windows.Forms.Label();
            this.tb_amt = new System.Windows.Forms.TextBox();
            this.lbl_bal = new System.Windows.Forms.Label();
            this.tb_bal = new System.Windows.Forms.TextBox();
            this.dg_sales_pay = new System.Windows.Forms.DataGridView();
            this.tb_cust_name = new System.Windows.Forms.Label();
            this.tb_paydet = new System.Windows.Forms.TextBox();
            this.btn_pay = new System.Windows.Forms.Button();
            this.tb_cust = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dg_sales_pay)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_details
            // 
            this.lbl_details.AutoSize = true;
            this.lbl_details.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_details.Location = new System.Drawing.Point(199, 481);
            this.lbl_details.Name = "lbl_details";
            this.lbl_details.Size = new System.Drawing.Size(148, 20);
            this.lbl_details.TabIndex = 48;
            this.lbl_details.Text = "Payment Details :-";
            // 
            // dt_sales
            // 
            this.dt_sales.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_sales.Location = new System.Drawing.Point(1098, 167);
            this.dt_sales.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dt_sales.Name = "dt_sales";
            this.dt_sales.Size = new System.Drawing.Size(200, 26);
            this.dt_sales.TabIndex = 8;
            // 
            // cb_pay_mode
            // 
            this.cb_pay_mode.FormattingEnabled = true;
            this.cb_pay_mode.Items.AddRange(new object[] {
            "Cash",
            "UPI",
            "Cheque",
            "NEFT/RTGS"});
            this.cb_pay_mode.Location = new System.Drawing.Point(353, 421);
            this.cb_pay_mode.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_pay_mode.Name = "cb_pay_mode";
            this.cb_pay_mode.Size = new System.Drawing.Size(198, 24);
            this.cb_pay_mode.TabIndex = 4;
            // 
            // lbl_pay_mode
            // 
            this.lbl_pay_mode.AutoSize = true;
            this.lbl_pay_mode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pay_mode.Location = new System.Drawing.Point(199, 421);
            this.lbl_pay_mode.Name = "lbl_pay_mode";
            this.lbl_pay_mode.Size = new System.Drawing.Size(136, 20);
            this.lbl_pay_mode.TabIndex = 44;
            this.lbl_pay_mode.Text = "Payment Mode :-";
            // 
            // lbl_amt
            // 
            this.lbl_amt.AutoSize = true;
            this.lbl_amt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_amt.Location = new System.Drawing.Point(199, 360);
            this.lbl_amt.Name = "lbl_amt";
            this.lbl_amt.Size = new System.Drawing.Size(82, 20);
            this.lbl_amt.TabIndex = 43;
            this.lbl_amt.Text = "Amount :-";
            // 
            // tb_amt
            // 
            this.tb_amt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_amt.Location = new System.Drawing.Point(353, 361);
            this.tb_amt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_amt.Name = "tb_amt";
            this.tb_amt.Size = new System.Drawing.Size(198, 22);
            this.tb_amt.TabIndex = 3;
            // 
            // lbl_bal
            // 
            this.lbl_bal.AutoSize = true;
            this.lbl_bal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bal.Location = new System.Drawing.Point(199, 300);
            this.lbl_bal.Name = "lbl_bal";
            this.lbl_bal.Size = new System.Drawing.Size(86, 20);
            this.lbl_bal.TabIndex = 41;
            this.lbl_bal.Text = "Balance :-";
            // 
            // tb_bal
            // 
            this.tb_bal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_bal.Enabled = false;
            this.tb_bal.Location = new System.Drawing.Point(353, 300);
            this.tb_bal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_bal.Name = "tb_bal";
            this.tb_bal.Size = new System.Drawing.Size(198, 22);
            this.tb_bal.TabIndex = 23;
            // 
            // dg_sales_pay
            // 
            this.dg_sales_pay.AllowUserToOrderColumns = true;
            this.dg_sales_pay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dg_sales_pay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_sales_pay.Location = new System.Drawing.Point(697, 241);
            this.dg_sales_pay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dg_sales_pay.Name = "dg_sales_pay";
            this.dg_sales_pay.RowHeadersWidth = 51;
            this.dg_sales_pay.RowTemplate.Height = 24;
            this.dg_sales_pay.Size = new System.Drawing.Size(601, 319);
            this.dg_sales_pay.TabIndex = 50;
            this.dg_sales_pay.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_sales_pay_CellClick);
            this.dg_sales_pay.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // tb_cust_name
            // 
            this.tb_cust_name.AutoSize = true;
            this.tb_cust_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_cust_name.Location = new System.Drawing.Point(199, 240);
            this.tb_cust_name.Name = "tb_cust_name";
            this.tb_cust_name.Size = new System.Drawing.Size(93, 20);
            this.tb_cust_name.TabIndex = 51;
            this.tb_cust_name.Text = "Customer:-";
            // 
            // tb_paydet
            // 
            this.tb_paydet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_paydet.Location = new System.Drawing.Point(353, 481);
            this.tb_paydet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_paydet.Multiline = true;
            this.tb_paydet.Name = "tb_paydet";
            this.tb_paydet.Size = new System.Drawing.Size(198, 79);
            this.tb_paydet.TabIndex = 5;
            // 
            // btn_pay
            // 
            this.btn_pay.BackColor = System.Drawing.SystemColors.Window;
            this.btn_pay.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_pay.FlatAppearance.BorderSize = 2;
            this.btn_pay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_pay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_pay.Location = new System.Drawing.Point(203, 619);
            this.btn_pay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_pay.Name = "btn_pay";
            this.btn_pay.Size = new System.Drawing.Size(321, 49);
            this.btn_pay.TabIndex = 6;
            this.btn_pay.Text = "Submit";
            this.btn_pay.UseVisualStyleBackColor = false;
            this.btn_pay.Click += new System.EventHandler(this.btn_pay_Click_1);
            // 
            // tb_cust
            // 
            this.tb_cust.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_cust.Location = new System.Drawing.Point(353, 241);
            this.tb_cust.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_cust.Name = "tb_cust";
            this.tb_cust.Size = new System.Drawing.Size(198, 22);
            this.tb_cust.TabIndex = 1;
            this.tb_cust.TextChanged += new System.EventHandler(this.tb_cust_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(597, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(336, 48);
            this.label1.TabIndex = 52;
            this.label1.Text = "Sales Payments";
            // 
            // Customer_Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tb_cust);
            this.Controls.Add(this.btn_pay);
            this.Controls.Add(this.tb_paydet);
            this.Controls.Add(this.tb_cust_name);
            this.Controls.Add(this.dg_sales_pay);
            this.Controls.Add(this.lbl_details);
            this.Controls.Add(this.dt_sales);
            this.Controls.Add(this.cb_pay_mode);
            this.Controls.Add(this.lbl_pay_mode);
            this.Controls.Add(this.lbl_amt);
            this.Controls.Add(this.tb_amt);
            this.Controls.Add(this.lbl_bal);
            this.Controls.Add(this.tb_bal);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Customer_Payment";
            this.Text = "Customer_Payment";
            this.Load += new System.EventHandler(this.Customer_Payment_Load);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Customer_Payment_MouseClick);
            ((System.ComponentModel.ISupportInitialize)(this.dg_sales_pay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_details;
        private System.Windows.Forms.DateTimePicker dt_sales;
        private System.Windows.Forms.ComboBox cb_pay_mode;
        private System.Windows.Forms.Label lbl_pay_mode;
        private System.Windows.Forms.Label lbl_amt;
        private System.Windows.Forms.TextBox tb_amt;
        private System.Windows.Forms.Label lbl_bal;
        private System.Windows.Forms.TextBox tb_bal;
        private System.Windows.Forms.DataGridView dg_sales_pay;
        private System.Windows.Forms.Label tb_cust_name;
        private System.Windows.Forms.TextBox tb_paydet;
        private System.Windows.Forms.Button btn_pay;
        private System.Windows.Forms.TextBox tb_cust;
        private System.Windows.Forms.Label label1;
    }
}