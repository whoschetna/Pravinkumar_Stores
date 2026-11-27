namespace Pravinkumar_Stores
{
    partial class Supplier_Bill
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
            this.tb_sid = new System.Windows.Forms.TextBox();
            this.lbl_bill_id = new System.Windows.Forms.Label();
            this.lbl_sup = new System.Windows.Forms.Label();
            this.tb_sup = new System.Windows.Forms.TextBox();
            this.lbl_bal = new System.Windows.Forms.Label();
            this.tb_bal = new System.Windows.Forms.TextBox();
            this.lbl_item = new System.Windows.Forms.Label();
            this.tb_item = new System.Windows.Forms.TextBox();
            this.lbl_rate = new System.Windows.Forms.Label();
            this.tb_rate = new System.Windows.Forms.TextBox();
            this.lbl_qty = new System.Windows.Forms.Label();
            this.tb_qty = new System.Windows.Forms.TextBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Item = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tb_details = new System.Windows.Forms.TextBox();
            this.lbl_details = new System.Windows.Forms.Label();
            this.cb_paymode = new System.Windows.Forms.ComboBox();
            this.lbl_mode = new System.Windows.Forms.Label();
            this.cb_status = new System.Windows.Forms.ComboBox();
            this.lbl_status = new System.Windows.Forms.Label();
            this.tb_disc = new System.Windows.Forms.TextBox();
            this.lbl_Disc = new System.Windows.Forms.Label();
            this.tb_net = new System.Windows.Forms.TextBox();
            this.lbl_net = new System.Windows.Forms.Label();
            this.tb_gross = new System.Windows.Forms.TextBox();
            this.lbl_gross = new System.Windows.Forms.Label();
            this.tb_tot_sgst = new System.Windows.Forms.TextBox();
            this.lblsgst = new System.Windows.Forms.Label();
            this.tb_tot_cgst = new System.Windows.Forms.TextBox();
            this.lblcgst = new System.Windows.Forms.Label();
            this.tb_total = new System.Windows.Forms.TextBox();
            this.lbl_total = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tb_sgst = new System.Windows.Forms.TextBox();
            this.lbl_sgst = new System.Windows.Forms.Label();
            this.tb_cgst = new System.Windows.Forms.TextBox();
            this.lbl_cgst = new System.Windows.Forms.Label();
            this.dt_purchase = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tb_sid
            // 
            this.tb_sid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sid.Enabled = false;
            this.tb_sid.Location = new System.Drawing.Point(201, 109);
            this.tb_sid.Name = "tb_sid";
            this.tb_sid.Size = new System.Drawing.Size(118, 22);
            this.tb_sid.TabIndex = 1;
            this.tb_sid.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lbl_bill_id
            // 
            this.lbl_bill_id.AutoSize = true;
            this.lbl_bill_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bill_id.Location = new System.Drawing.Point(99, 109);
            this.lbl_bill_id.Name = "lbl_bill_id";
            this.lbl_bill_id.Size = new System.Drawing.Size(67, 20);
            this.lbl_bill_id.TabIndex = 17;
            this.lbl_bill_id.Text = "Bill Id :-";
            this.lbl_bill_id.Click += new System.EventHandler(this.lbl_bill_id_Click);
            // 
            // lbl_sup
            // 
            this.lbl_sup.AutoSize = true;
            this.lbl_sup.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sup.Location = new System.Drawing.Point(99, 159);
            this.lbl_sup.Name = "lbl_sup";
            this.lbl_sup.Size = new System.Drawing.Size(86, 20);
            this.lbl_sup.TabIndex = 19;
            this.lbl_sup.Text = "Supplier :-";
            this.lbl_sup.Click += new System.EventHandler(this.label1_Click);
            // 
            // tb_sup
            // 
            this.tb_sup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.tb_sup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.tb_sup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sup.Location = new System.Drawing.Point(201, 159);
            this.tb_sup.Name = "tb_sup";
            this.tb_sup.Size = new System.Drawing.Size(372, 22);
            this.tb_sup.TabIndex = 2;
            this.tb_sup.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // lbl_bal
            // 
            this.lbl_bal.AutoSize = true;
            this.lbl_bal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bal.Location = new System.Drawing.Point(99, 208);
            this.lbl_bal.Name = "lbl_bal";
            this.lbl_bal.Size = new System.Drawing.Size(86, 20);
            this.lbl_bal.TabIndex = 21;
            this.lbl_bal.Text = "Balance :-";
            this.lbl_bal.Click += new System.EventHandler(this.lbl_bal_Click);
            // 
            // tb_bal
            // 
            this.tb_bal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_bal.Enabled = false;
            this.tb_bal.Location = new System.Drawing.Point(201, 208);
            this.tb_bal.Name = "tb_bal";
            this.tb_bal.Size = new System.Drawing.Size(118, 22);
            this.tb_bal.TabIndex = 3;
            this.tb_bal.TextChanged += new System.EventHandler(this.tb_bal_TextChanged);
            // 
            // lbl_item
            // 
            this.lbl_item.AutoSize = true;
            this.lbl_item.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_item.Location = new System.Drawing.Point(28, 29);
            this.lbl_item.Name = "lbl_item";
            this.lbl_item.Size = new System.Drawing.Size(57, 20);
            this.lbl_item.TabIndex = 23;
            this.lbl_item.Text = "Item :-";
            this.lbl_item.Click += new System.EventHandler(this.lbl_item_Click);
            // 
            // tb_item
            // 
            this.tb_item.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_item.Location = new System.Drawing.Point(91, 27);
            this.tb_item.Name = "tb_item";
            this.tb_item.Size = new System.Drawing.Size(229, 22);
            this.tb_item.TabIndex = 4;
            this.tb_item.TextChanged += new System.EventHandler(this.tb_item_TextChanged);
            // 
            // lbl_rate
            // 
            this.lbl_rate.AutoSize = true;
            this.lbl_rate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_rate.Location = new System.Drawing.Point(360, 29);
            this.lbl_rate.Name = "lbl_rate";
            this.lbl_rate.Size = new System.Drawing.Size(60, 20);
            this.lbl_rate.TabIndex = 25;
            this.lbl_rate.Text = "Rate :-";
            this.lbl_rate.Click += new System.EventHandler(this.lbl_rate_Click);
            // 
            // tb_rate
            // 
            this.tb_rate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_rate.Location = new System.Drawing.Point(437, 27);
            this.tb_rate.Name = "tb_rate";
            this.tb_rate.Size = new System.Drawing.Size(101, 22);
            this.tb_rate.TabIndex = 5;
            this.tb_rate.TextChanged += new System.EventHandler(this.tb_rate_TextChanged);
            // 
            // lbl_qty
            // 
            this.lbl_qty.AutoSize = true;
            this.lbl_qty.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_qty.Location = new System.Drawing.Point(587, 29);
            this.lbl_qty.Name = "lbl_qty";
            this.lbl_qty.Size = new System.Drawing.Size(87, 20);
            this.lbl_qty.TabIndex = 27;
            this.lbl_qty.Text = "Quantity :-";
            this.lbl_qty.Click += new System.EventHandler(this.lbl_qty_Click);
            // 
            // tb_qty
            // 
            this.tb_qty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_qty.Location = new System.Drawing.Point(680, 27);
            this.tb_qty.Name = "tb_qty";
            this.tb_qty.Size = new System.Drawing.Size(105, 22);
            this.tb_qty.TabIndex = 6;
            this.tb_qty.TextChanged += new System.EventHandler(this.textBox2_TextChanged_1);
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.SystemColors.Window;
            this.btn_add.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_add.FlatAppearance.BorderSize = 2;
            this.btn_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_add.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.Location = new System.Drawing.Point(835, 19);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(115, 38);
            this.btn_add.TabIndex = 7;
            this.btn_add.Text = "Add";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.SystemColors.Window;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_save.FlatAppearance.BorderSize = 2;
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.Location = new System.Drawing.Point(534, 708);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(115, 38);
            this.btn_save.TabIndex = 11;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Item,
            this.Qty,
            this.Rate,
            this.Amount,
            this.CGST,
            this.SGST,
            this.Total});
            this.dataGridView1.Location = new System.Drawing.Point(97, 393);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(999, 295);
            this.dataGridView1.TabIndex = 30;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Item
            // 
            this.Item.HeaderText = "Item";
            this.Item.MinimumWidth = 6;
            this.Item.Name = "Item";
            // 
            // Qty
            // 
            this.Qty.HeaderText = "Qty";
            this.Qty.MinimumWidth = 6;
            this.Qty.Name = "Qty";
            // 
            // Rate
            // 
            this.Rate.HeaderText = "Rate";
            this.Rate.MinimumWidth = 6;
            this.Rate.Name = "Rate";
            // 
            // Amount
            // 
            this.Amount.HeaderText = "Amount";
            this.Amount.MinimumWidth = 6;
            this.Amount.Name = "Amount";
            // 
            // CGST
            // 
            this.CGST.HeaderText = "CGST";
            this.CGST.MinimumWidth = 6;
            this.CGST.Name = "CGST";
            // 
            // SGST
            // 
            this.SGST.HeaderText = "SGST";
            this.SGST.MinimumWidth = 6;
            this.SGST.Name = "SGST";
            // 
            // Total
            // 
            this.Total.HeaderText = "Total";
            this.Total.MinimumWidth = 6;
            this.Total.Name = "Total";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tb_details);
            this.panel1.Controls.Add(this.lbl_details);
            this.panel1.Controls.Add(this.cb_paymode);
            this.panel1.Controls.Add(this.lbl_mode);
            this.panel1.Controls.Add(this.cb_status);
            this.panel1.Controls.Add(this.lbl_status);
            this.panel1.Controls.Add(this.tb_disc);
            this.panel1.Controls.Add(this.lbl_Disc);
            this.panel1.Controls.Add(this.tb_net);
            this.panel1.Controls.Add(this.lbl_net);
            this.panel1.Controls.Add(this.tb_gross);
            this.panel1.Controls.Add(this.lbl_gross);
            this.panel1.Controls.Add(this.tb_tot_sgst);
            this.panel1.Controls.Add(this.lblsgst);
            this.panel1.Controls.Add(this.tb_tot_cgst);
            this.panel1.Controls.Add(this.lblcgst);
            this.panel1.Controls.Add(this.tb_total);
            this.panel1.Controls.Add(this.lbl_total);
            this.panel1.Location = new System.Drawing.Point(1121, 261);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(381, 427);
            this.panel1.TabIndex = 8;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // tb_details
            // 
            this.tb_details.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_details.Location = new System.Drawing.Point(149, 330);
            this.tb_details.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_details.Multiline = true;
            this.tb_details.Name = "tb_details";
            this.tb_details.Size = new System.Drawing.Size(198, 79);
            this.tb_details.TabIndex = 68;
            // 
            // lbl_details
            // 
            this.lbl_details.AutoSize = true;
            this.lbl_details.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_details.Location = new System.Drawing.Point(30, 329);
            this.lbl_details.Name = "lbl_details";
            this.lbl_details.Size = new System.Drawing.Size(73, 20);
            this.lbl_details.TabIndex = 16;
            this.lbl_details.Text = "Details:-";
            this.lbl_details.Click += new System.EventHandler(this.lbl_details_Click);
            // 
            // cb_paymode
            // 
            this.cb_paymode.FormattingEnabled = true;
            this.cb_paymode.Items.AddRange(new object[] {
            "Cash",
            "UPI",
            "Cheque",
            "NEFT/RTGS"});
            this.cb_paymode.Location = new System.Drawing.Point(149, 290);
            this.cb_paymode.Name = "cb_paymode";
            this.cb_paymode.Size = new System.Drawing.Size(198, 24);
            this.cb_paymode.TabIndex = 10;
            this.cb_paymode.SelectedIndexChanged += new System.EventHandler(this.cb_paymode_SelectedIndexChanged);
            // 
            // lbl_mode
            // 
            this.lbl_mode.AutoSize = true;
            this.lbl_mode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mode.Location = new System.Drawing.Point(30, 290);
            this.lbl_mode.Name = "lbl_mode";
            this.lbl_mode.Size = new System.Drawing.Size(94, 20);
            this.lbl_mode.TabIndex = 14;
            this.lbl_mode.Text = "Pay Mode:-";
            this.lbl_mode.Click += new System.EventHandler(this.lbl_mode_Click);
            // 
            // cb_status
            // 
            this.cb_status.FormattingEnabled = true;
            this.cb_status.Items.AddRange(new object[] {
            "Paid",
            "Credit"});
            this.cb_status.Location = new System.Drawing.Point(149, 251);
            this.cb_status.Name = "cb_status";
            this.cb_status.Size = new System.Drawing.Size(198, 24);
            this.cb_status.TabIndex = 9;
            this.cb_status.SelectedIndexChanged += new System.EventHandler(this.cb_status_SelectedIndexChanged);
            // 
            // lbl_status
            // 
            this.lbl_status.AutoSize = true;
            this.lbl_status.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_status.Location = new System.Drawing.Point(30, 251);
            this.lbl_status.Name = "lbl_status";
            this.lbl_status.Size = new System.Drawing.Size(73, 20);
            this.lbl_status.TabIndex = 12;
            this.lbl_status.Text = "Status :-";
            this.lbl_status.Click += new System.EventHandler(this.lbl_status_Click);
            // 
            // tb_disc
            // 
            this.tb_disc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_disc.Location = new System.Drawing.Point(149, 177);
            this.tb_disc.Name = "tb_disc";
            this.tb_disc.Size = new System.Drawing.Size(198, 22);
            this.tb_disc.TabIndex = 91;
            this.tb_disc.Text = "0";
            this.tb_disc.TextChanged += new System.EventHandler(this.tb_disc_TextChanged);
            // 
            // lbl_Disc
            // 
            this.lbl_Disc.AutoSize = true;
            this.lbl_Disc.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Disc.Location = new System.Drawing.Point(30, 176);
            this.lbl_Disc.Name = "lbl_Disc";
            this.lbl_Disc.Size = new System.Drawing.Size(92, 20);
            this.lbl_Disc.TabIndex = 10;
            this.lbl_Disc.Text = "Discount :-";
            this.lbl_Disc.Click += new System.EventHandler(this.lbl_Disc_Click);
            // 
            // tb_net
            // 
            this.tb_net.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_net.Enabled = false;
            this.tb_net.Location = new System.Drawing.Point(149, 214);
            this.tb_net.Name = "tb_net";
            this.tb_net.Size = new System.Drawing.Size(198, 22);
            this.tb_net.TabIndex = 95;
            this.tb_net.Text = "0";
            this.tb_net.TextChanged += new System.EventHandler(this.tb_net_TextChanged);
            // 
            // lbl_net
            // 
            this.lbl_net.AutoSize = true;
            this.lbl_net.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_net.Location = new System.Drawing.Point(30, 213);
            this.lbl_net.Name = "lbl_net";
            this.lbl_net.Size = new System.Drawing.Size(58, 20);
            this.lbl_net.TabIndex = 8;
            this.lbl_net.Text = "NET :-";
            this.lbl_net.Click += new System.EventHandler(this.lbl_net_Click);
            // 
            // tb_gross
            // 
            this.tb_gross.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_gross.Enabled = false;
            this.tb_gross.Location = new System.Drawing.Point(149, 140);
            this.tb_gross.Name = "tb_gross";
            this.tb_gross.Size = new System.Drawing.Size(198, 22);
            this.tb_gross.TabIndex = 72;
            this.tb_gross.Text = "0";
            this.tb_gross.TextChanged += new System.EventHandler(this.tb_gross_TextChanged);
            // 
            // lbl_gross
            // 
            this.lbl_gross.AutoSize = true;
            this.lbl_gross.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_gross.Location = new System.Drawing.Point(30, 139);
            this.lbl_gross.Name = "lbl_gross";
            this.lbl_gross.Size = new System.Drawing.Size(71, 20);
            this.lbl_gross.TabIndex = 6;
            this.lbl_gross.Text = "Gross :-";
            this.lbl_gross.Click += new System.EventHandler(this.lbl_gross_Click);
            // 
            // tb_tot_sgst
            // 
            this.tb_tot_sgst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_tot_sgst.Enabled = false;
            this.tb_tot_sgst.Location = new System.Drawing.Point(149, 102);
            this.tb_tot_sgst.Name = "tb_tot_sgst";
            this.tb_tot_sgst.Size = new System.Drawing.Size(198, 22);
            this.tb_tot_sgst.TabIndex = 55;
            this.tb_tot_sgst.Text = "0";
            this.tb_tot_sgst.TextChanged += new System.EventHandler(this.tb_tot_sgst_TextChanged);
            // 
            // lblsgst
            // 
            this.lblsgst.AutoSize = true;
            this.lblsgst.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsgst.Location = new System.Drawing.Point(30, 101);
            this.lblsgst.Name = "lblsgst";
            this.lblsgst.Size = new System.Drawing.Size(70, 20);
            this.lblsgst.TabIndex = 4;
            this.lblsgst.Text = "SGST :-";
            this.lblsgst.Click += new System.EventHandler(this.lblsgst_Click);
            // 
            // tb_tot_cgst
            // 
            this.tb_tot_cgst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_tot_cgst.Enabled = false;
            this.tb_tot_cgst.Location = new System.Drawing.Point(149, 62);
            this.tb_tot_cgst.Name = "tb_tot_cgst";
            this.tb_tot_cgst.Size = new System.Drawing.Size(198, 22);
            this.tb_tot_cgst.TabIndex = 98;
            this.tb_tot_cgst.Text = "0";
            this.tb_tot_cgst.TextChanged += new System.EventHandler(this.tb_tot_cgst_TextChanged);
            // 
            // lblcgst
            // 
            this.lblcgst.AllowDrop = true;
            this.lblcgst.AutoSize = true;
            this.lblcgst.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcgst.Location = new System.Drawing.Point(30, 62);
            this.lblcgst.Name = "lblcgst";
            this.lblcgst.Size = new System.Drawing.Size(71, 20);
            this.lblcgst.TabIndex = 2;
            this.lblcgst.Text = "CGST :-";
            this.lblcgst.Click += new System.EventHandler(this.lblcgst_Click);
            // 
            // tb_total
            // 
            this.tb_total.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_total.Enabled = false;
            this.tb_total.Location = new System.Drawing.Point(149, 27);
            this.tb_total.Name = "tb_total";
            this.tb_total.Size = new System.Drawing.Size(198, 22);
            this.tb_total.TabIndex = 98;
            this.tb_total.Text = "0";
            this.tb_total.TextChanged += new System.EventHandler(this.tb_total_TextChanged);
            // 
            // lbl_total
            // 
            this.lbl_total.AutoSize = true;
            this.lbl_total.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_total.Location = new System.Drawing.Point(30, 26);
            this.lbl_total.Name = "lbl_total";
            this.lbl_total.Size = new System.Drawing.Size(113, 20);
            this.lbl_total.TabIndex = 0;
            this.lbl_total.Text = "Grand Total :-";
            this.lbl_total.Click += new System.EventHandler(this.lbl_total_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.tb_sgst);
            this.panel2.Controls.Add(this.lbl_sgst);
            this.panel2.Controls.Add(this.tb_cgst);
            this.panel2.Controls.Add(this.lbl_cgst);
            this.panel2.Controls.Add(this.lbl_item);
            this.panel2.Controls.Add(this.tb_item);
            this.panel2.Controls.Add(this.tb_qty);
            this.panel2.Controls.Add(this.tb_rate);
            this.panel2.Controls.Add(this.btn_add);
            this.panel2.Controls.Add(this.lbl_rate);
            this.panel2.Controls.Add(this.lbl_qty);
            this.panel2.Location = new System.Drawing.Point(97, 261);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1001, 126);
            this.panel2.TabIndex = 3;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // tb_sgst
            // 
            this.tb_sgst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sgst.Enabled = false;
            this.tb_sgst.Location = new System.Drawing.Point(680, 80);
            this.tb_sgst.Name = "tb_sgst";
            this.tb_sgst.Size = new System.Drawing.Size(105, 22);
            this.tb_sgst.TabIndex = 9;
            this.tb_sgst.TextChanged += new System.EventHandler(this.tb_sgst_TextChanged);
            // 
            // lbl_sgst
            // 
            this.lbl_sgst.AutoSize = true;
            this.lbl_sgst.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sgst.Location = new System.Drawing.Point(604, 82);
            this.lbl_sgst.Name = "lbl_sgst";
            this.lbl_sgst.Size = new System.Drawing.Size(70, 20);
            this.lbl_sgst.TabIndex = 32;
            this.lbl_sgst.Text = "SGST :-";
            this.lbl_sgst.Click += new System.EventHandler(this.lbl_sgst_Click);
            // 
            // tb_cgst
            // 
            this.tb_cgst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_cgst.Enabled = false;
            this.tb_cgst.Location = new System.Drawing.Point(437, 80);
            this.tb_cgst.Name = "tb_cgst";
            this.tb_cgst.Size = new System.Drawing.Size(101, 22);
            this.tb_cgst.TabIndex = 8;
            this.tb_cgst.TextChanged += new System.EventHandler(this.tb_cgst_TextChanged);
            // 
            // lbl_cgst
            // 
            this.lbl_cgst.AutoSize = true;
            this.lbl_cgst.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cgst.Location = new System.Drawing.Point(360, 82);
            this.lbl_cgst.Name = "lbl_cgst";
            this.lbl_cgst.Size = new System.Drawing.Size(71, 20);
            this.lbl_cgst.TabIndex = 30;
            this.lbl_cgst.Text = "CGST :-";
            this.lbl_cgst.Click += new System.EventHandler(this.lbl_cgst_Click);
            // 
            // dt_purchase
            // 
            this.dt_purchase.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_purchase.Location = new System.Drawing.Point(1144, 136);
            this.dt_purchase.Name = "dt_purchase";
            this.dt_purchase.Size = new System.Drawing.Size(200, 26);
            this.dt_purchase.TabIndex = 33;
            this.dt_purchase.ValueChanged += new System.EventHandler(this.dt_purchase_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(612, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(356, 48);
            this.label1.TabIndex = 34;
            this.label1.Text = "Purchase Invoice";
            // 
            // Supplier_Bill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CausesValidation = false;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dt_purchase);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.lbl_bal);
            this.Controls.Add(this.tb_bal);
            this.Controls.Add(this.lbl_sup);
            this.Controls.Add(this.tb_sup);
            this.Controls.Add(this.lbl_bill_id);
            this.Controls.Add(this.tb_sid);
            this.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Name = "Supplier_Bill";
            this.Text = "Supplier_Bill";
            this.Load += new System.EventHandler(this.Supliers_Bill_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox tb_sid;
        private System.Windows.Forms.Label lbl_bill_id;
        private System.Windows.Forms.Label lbl_sup;
        private System.Windows.Forms.TextBox tb_sup;
        private System.Windows.Forms.Label lbl_bal;
        private System.Windows.Forms.TextBox tb_bal;
        private System.Windows.Forms.Label lbl_item;
        private System.Windows.Forms.TextBox tb_item;
        private System.Windows.Forms.Label lbl_rate;
        private System.Windows.Forms.TextBox tb_rate;
        private System.Windows.Forms.Label lbl_qty;
        private System.Windows.Forms.TextBox tb_qty;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_save;
       
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbl_total;
        private System.Windows.Forms.TextBox tb_tot_sgst;
        private System.Windows.Forms.Label lblsgst;
        private System.Windows.Forms.TextBox tb_tot_cgst;
        private System.Windows.Forms.Label lblcgst;
        private System.Windows.Forms.TextBox tb_total;
        private System.Windows.Forms.TextBox tb_sgst;
        private System.Windows.Forms.Label lbl_sgst;
        private System.Windows.Forms.TextBox tb_cgst;
        private System.Windows.Forms.Label lbl_cgst;
        private System.Windows.Forms.DataGridViewTextBoxColumn Item;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn CGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn SGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private System.Windows.Forms.TextBox tb_gross;
        private System.Windows.Forms.Label lbl_gross;
        private System.Windows.Forms.TextBox tb_disc;
        private System.Windows.Forms.Label lbl_Disc;
        private System.Windows.Forms.TextBox tb_net;
        private System.Windows.Forms.Label lbl_net;
        private System.Windows.Forms.DateTimePicker dt_purchase;
        private System.Windows.Forms.ComboBox cb_paymode;
        private System.Windows.Forms.Label lbl_mode;
        private System.Windows.Forms.ComboBox cb_status;
        private System.Windows.Forms.Label lbl_status;
        private System.Windows.Forms.Label lbl_details;
        private System.Windows.Forms.TextBox tb_details;
        private System.Windows.Forms.Label label1;
    }
}