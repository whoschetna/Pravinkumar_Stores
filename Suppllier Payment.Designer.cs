namespace Pravinkumar_Stores
{
    partial class Suplliers_Payment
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
            this.lbl_sup = new System.Windows.Forms.Label();
            this.tb_bal = new System.Windows.Forms.TextBox();
            this.lbl_bal = new System.Windows.Forms.Label();
            this.lbl_amt = new System.Windows.Forms.Label();
            this.tb_amt = new System.Windows.Forms.TextBox();
            this.lbl_pay_mode = new System.Windows.Forms.Label();
            this.cb_pay_mode = new System.Windows.Forms.ComboBox();
            this.dt_purchase = new System.Windows.Forms.DateTimePicker();
            this.lbl_details = new System.Windows.Forms.Label();
            this.tb_paydet = new System.Windows.Forms.TextBox();
            this.tb_sup = new System.Windows.Forms.TextBox();
            this.btn_pay = new System.Windows.Forms.Button();
            this.dg_sup_pay = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dg_sup_pay)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_sup
            // 
            this.lbl_sup.AutoSize = true;
            this.lbl_sup.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sup.Location = new System.Drawing.Point(220, 243);
            this.lbl_sup.Name = "lbl_sup";
            this.lbl_sup.Size = new System.Drawing.Size(95, 20);
            this.lbl_sup.TabIndex = 19;
            this.lbl_sup.Text = "Suppliers :-";
            this.lbl_sup.Click += new System.EventHandler(this.lbl_sup_Click);
            // 
            // tb_bal
            // 
            this.tb_bal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_bal.Enabled = false;
            this.tb_bal.Location = new System.Drawing.Point(386, 300);
            this.tb_bal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_bal.Name = "tb_bal";
            this.tb_bal.Size = new System.Drawing.Size(183, 22);
            this.tb_bal.TabIndex = 2;
            this.tb_bal.TextChanged += new System.EventHandler(this.tb_bal_TextChanged);
            // 
            // lbl_bal
            // 
            this.lbl_bal.AutoSize = true;
            this.lbl_bal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bal.Location = new System.Drawing.Point(220, 299);
            this.lbl_bal.Name = "lbl_bal";
            this.lbl_bal.Size = new System.Drawing.Size(86, 20);
            this.lbl_bal.TabIndex = 21;
            this.lbl_bal.Text = "Balance :-";
            // 
            // lbl_amt
            // 
            this.lbl_amt.AutoSize = true;
            this.lbl_amt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_amt.Location = new System.Drawing.Point(220, 358);
            this.lbl_amt.Name = "lbl_amt";
            this.lbl_amt.Size = new System.Drawing.Size(82, 20);
            this.lbl_amt.TabIndex = 23;
            this.lbl_amt.Text = "Amount :-";
            // 
            // tb_amt
            // 
            this.tb_amt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_amt.Location = new System.Drawing.Point(386, 359);
            this.tb_amt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_amt.Name = "tb_amt";
            this.tb_amt.Size = new System.Drawing.Size(183, 22);
            this.tb_amt.TabIndex = 3;
            this.tb_amt.TextChanged += new System.EventHandler(this.tb_amt_TextChanged);
            // 
            // lbl_pay_mode
            // 
            this.lbl_pay_mode.AutoSize = true;
            this.lbl_pay_mode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pay_mode.Location = new System.Drawing.Point(220, 419);
            this.lbl_pay_mode.Name = "lbl_pay_mode";
            this.lbl_pay_mode.Size = new System.Drawing.Size(136, 20);
            this.lbl_pay_mode.TabIndex = 25;
            this.lbl_pay_mode.Text = "Payment Mode :-";
            // 
            // cb_pay_mode
            // 
            this.cb_pay_mode.FormattingEnabled = true;
            this.cb_pay_mode.Items.AddRange(new object[] {
            "Cash",
            "UPI",
            "Cheque",
            "NEFT/RTGS"});
            this.cb_pay_mode.Location = new System.Drawing.Point(386, 419);
            this.cb_pay_mode.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_pay_mode.Name = "cb_pay_mode";
            this.cb_pay_mode.Size = new System.Drawing.Size(183, 24);
            this.cb_pay_mode.TabIndex = 4;
            // 
            // dt_purchase
            // 
            this.dt_purchase.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_purchase.Location = new System.Drawing.Point(978, 183);
            this.dt_purchase.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dt_purchase.Name = "dt_purchase";
            this.dt_purchase.Size = new System.Drawing.Size(200, 26);
            this.dt_purchase.TabIndex = 34;
            // 
            // lbl_details
            // 
            this.lbl_details.AutoSize = true;
            this.lbl_details.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_details.Location = new System.Drawing.Point(220, 479);
            this.lbl_details.Name = "lbl_details";
            this.lbl_details.Size = new System.Drawing.Size(148, 20);
            this.lbl_details.TabIndex = 37;
            this.lbl_details.Text = "Payment Details :-";
            // 
            // tb_paydet
            // 
            this.tb_paydet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_paydet.Location = new System.Drawing.Point(386, 480);
            this.tb_paydet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_paydet.Multiline = true;
            this.tb_paydet.Name = "tb_paydet";
            this.tb_paydet.Size = new System.Drawing.Size(183, 79);
            this.tb_paydet.TabIndex = 5;
            // 
            // tb_sup
            // 
            this.tb_sup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sup.Location = new System.Drawing.Point(386, 244);
            this.tb_sup.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_sup.Name = "tb_sup";
            this.tb_sup.Size = new System.Drawing.Size(183, 22);
            this.tb_sup.TabIndex = 1;
            this.tb_sup.TextChanged += new System.EventHandler(this.tb_sup_TextChanged);
            // 
            // btn_pay
            // 
            this.btn_pay.BackColor = System.Drawing.SystemColors.Window;
            this.btn_pay.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_pay.FlatAppearance.BorderSize = 2;
            this.btn_pay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_pay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_pay.Location = new System.Drawing.Point(224, 634);
            this.btn_pay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_pay.Name = "btn_pay";
            this.btn_pay.Size = new System.Drawing.Size(345, 49);
            this.btn_pay.TabIndex = 6;
            this.btn_pay.Text = "Submit";
            this.btn_pay.UseVisualStyleBackColor = false;
            this.btn_pay.Click += new System.EventHandler(this.btn_pay_Click);
            // 
            // dg_sup_pay
            // 
            this.dg_sup_pay.AllowUserToOrderColumns = true;
            this.dg_sup_pay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dg_sup_pay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_sup_pay.Location = new System.Drawing.Point(714, 243);
            this.dg_sup_pay.Name = "dg_sup_pay";
            this.dg_sup_pay.RowHeadersWidth = 51;
            this.dg_sup_pay.RowTemplate.Height = 24;
            this.dg_sup_pay.Size = new System.Drawing.Size(464, 316);
            this.dg_sup_pay.TabIndex = 38;
            this.dg_sup_pay.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_sup_pay_CellClick);
            this.dg_sup_pay.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(560, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(388, 48);
            this.label1.TabIndex = 39;
            this.label1.Text = "Purchase Payment";
            // 
            // Suplliers_Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dg_sup_pay);
            this.Controls.Add(this.btn_pay);
            this.Controls.Add(this.tb_sup);
            this.Controls.Add(this.lbl_details);
            this.Controls.Add(this.tb_paydet);
            this.Controls.Add(this.dt_purchase);
            this.Controls.Add(this.cb_pay_mode);
            this.Controls.Add(this.lbl_pay_mode);
            this.Controls.Add(this.lbl_amt);
            this.Controls.Add(this.tb_amt);
            this.Controls.Add(this.lbl_bal);
            this.Controls.Add(this.lbl_sup);
            this.Controls.Add(this.tb_bal);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Suplliers_Payment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Supplliers_Payment";
            this.Load += new System.EventHandler(this.Suplliers_Payment_Load);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Suplliers_Payment_MouseClick);
            ((System.ComponentModel.ISupportInitialize)(this.dg_sup_pay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_sup;
        private System.Windows.Forms.TextBox tb_bal;
        private System.Windows.Forms.Label lbl_bal;
        private System.Windows.Forms.Label lbl_amt;
        private System.Windows.Forms.TextBox tb_amt;
        private System.Windows.Forms.Label lbl_pay_mode;
        private System.Windows.Forms.ComboBox cb_pay_mode;
        private System.Windows.Forms.DateTimePicker dt_purchase;
        private System.Windows.Forms.Label lbl_details;
        private System.Windows.Forms.TextBox tb_paydet;
        private System.Windows.Forms.TextBox tb_sup;
        private System.Windows.Forms.Button btn_pay;
        private System.Windows.Forms.DataGridView dg_sup_pay;
        private System.Windows.Forms.Label label1;
    }
}