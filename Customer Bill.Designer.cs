namespace Pravinkumar_Stores
{
    partial class Customer_Bill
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
            this.cb_paymode = new System.Windows.Forms.ComboBox();
            this.lbl_mode = new System.Windows.Forms.Label();
            this.cb_status = new System.Windows.Forms.ComboBox();
            this.lbl_status = new System.Windows.Forms.Label();
            this.tb_total = new System.Windows.Forms.TextBox();
            this.lbl_total = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tb_stkqty = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_item = new System.Windows.Forms.Label();
            this.tb_item = new System.Windows.Forms.TextBox();
            this.tb_qty = new System.Windows.Forms.TextBox();
            this.tb_rate = new System.Windows.Forms.TextBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.lbl_rate = new System.Windows.Forms.Label();
            this.lbl_qty = new System.Windows.Forms.Label();
            this.dt_payment = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tb_details = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Item = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_bal = new System.Windows.Forms.Label();
            this.tb_bal = new System.Windows.Forms.TextBox();
            this.lbl_cust = new System.Windows.Forms.Label();
            this.tb_cust = new System.Windows.Forms.TextBox();
            this.lbl_bill_id = new System.Windows.Forms.Label();
            this.tb_cid = new System.Windows.Forms.TextBox();
            this.btn_save = new System.Windows.Forms.Button();
            this.lbl_st = new System.Windows.Forms.Label();
            this.rb_new = new System.Windows.Forms.RadioButton();
            this.rb_ex = new System.Windows.Forms.RadioButton();
            this.lbl_phn = new System.Windows.Forms.Label();
            this.tb_phn = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbl_ph_var = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lbl_storeno = new System.Windows.Forms.Label();
            this.lbl_addr = new System.Windows.Forms.Label();
            this.lbl_store = new System.Windows.Forms.Label();
            this.btn_print = new System.Windows.Forms.Button();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_details
            // 
            this.lbl_details.AutoSize = true;
            this.lbl_details.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_details.Location = new System.Drawing.Point(13, 111);
            this.lbl_details.Name = "lbl_details";
            this.lbl_details.Size = new System.Drawing.Size(73, 20);
            this.lbl_details.TabIndex = 16;
            this.lbl_details.Text = "Details:-";
            // 
            // cb_paymode
            // 
            this.cb_paymode.FormattingEnabled = true;
            this.cb_paymode.Items.AddRange(new object[] {
            "Cash",
            "UPI",
            "Cheque",
            "NEFT/RTGS"});
            this.cb_paymode.Location = new System.Drawing.Point(132, 70);
            this.cb_paymode.Name = "cb_paymode";
            this.cb_paymode.Size = new System.Drawing.Size(125, 24);
            this.cb_paymode.TabIndex = 9;
            this.cb_paymode.SelectedIndexChanged += new System.EventHandler(this.cb_paymode_SelectedIndexChanged);
            // 
            // lbl_mode
            // 
            this.lbl_mode.AutoSize = true;
            this.lbl_mode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mode.Location = new System.Drawing.Point(13, 70);
            this.lbl_mode.Name = "lbl_mode";
            this.lbl_mode.Size = new System.Drawing.Size(94, 20);
            this.lbl_mode.TabIndex = 14;
            this.lbl_mode.Text = "Pay Mode:-";
            // 
            // cb_status
            // 
            this.cb_status.FormattingEnabled = true;
            this.cb_status.Items.AddRange(new object[] {
            "Paid",
            "Credit"});
            this.cb_status.Location = new System.Drawing.Point(132, 27);
            this.cb_status.Name = "cb_status";
            this.cb_status.Size = new System.Drawing.Size(125, 24);
            this.cb_status.TabIndex = 8;
            this.cb_status.SelectedIndexChanged += new System.EventHandler(this.cb_status_SelectedIndexChanged);
            // 
            // lbl_status
            // 
            this.lbl_status.AutoSize = true;
            this.lbl_status.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_status.Location = new System.Drawing.Point(13, 27);
            this.lbl_status.Name = "lbl_status";
            this.lbl_status.Size = new System.Drawing.Size(73, 20);
            this.lbl_status.TabIndex = 12;
            this.lbl_status.Text = "Status :-";
            // 
            // tb_total
            // 
            this.tb_total.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_total.Enabled = false;
            this.tb_total.Location = new System.Drawing.Point(132, 209);
            this.tb_total.Name = "tb_total";
            this.tb_total.Size = new System.Drawing.Size(125, 22);
            this.tb_total.TabIndex = 1;
            this.tb_total.Text = "0";
            // 
            // lbl_total
            // 
            this.lbl_total.AutoSize = true;
            this.lbl_total.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_total.Location = new System.Drawing.Point(13, 209);
            this.lbl_total.Name = "lbl_total";
            this.lbl_total.Size = new System.Drawing.Size(113, 20);
            this.lbl_total.TabIndex = 0;
            this.lbl_total.Text = "Grand Total :-";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.tb_stkqty);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.lbl_item);
            this.panel2.Controls.Add(this.tb_item);
            this.panel2.Controls.Add(this.tb_qty);
            this.panel2.Controls.Add(this.tb_rate);
            this.panel2.Controls.Add(this.btn_add);
            this.panel2.Controls.Add(this.lbl_rate);
            this.panel2.Controls.Add(this.lbl_qty);
            this.panel2.Location = new System.Drawing.Point(16, 314);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1106, 49);
            this.panel2.TabIndex = 37;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // tb_stkqty
            // 
            this.tb_stkqty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_stkqty.Enabled = false;
            this.tb_stkqty.Location = new System.Drawing.Point(853, 15);
            this.tb_stkqty.Name = "tb_stkqty";
            this.tb_stkqty.Size = new System.Drawing.Size(101, 22);
            this.tb_stkqty.TabIndex = 28;
            this.tb_stkqty.Text = "0";
            this.tb_stkqty.TextChanged += new System.EventHandler(this.tb_stkqty_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(727, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 20);
            this.label1.TabIndex = 29;
            this.label1.Text = "Stk. Quantity :-";
            // 
            // lbl_item
            // 
            this.lbl_item.AutoSize = true;
            this.lbl_item.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_item.Location = new System.Drawing.Point(5, 12);
            this.lbl_item.Name = "lbl_item";
            this.lbl_item.Size = new System.Drawing.Size(57, 20);
            this.lbl_item.TabIndex = 23;
            this.lbl_item.Text = "Item :-";
            this.lbl_item.Click += new System.EventHandler(this.lbl_item_Click);
            // 
            // tb_item
            // 
            this.tb_item.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_item.Location = new System.Drawing.Point(76, 13);
            this.tb_item.Name = "tb_item";
            this.tb_item.Size = new System.Drawing.Size(238, 22);
            this.tb_item.TabIndex = 3;
            this.tb_item.TextChanged += new System.EventHandler(this.tb_item_TextChanged);
            // 
            // tb_qty
            // 
            this.tb_qty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_qty.Location = new System.Drawing.Point(609, 15);
            this.tb_qty.Name = "tb_qty";
            this.tb_qty.Size = new System.Drawing.Size(101, 22);
            this.tb_qty.TabIndex = 5;
            this.tb_qty.Text = "0";
            this.tb_qty.TextChanged += new System.EventHandler(this.tb_qty_TextChanged);
            // 
            // tb_rate
            // 
            this.tb_rate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_rate.Location = new System.Drawing.Point(403, 15);
            this.tb_rate.Name = "tb_rate";
            this.tb_rate.Size = new System.Drawing.Size(101, 22);
            this.tb_rate.TabIndex = 4;
            this.tb_rate.Text = "0";
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.SystemColors.Window;
            this.btn_add.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_add.FlatAppearance.BorderSize = 2;
            this.btn_add.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btn_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_add.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.Location = new System.Drawing.Point(979, 5);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(115, 38);
            this.btn_add.TabIndex = 6;
            this.btn_add.Text = "Add";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // lbl_rate
            // 
            this.lbl_rate.AutoSize = true;
            this.lbl_rate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_rate.Location = new System.Drawing.Point(337, 15);
            this.lbl_rate.Name = "lbl_rate";
            this.lbl_rate.Size = new System.Drawing.Size(60, 20);
            this.lbl_rate.TabIndex = 25;
            this.lbl_rate.Text = "Rate :-";
            // 
            // lbl_qty
            // 
            this.lbl_qty.AutoSize = true;
            this.lbl_qty.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_qty.Location = new System.Drawing.Point(516, 15);
            this.lbl_qty.Name = "lbl_qty";
            this.lbl_qty.Size = new System.Drawing.Size(87, 20);
            this.lbl_qty.TabIndex = 27;
            this.lbl_qty.Text = "Quantity :-";
            // 
            // dt_payment
            // 
            this.dt_payment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_payment.Location = new System.Drawing.Point(592, 151);
            this.dt_payment.Name = "dt_payment";
            this.dt_payment.Size = new System.Drawing.Size(209, 26);
            this.dt_payment.TabIndex = 44;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tb_details);
            this.panel1.Controls.Add(this.lbl_details);
            this.panel1.Controls.Add(this.cb_paymode);
            this.panel1.Controls.Add(this.lbl_mode);
            this.panel1.Controls.Add(this.cb_status);
            this.panel1.Controls.Add(this.lbl_status);
            this.panel1.Controls.Add(this.tb_total);
            this.panel1.Controls.Add(this.lbl_total);
            this.panel1.Location = new System.Drawing.Point(554, 369);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(267, 260);
            this.panel1.TabIndex = 43;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // tb_details
            // 
            this.tb_details.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_details.Location = new System.Drawing.Point(132, 111);
            this.tb_details.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_details.Multiline = true;
            this.tb_details.Name = "tb_details";
            this.tb_details.Size = new System.Drawing.Size(125, 68);
            this.tb_details.TabIndex = 17;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Item,
            this.Qty,
            this.Rate,
            this.Amount});
            this.dataGridView1.Location = new System.Drawing.Point(23, 369);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(525, 260);
            this.dataGridView1.TabIndex = 42;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Item
            // 
            this.Item.FillWeight = 213.9037F;
            this.Item.HeaderText = "Item";
            this.Item.MinimumWidth = 6;
            this.Item.Name = "Item";
            // 
            // Qty
            // 
            this.Qty.FillWeight = 62.03209F;
            this.Qty.HeaderText = "Qty";
            this.Qty.MinimumWidth = 6;
            this.Qty.Name = "Qty";
            // 
            // Rate
            // 
            this.Rate.FillWeight = 62.03209F;
            this.Rate.HeaderText = "Rate";
            this.Rate.MinimumWidth = 6;
            this.Rate.Name = "Rate";
            // 
            // Amount
            // 
            this.Amount.FillWeight = 62.03209F;
            this.Amount.HeaderText = "Amount";
            this.Amount.MinimumWidth = 6;
            this.Amount.Name = "Amount";
            // 
            // lbl_bal
            // 
            this.lbl_bal.AutoSize = true;
            this.lbl_bal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bal.Location = new System.Drawing.Point(28, 280);
            this.lbl_bal.Name = "lbl_bal";
            this.lbl_bal.Size = new System.Drawing.Size(86, 20);
            this.lbl_bal.TabIndex = 40;
            this.lbl_bal.Text = "Balance :-";
            // 
            // tb_bal
            // 
            this.tb_bal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_bal.Enabled = false;
            this.tb_bal.Location = new System.Drawing.Point(132, 281);
            this.tb_bal.Name = "tb_bal";
            this.tb_bal.Size = new System.Drawing.Size(118, 22);
            this.tb_bal.TabIndex = 36;
            // 
            // lbl_cust
            // 
            this.lbl_cust.AutoSize = true;
            this.lbl_cust.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cust.Location = new System.Drawing.Point(28, 240);
            this.lbl_cust.Name = "lbl_cust";
            this.lbl_cust.Size = new System.Drawing.Size(98, 20);
            this.lbl_cust.TabIndex = 39;
            this.lbl_cust.Text = "Customer :-";
            // 
            // tb_cust
            // 
            this.tb_cust.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.tb_cust.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.tb_cust.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_cust.Location = new System.Drawing.Point(132, 241);
            this.tb_cust.Name = "tb_cust";
            this.tb_cust.Size = new System.Drawing.Size(404, 22);
            this.tb_cust.TabIndex = 1;
            this.tb_cust.TextChanged += new System.EventHandler(this.tb_cust_TextChanged);
            // 
            // lbl_bill_id
            // 
            this.lbl_bill_id.AutoSize = true;
            this.lbl_bill_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bill_id.Location = new System.Drawing.Point(28, 200);
            this.lbl_bill_id.Name = "lbl_bill_id";
            this.lbl_bill_id.Size = new System.Drawing.Size(67, 20);
            this.lbl_bill_id.TabIndex = 38;
            this.lbl_bill_id.Text = "Bill Id :-";
            // 
            // tb_cid
            // 
            this.tb_cid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_cid.Enabled = false;
            this.tb_cid.Location = new System.Drawing.Point(132, 201);
            this.tb_cid.Name = "tb_cid";
            this.tb_cid.Size = new System.Drawing.Size(118, 22);
            this.tb_cid.TabIndex = 1;
            this.tb_cid.TextChanged += new System.EventHandler(this.tb_cid_TextChanged);
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.SystemColors.Window;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_save.FlatAppearance.BorderSize = 2;
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.Location = new System.Drawing.Point(481, 709);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(115, 38);
            this.btn_save.TabIndex = 10;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click_1);
            // 
            // lbl_st
            // 
            this.lbl_st.AutoSize = true;
            this.lbl_st.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_st.Location = new System.Drawing.Point(3, 5);
            this.lbl_st.Name = "lbl_st";
            this.lbl_st.Size = new System.Drawing.Size(78, 20);
            this.lbl_st.TabIndex = 45;
            this.lbl_st.Text = "Status :- ";
            // 
            // rb_new
            // 
            this.rb_new.AutoSize = true;
            this.rb_new.Checked = true;
            this.rb_new.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_new.Location = new System.Drawing.Point(87, 5);
            this.rb_new.Name = "rb_new";
            this.rb_new.Size = new System.Drawing.Size(63, 24);
            this.rb_new.TabIndex = 46;
            this.rb_new.TabStop = true;
            this.rb_new.Text = "New";
            this.rb_new.UseVisualStyleBackColor = true;
            this.rb_new.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rb_ex
            // 
            this.rb_ex.AutoSize = true;
            this.rb_ex.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_ex.Location = new System.Drawing.Point(165, 5);
            this.rb_ex.Name = "rb_ex";
            this.rb_ex.Size = new System.Drawing.Size(89, 24);
            this.rb_ex.TabIndex = 47;
            this.rb_ex.Text = "Existing";
            this.rb_ex.UseVisualStyleBackColor = true;
            // 
            // lbl_phn
            // 
            this.lbl_phn.AutoSize = true;
            this.lbl_phn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_phn.Location = new System.Drawing.Point(344, 281);
            this.lbl_phn.Name = "lbl_phn";
            this.lbl_phn.Size = new System.Drawing.Size(77, 20);
            this.lbl_phn.TabIndex = 49;
            this.lbl_phn.Text = "Phone :- ";
            // 
            // tb_phn
            // 
            this.tb_phn.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.tb_phn.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.tb_phn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_phn.Location = new System.Drawing.Point(436, 281);
            this.tb_phn.Name = "tb_phn";
            this.tb_phn.Size = new System.Drawing.Size(190, 22);
            this.tb_phn.TabIndex = 2;
            this.tb_phn.TextChanged += new System.EventHandler(this.tb_phn_TextChanged);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel2);
            this.panel3.Controls.Add(this.lbl_ph_var);
            this.panel3.Controls.Add(this.panel5);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Controls.Add(this.lbl_storeno);
            this.panel3.Controls.Add(this.lbl_addr);
            this.panel3.Controls.Add(this.lbl_store);
            this.panel3.Controls.Add(this.lbl_phn);
            this.panel3.Controls.Add(this.tb_phn);
            this.panel3.Controls.Add(this.dt_payment);
            this.panel3.Controls.Add(this.panel1);
            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.Controls.Add(this.lbl_bal);
            this.panel3.Controls.Add(this.tb_bal);
            this.panel3.Controls.Add(this.lbl_cust);
            this.panel3.Controls.Add(this.tb_cust);
            this.panel3.Controls.Add(this.lbl_bill_id);
            this.panel3.Controls.Add(this.tb_cid);
            this.panel3.Location = new System.Drawing.Point(155, 47);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1130, 639);
            this.panel3.TabIndex = 50;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // lbl_ph_var
            // 
            this.lbl_ph_var.AutoSize = true;
            this.lbl_ph_var.ForeColor = System.Drawing.Color.Red;
            this.lbl_ph_var.Location = new System.Drawing.Point(647, 285);
            this.lbl_ph_var.Name = "lbl_ph_var";
            this.lbl_ph_var.Size = new System.Drawing.Size(154, 16);
            this.lbl_ph_var.TabIndex = 55;
            this.lbl_ph_var.Text = "Please Enter Correct No.";
            this.lbl_ph_var.Visible = false;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.lbl_st);
            this.panel5.Controls.Add(this.rb_new);
            this.panel5.Controls.Add(this.rb_ex);
            this.panel5.Location = new System.Drawing.Point(32, 161);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(294, 36);
            this.panel5.TabIndex = 54;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Black;
            this.panel4.Location = new System.Drawing.Point(16, 143);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(795, 2);
            this.panel4.TabIndex = 53;
            // 
            // lbl_storeno
            // 
            this.lbl_storeno.AutoSize = true;
            this.lbl_storeno.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_storeno.Location = new System.Drawing.Point(371, 115);
            this.lbl_storeno.Name = "lbl_storeno";
            this.lbl_storeno.Size = new System.Drawing.Size(147, 25);
            this.lbl_storeno.TabIndex = 52;
            this.lbl_storeno.Text = "फोन नं. - ********81";
            // 
            // lbl_addr
            // 
            this.lbl_addr.AutoSize = true;
            this.lbl_addr.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_addr.Location = new System.Drawing.Point(260, 75);
            this.lbl_addr.Name = "lbl_addr";
            this.lbl_addr.Size = new System.Drawing.Size(311, 29);
            this.lbl_addr.TabIndex = 51;
            this.lbl_addr.Text = "३५०० अ, ****, **** नाका, रत्नागिरी.";
            this.lbl_addr.Click += new System.EventHandler(this.lbl_addr_Click);
            // 
            // lbl_store
            // 
            this.lbl_store.AutoSize = true;
            this.lbl_store.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_store.Location = new System.Drawing.Point(285, 36);
            this.lbl_store.Name = "lbl_store";
            this.lbl_store.Size = new System.Drawing.Size(334, 39);
            this.lbl_store.TabIndex = 50;
            this.lbl_store.Text = "प्रविणकुमार जनरल स्टोअर्स";
            // 
            // btn_print
            // 
            this.btn_print.BackColor = System.Drawing.SystemColors.Window;
            this.btn_print.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_print.FlatAppearance.BorderSize = 2;
            this.btn_print.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_print.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_print.Location = new System.Drawing.Point(637, 709);
            this.btn_print.Name = "btn_print";
            this.btn_print.Size = new System.Drawing.Size(119, 38);
            this.btn_print.TabIndex = 11;
            this.btn_print.Text = "Print";
            this.btn_print.UseVisualStyleBackColor = false;
            this.btn_print.Click += new System.EventHandler(this.btn_print_Click);
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(499, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(204, 48);
            this.label2.TabIndex = 52;
            this.label2.Text = "Sales Bill";
            // 
            // Customer_Bill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 826);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_print);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btn_save);
            this.Name = "Customer_Bill";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer_Bill";
            this.Load += new System.EventHandler(this.Customer_Bill_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbl_details;
        private System.Windows.Forms.ComboBox cb_paymode;
        private System.Windows.Forms.Label lbl_mode;
        private System.Windows.Forms.ComboBox cb_status;
        private System.Windows.Forms.Label lbl_status;
        private System.Windows.Forms.TextBox tb_total;
        private System.Windows.Forms.Label lbl_total;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox tb_item;
        private System.Windows.Forms.TextBox tb_qty;
        private System.Windows.Forms.TextBox tb_rate;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Label lbl_rate;
        private System.Windows.Forms.Label lbl_qty;
        private System.Windows.Forms.DateTimePicker dt_payment;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbl_bal;
        private System.Windows.Forms.TextBox tb_bal;
        private System.Windows.Forms.Label lbl_cust;
        private System.Windows.Forms.TextBox tb_cust;
        private System.Windows.Forms.Label lbl_bill_id;
        private System.Windows.Forms.TextBox tb_cid;
        
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Label lbl_item;
        private System.Windows.Forms.Label lbl_st;
        private System.Windows.Forms.RadioButton rb_new;
        private System.Windows.Forms.RadioButton rb_ex;
        private System.Windows.Forms.Label lbl_phn;
        private System.Windows.Forms.TextBox tb_phn;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btn_print;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.TextBox tb_stkqty;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_store;
        private System.Windows.Forms.Label lbl_addr;
        private System.Windows.Forms.Label lbl_storeno;
        private System.Windows.Forms.TextBox tb_details;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lbl_ph_var;
        private System.Windows.Forms.DataGridViewTextBoxColumn Item;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
    }
}