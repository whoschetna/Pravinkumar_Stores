namespace Pravinkumar_Stores
{
    partial class Suppliers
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
            this.dg_suppliers = new System.Windows.Forms.DataGridView();
            this.lbl_sup_name = new System.Windows.Forms.Label();
            this.tb_sup_name = new System.Windows.Forms.TextBox();
            this.lbl_sup_prsn = new System.Windows.Forms.Label();
            this.tb_sup_prsn = new System.Windows.Forms.TextBox();
            this.lbl_sup_phn = new System.Windows.Forms.Label();
            this.tb_sup_phn = new System.Windows.Forms.TextBox();
            this.lbl_sup_phn2 = new System.Windows.Forms.Label();
            this.tb_sup_phn2 = new System.Windows.Forms.TextBox();
            this.lbl_sup_addr = new System.Windows.Forms.Label();
            this.lbl_sup_email = new System.Windows.Forms.Label();
            this.tb_sup_email = new System.Windows.Forms.TextBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_remove = new System.Windows.Forms.Button();
            this.tb_sid = new System.Windows.Forms.TextBox();
            this.lbl_sid = new System.Windows.Forms.Label();
            this.btn_edit = new System.Windows.Forms.Button();
            this.tb_sup_addr = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_ph_var = new System.Windows.Forms.Label();
            this.lbl_ph_var1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dg_suppliers)).BeginInit();
            this.SuspendLayout();
            // 
            // dg_suppliers
            // 
            this.dg_suppliers.AllowUserToOrderColumns = true;
            this.dg_suppliers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dg_suppliers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_suppliers.Location = new System.Drawing.Point(533, 200);
            this.dg_suppliers.Name = "dg_suppliers";
            this.dg_suppliers.RowHeadersWidth = 51;
            this.dg_suppliers.RowTemplate.Height = 24;
            this.dg_suppliers.Size = new System.Drawing.Size(928, 453);
            this.dg_suppliers.TabIndex = 0;
            this.dg_suppliers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_suppliers_CellClick);
            this.dg_suppliers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_suppliers_CellContentClick);
            this.dg_suppliers.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dg_suppliers_MouseClick);
            // 
            // lbl_sup_name
            // 
            this.lbl_sup_name.AutoSize = true;
            this.lbl_sup_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sup_name.Location = new System.Drawing.Point(106, 252);
            this.lbl_sup_name.Name = "lbl_sup_name";
            this.lbl_sup_name.Size = new System.Drawing.Size(86, 20);
            this.lbl_sup_name.TabIndex = 1;
            this.lbl_sup_name.Text = "Supplier :-";
            // 
            // tb_sup_name
            // 
            this.tb_sup_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sup_name.Location = new System.Drawing.Point(252, 250);
            this.tb_sup_name.Name = "tb_sup_name";
            this.tb_sup_name.Size = new System.Drawing.Size(188, 22);
            this.tb_sup_name.TabIndex = 2;
            this.tb_sup_name.TextChanged += new System.EventHandler(this.tb_sup_name_TextChanged);
            // 
            // lbl_sup_prsn
            // 
            this.lbl_sup_prsn.AutoSize = true;
            this.lbl_sup_prsn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sup_prsn.Location = new System.Drawing.Point(106, 302);
            this.lbl_sup_prsn.Name = "lbl_sup_prsn";
            this.lbl_sup_prsn.Size = new System.Drawing.Size(145, 20);
            this.lbl_sup_prsn.TabIndex = 3;
            this.lbl_sup_prsn.Text = "Supplier\'s name :-";
            // 
            // tb_sup_prsn
            // 
            this.tb_sup_prsn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sup_prsn.Location = new System.Drawing.Point(252, 300);
            this.tb_sup_prsn.Name = "tb_sup_prsn";
            this.tb_sup_prsn.Size = new System.Drawing.Size(188, 22);
            this.tb_sup_prsn.TabIndex = 3;
            this.tb_sup_prsn.TextChanged += new System.EventHandler(this.tb_sup_prsn_TextChanged);
            // 
            // lbl_sup_phn
            // 
            this.lbl_sup_phn.AutoSize = true;
            this.lbl_sup_phn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sup_phn.Location = new System.Drawing.Point(106, 352);
            this.lbl_sup_phn.Name = "lbl_sup_phn";
            this.lbl_sup_phn.Size = new System.Drawing.Size(102, 20);
            this.lbl_sup_phn.TabIndex = 5;
            this.lbl_sup_phn.Text = "Phone No. :-";
            this.lbl_sup_phn.Click += new System.EventHandler(this.label1_Click);
            // 
            // tb_sup_phn
            // 
            this.tb_sup_phn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sup_phn.Location = new System.Drawing.Point(252, 350);
            this.tb_sup_phn.Name = "tb_sup_phn";
            this.tb_sup_phn.Size = new System.Drawing.Size(188, 22);
            this.tb_sup_phn.TabIndex = 4;
            this.tb_sup_phn.TextChanged += new System.EventHandler(this.tb_sup_phn_TextChanged);
            // 
            // lbl_sup_phn2
            // 
            this.lbl_sup_phn2.AutoSize = true;
            this.lbl_sup_phn2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sup_phn2.Location = new System.Drawing.Point(106, 401);
            this.lbl_sup_phn2.Name = "lbl_sup_phn2";
            this.lbl_sup_phn2.Size = new System.Drawing.Size(116, 20);
            this.lbl_sup_phn2.TabIndex = 7;
            this.lbl_sup_phn2.Text = "Phone No. 2 :-";
            // 
            // tb_sup_phn2
            // 
            this.tb_sup_phn2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sup_phn2.Location = new System.Drawing.Point(252, 399);
            this.tb_sup_phn2.Name = "tb_sup_phn2";
            this.tb_sup_phn2.Size = new System.Drawing.Size(188, 22);
            this.tb_sup_phn2.TabIndex = 5;
            this.tb_sup_phn2.TextChanged += new System.EventHandler(this.tb_sup_phn2_TextChanged);
            // 
            // lbl_sup_addr
            // 
            this.lbl_sup_addr.AutoSize = true;
            this.lbl_sup_addr.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sup_addr.Location = new System.Drawing.Point(106, 451);
            this.lbl_sup_addr.Name = "lbl_sup_addr";
            this.lbl_sup_addr.Size = new System.Drawing.Size(87, 20);
            this.lbl_sup_addr.TabIndex = 9;
            this.lbl_sup_addr.Text = "Address :-";
            // 
            // lbl_sup_email
            // 
            this.lbl_sup_email.AutoSize = true;
            this.lbl_sup_email.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sup_email.Location = new System.Drawing.Point(106, 560);
            this.lbl_sup_email.Name = "lbl_sup_email";
            this.lbl_sup_email.Size = new System.Drawing.Size(67, 20);
            this.lbl_sup_email.TabIndex = 11;
            this.lbl_sup_email.Text = "Email :-";
            // 
            // tb_sup_email
            // 
            this.tb_sup_email.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sup_email.Location = new System.Drawing.Point(252, 558);
            this.tb_sup_email.Name = "tb_sup_email";
            this.tb_sup_email.Size = new System.Drawing.Size(188, 22);
            this.tb_sup_email.TabIndex = 7;
            this.tb_sup_email.TextChanged += new System.EventHandler(this.tb_sup_email_TextChanged);
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.SystemColors.Window;
            this.btn_add.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_add.FlatAppearance.BorderSize = 2;
            this.btn_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_add.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.Location = new System.Drawing.Point(112, 615);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(98, 38);
            this.btn_add.TabIndex = 10;
            this.btn_add.Text = "Add";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click_1);
            // 
            // btn_remove
            // 
            this.btn_remove.BackColor = System.Drawing.SystemColors.Window;
            this.btn_remove.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_remove.FlatAppearance.BorderSize = 2;
            this.btn_remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_remove.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_remove.Location = new System.Drawing.Point(227, 615);
            this.btn_remove.Name = "btn_remove";
            this.btn_remove.Size = new System.Drawing.Size(97, 38);
            this.btn_remove.TabIndex = 12;
            this.btn_remove.Text = "Remove";
            this.btn_remove.UseVisualStyleBackColor = false;
            this.btn_remove.Click += new System.EventHandler(this.btn_remove_Click);
            // 
            // tb_sid
            // 
            this.tb_sid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sid.Enabled = false;
            this.tb_sid.Location = new System.Drawing.Point(252, 200);
            this.tb_sid.Name = "tb_sid";
            this.tb_sid.Size = new System.Drawing.Size(188, 22);
            this.tb_sid.TabIndex = 1;
            this.tb_sid.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lbl_sid
            // 
            this.lbl_sid.AutoSize = true;
            this.lbl_sid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sid.Location = new System.Drawing.Point(106, 202);
            this.lbl_sid.Name = "lbl_sid";
            this.lbl_sid.Size = new System.Drawing.Size(104, 20);
            this.lbl_sid.TabIndex = 15;
            this.lbl_sid.Text = "Supplier id :-";
            this.lbl_sid.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // btn_edit
            // 
            this.btn_edit.BackColor = System.Drawing.SystemColors.Window;
            this.btn_edit.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_edit.FlatAppearance.BorderSize = 2;
            this.btn_edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_edit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_edit.Location = new System.Drawing.Point(343, 615);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(97, 38);
            this.btn_edit.TabIndex = 14;
            this.btn_edit.Text = "Edit";
            this.btn_edit.UseVisualStyleBackColor = false;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // tb_sup_addr
            // 
            this.tb_sup_addr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_sup_addr.Location = new System.Drawing.Point(253, 451);
            this.tb_sup_addr.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_sup_addr.Multiline = true;
            this.tb_sup_addr.Name = "tb_sup_addr";
            this.tb_sup_addr.Size = new System.Drawing.Size(187, 79);
            this.tb_sup_addr.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(582, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(446, 48);
            this.label1.TabIndex = 16;
            this.label1.Text = "Supplier\'s Information";
            // 
            // lbl_ph_var
            // 
            this.lbl_ph_var.AutoSize = true;
            this.lbl_ph_var.ForeColor = System.Drawing.Color.Red;
            this.lbl_ph_var.Location = new System.Drawing.Point(207, 380);
            this.lbl_ph_var.Name = "lbl_ph_var";
            this.lbl_ph_var.Size = new System.Drawing.Size(154, 16);
            this.lbl_ph_var.TabIndex = 17;
            this.lbl_ph_var.Text = "Please Enter Correct No.";
            this.lbl_ph_var.Visible = false;
            this.lbl_ph_var.Click += new System.EventHandler(this.lbl_ph_var_Click);
            // 
            // lbl_ph_var1
            // 
            this.lbl_ph_var1.AutoSize = true;
            this.lbl_ph_var1.ForeColor = System.Drawing.Color.Red;
            this.lbl_ph_var1.Location = new System.Drawing.Point(207, 429);
            this.lbl_ph_var1.Name = "lbl_ph_var1";
            this.lbl_ph_var1.Size = new System.Drawing.Size(154, 16);
            this.lbl_ph_var1.TabIndex = 18;
            this.lbl_ph_var1.Text = "Please Enter Correct No.";
            this.lbl_ph_var1.Visible = false;
            // 
            // Suppliers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.lbl_ph_var1);
            this.Controls.Add(this.lbl_ph_var);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tb_sup_addr);
            this.Controls.Add(this.btn_edit);
            this.Controls.Add(this.tb_sid);
            this.Controls.Add(this.lbl_sid);
            this.Controls.Add(this.btn_remove);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.tb_sup_email);
            this.Controls.Add(this.lbl_sup_email);
            this.Controls.Add(this.lbl_sup_addr);
            this.Controls.Add(this.tb_sup_phn2);
            this.Controls.Add(this.lbl_sup_phn2);
            this.Controls.Add(this.tb_sup_phn);
            this.Controls.Add(this.lbl_sup_phn);
            this.Controls.Add(this.tb_sup_prsn);
            this.Controls.Add(this.lbl_sup_prsn);
            this.Controls.Add(this.tb_sup_name);
            this.Controls.Add(this.lbl_sup_name);
            this.Controls.Add(this.dg_suppliers);
            this.Name = "Suppliers";
            this.Text = "Suppliers";
            this.Load += new System.EventHandler(this.Suppliers_Load);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Suppliers_MouseClick);
            ((System.ComponentModel.ISupportInitialize)(this.dg_suppliers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dg_suppliers;
        private System.Windows.Forms.Label lbl_sup_name;
        private System.Windows.Forms.TextBox tb_sup_name;
        private System.Windows.Forms.Label lbl_sup_prsn;
        private System.Windows.Forms.TextBox tb_sup_prsn;
        private System.Windows.Forms.Label lbl_sup_phn;
        private System.Windows.Forms.TextBox tb_sup_phn;
        private System.Windows.Forms.Label lbl_sup_phn2;
        private System.Windows.Forms.TextBox tb_sup_phn2;
        private System.Windows.Forms.Label lbl_sup_addr;
        private System.Windows.Forms.Label lbl_sup_email;
        private System.Windows.Forms.TextBox tb_sup_email;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_remove;
        private System.Windows.Forms.TextBox tb_sid;
        private System.Windows.Forms.Label lbl_sid;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.TextBox tb_sup_addr;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_ph_var;
        private System.Windows.Forms.Label lbl_ph_var1;
    }
}