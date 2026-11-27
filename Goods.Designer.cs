namespace Pravinkumar_Stores
{
    partial class Goods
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
            this.dg_goods = new System.Windows.Forms.DataGridView();
            this.lbl_gname = new System.Windows.Forms.Label();
            this.tb_gname = new System.Windows.Forms.TextBox();
            this.lbl_category = new System.Windows.Forms.Label();
            this.lbl_mfg = new System.Windows.Forms.Label();
            this.lbl_price = new System.Windows.Forms.Label();
            this.tb_price = new System.Windows.Forms.TextBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_remove = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.cb_category = new System.Windows.Forms.ComboBox();
            this.cb_mfg = new System.Windows.Forms.ComboBox();
            this.tb_gid = new System.Windows.Forms.TextBox();
            this.lbl_gid = new System.Windows.Forms.Label();
            this.goodslabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dg_goods)).BeginInit();
            this.SuspendLayout();
            // 
            // dg_goods
            // 
            this.dg_goods.AllowUserToOrderColumns = true;
            this.dg_goods.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dg_goods.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_goods.Location = new System.Drawing.Point(547, 253);
            this.dg_goods.Name = "dg_goods";
            this.dg_goods.RowHeadersWidth = 51;
            this.dg_goods.RowTemplate.Height = 24;
            this.dg_goods.Size = new System.Drawing.Size(803, 374);
            this.dg_goods.TabIndex = 0;
            this.dg_goods.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_goods_CellClick);
            this.dg_goods.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_goods_CellContentClick);
            // 
            // lbl_gname
            // 
            this.lbl_gname.AutoSize = true;
            this.lbl_gname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_gname.Location = new System.Drawing.Point(170, 316);
            this.lbl_gname.Name = "lbl_gname";
            this.lbl_gname.Size = new System.Drawing.Size(176, 29);
            this.lbl_gname.TabIndex = 1;
            this.lbl_gname.Text = "Goods Name :-";
            this.lbl_gname.Click += new System.EventHandler(this.label1_Click);
            // 
            // tb_gname
            // 
            this.tb_gname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_gname.Location = new System.Drawing.Point(364, 323);
            this.tb_gname.Name = "tb_gname";
            this.tb_gname.Size = new System.Drawing.Size(137, 22);
            this.tb_gname.TabIndex = 2;
            this.tb_gname.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lbl_category
            // 
            this.lbl_category.AutoSize = true;
            this.lbl_category.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_category.Location = new System.Drawing.Point(170, 386);
            this.lbl_category.Name = "lbl_category";
            this.lbl_category.Size = new System.Drawing.Size(130, 29);
            this.lbl_category.TabIndex = 3;
            this.lbl_category.Text = "Category :-";
            this.lbl_category.Click += new System.EventHandler(this.lbl_category_Click);
            // 
            // lbl_mfg
            // 
            this.lbl_mfg.AutoSize = true;
            this.lbl_mfg.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mfg.Location = new System.Drawing.Point(174, 455);
            this.lbl_mfg.Name = "lbl_mfg";
            this.lbl_mfg.Size = new System.Drawing.Size(172, 29);
            this.lbl_mfg.TabIndex = 5;
            this.lbl_mfg.Text = "Manufacturer :-";
            // 
            // lbl_price
            // 
            this.lbl_price.AutoSize = true;
            this.lbl_price.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_price.Location = new System.Drawing.Point(174, 526);
            this.lbl_price.Name = "lbl_price";
            this.lbl_price.Size = new System.Drawing.Size(89, 29);
            this.lbl_price.TabIndex = 9;
            this.lbl_price.Text = "Price :-";
            this.lbl_price.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // tb_price
            // 
            this.tb_price.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_price.Location = new System.Drawing.Point(364, 533);
            this.tb_price.Name = "tb_price";
            this.tb_price.Size = new System.Drawing.Size(137, 22);
            this.tb_price.TabIndex = 6;
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.SystemColors.Window;
            this.btn_add.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_add.FlatAppearance.BorderSize = 2;
            this.btn_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_add.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.Location = new System.Drawing.Point(179, 589);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(89, 36);
            this.btn_add.TabIndex = 7;
            this.btn_add.Text = "Add";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_remove
            // 
            this.btn_remove.BackColor = System.Drawing.SystemColors.Window;
            this.btn_remove.Enabled = false;
            this.btn_remove.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_remove.FlatAppearance.BorderSize = 2;
            this.btn_remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_remove.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_remove.Location = new System.Drawing.Point(293, 589);
            this.btn_remove.Name = "btn_remove";
            this.btn_remove.Size = new System.Drawing.Size(89, 36);
            this.btn_remove.TabIndex = 8;
            this.btn_remove.Text = "Remove";
            this.btn_remove.UseVisualStyleBackColor = false;
            this.btn_remove.Click += new System.EventHandler(this.btn_remove_Click);
            // 
            // btn_edit
            // 
            this.btn_edit.BackColor = System.Drawing.SystemColors.Window;
            this.btn_edit.Enabled = false;
            this.btn_edit.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_edit.FlatAppearance.BorderSize = 2;
            this.btn_edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_edit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_edit.Location = new System.Drawing.Point(411, 589);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(90, 36);
            this.btn_edit.TabIndex = 9;
            this.btn_edit.Text = "Edit";
            this.btn_edit.UseVisualStyleBackColor = false;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // cb_category
            // 
            this.cb_category.FormattingEnabled = true;
            this.cb_category.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cb_category.Items.AddRange(new object[] {
            "Baby products",
            "Bakery namkeen",
            "Beauty and grooming",
            "Biscuits",
            "Chocolates",
            "Dairy products",
            "Household supplies",
            "Ice-cream and beverages",
            "Others",
            "Packaged food",
            "Pooja materials",
            "Sanitary products",
            "Spices and condiments",
            "Stationery"});
            this.cb_category.Location = new System.Drawing.Point(364, 393);
            this.cb_category.Name = "cb_category";
            this.cb_category.Size = new System.Drawing.Size(137, 24);
            this.cb_category.TabIndex = 3;
            // 
            // cb_mfg
            // 
            this.cb_mfg.FormattingEnabled = true;
            this.cb_mfg.Items.AddRange(new object[] {
            "Apsara",
            "Britannia",
            "Cadbury",
            "Chakote",
            "Hide and seek",
            "Maggi",
            "Parle G",
            "Patanjali",
            "Sunfeast",
            "Pampers",
            "Sofy",
            "Cycle"});
            this.cb_mfg.Location = new System.Drawing.Point(364, 462);
            this.cb_mfg.Name = "cb_mfg";
            this.cb_mfg.Size = new System.Drawing.Size(137, 24);
            this.cb_mfg.TabIndex = 4;
            // 
            // tb_gid
            // 
            this.tb_gid.BackColor = System.Drawing.SystemColors.Window;
            this.tb_gid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_gid.Enabled = false;
            this.tb_gid.Location = new System.Drawing.Point(364, 253);
            this.tb_gid.Name = "tb_gid";
            this.tb_gid.Size = new System.Drawing.Size(137, 22);
            this.tb_gid.TabIndex = 1;
            this.tb_gid.TextChanged += new System.EventHandler(this.tb_gid_TextChanged);
            // 
            // lbl_gid
            // 
            this.lbl_gid.AutoSize = true;
            this.lbl_gid.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_gid.Location = new System.Drawing.Point(170, 246);
            this.lbl_gid.Name = "lbl_gid";
            this.lbl_gid.Size = new System.Drawing.Size(131, 29);
            this.lbl_gid.TabIndex = 16;
            this.lbl_gid.Text = "Goods  Id:-";
            // 
            // goodslabel
            // 
            this.goodslabel.AutoSize = true;
            this.goodslabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.goodslabel.Location = new System.Drawing.Point(600, 77);
            this.goodslabel.Name = "goodslabel";
            this.goodslabel.Size = new System.Drawing.Size(381, 48);
            this.goodslabel.TabIndex = 17;
            this.goodslabel.Text = "Goods Information";
            // 
            // Goods
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.goodslabel);
            this.Controls.Add(this.tb_gid);
            this.Controls.Add(this.lbl_gid);
            this.Controls.Add(this.cb_mfg);
            this.Controls.Add(this.cb_category);
            this.Controls.Add(this.dg_goods);
            this.Controls.Add(this.btn_edit);
            this.Controls.Add(this.btn_remove);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.tb_price);
            this.Controls.Add(this.lbl_price);
            this.Controls.Add(this.lbl_mfg);
            this.Controls.Add(this.lbl_category);
            this.Controls.Add(this.tb_gname);
            this.Controls.Add(this.lbl_gname);
            this.Name = "Goods";
            this.Text = "Goods";
            this.Load += new System.EventHandler(this.Goods_Load);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Goods_MouseClick);
            ((System.ComponentModel.ISupportInitialize)(this.dg_goods)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dg_goods;
        private System.Windows.Forms.Label lbl_gname;
        private System.Windows.Forms.TextBox tb_gname;
        private System.Windows.Forms.Label lbl_category;
        private System.Windows.Forms.Label lbl_mfg;
        private System.Windows.Forms.Label lbl_price;
        private System.Windows.Forms.TextBox tb_price;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_remove;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.ComboBox cb_category;
        private System.Windows.Forms.ComboBox cb_mfg;
        private System.Windows.Forms.TextBox tb_gid;
        private System.Windows.Forms.Label lbl_gid;
        private System.Windows.Forms.Label goodslabel;
    }
}