namespace Pravinkumar_Stores
{
    partial class GST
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
            this.dg_gst = new System.Windows.Forms.DataGridView();
            this.lbl_gid = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tb_category = new System.Windows.Forms.TextBox();
            this.tb_gst = new System.Windows.Forms.TextBox();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_remove = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.lbl_gst = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dg_gst)).BeginInit();
            this.SuspendLayout();
            // 
            // dg_gst
            // 
            this.dg_gst.AllowUserToOrderColumns = true;
            this.dg_gst.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dg_gst.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg_gst.Location = new System.Drawing.Point(653, 234);
            this.dg_gst.Name = "dg_gst";
            this.dg_gst.RowHeadersWidth = 51;
            this.dg_gst.RowTemplate.Height = 24;
            this.dg_gst.Size = new System.Drawing.Size(559, 437);
            this.dg_gst.TabIndex = 0;
            this.dg_gst.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dg_gst_CellClick);
            this.dg_gst.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lbl_gid
            // 
            this.lbl_gid.AutoSize = true;
            this.lbl_gid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_gid.Location = new System.Drawing.Point(311, 234);
            this.lbl_gid.Name = "lbl_gid";
            this.lbl_gid.Size = new System.Drawing.Size(136, 20);
            this.lbl_gid.TabIndex = 17;
            this.lbl_gid.Text = "Category Name:-";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(311, 287);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 20);
            this.label1.TabIndex = 18;
            this.label1.Text = "GST percentage:-";
            // 
            // tb_category
            // 
            this.tb_category.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_category.Location = new System.Drawing.Point(467, 234);
            this.tb_category.Name = "tb_category";
            this.tb_category.Size = new System.Drawing.Size(137, 22);
            this.tb_category.TabIndex = 19;
            // 
            // tb_gst
            // 
            this.tb_gst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_gst.Location = new System.Drawing.Point(467, 287);
            this.tb_gst.Name = "tb_gst";
            this.tb_gst.Size = new System.Drawing.Size(137, 22);
            this.tb_gst.TabIndex = 20;
            // 
            // btn_edit
            // 
            this.btn_edit.BackColor = System.Drawing.SystemColors.Window;
            this.btn_edit.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_edit.FlatAppearance.BorderSize = 2;
            this.btn_edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_edit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_edit.Location = new System.Drawing.Point(530, 364);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(90, 36);
            this.btn_edit.TabIndex = 23;
            this.btn_edit.Text = "Edit";
            this.btn_edit.UseVisualStyleBackColor = false;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // btn_remove
            // 
            this.btn_remove.BackColor = System.Drawing.SystemColors.Window;
            this.btn_remove.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_remove.FlatAppearance.BorderSize = 2;
            this.btn_remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_remove.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_remove.Location = new System.Drawing.Point(412, 364);
            this.btn_remove.Name = "btn_remove";
            this.btn_remove.Size = new System.Drawing.Size(89, 36);
            this.btn_remove.TabIndex = 22;
            this.btn_remove.Text = "Remove";
            this.btn_remove.UseVisualStyleBackColor = false;
            this.btn_remove.Click += new System.EventHandler(this.btn_remove_Click);
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.SystemColors.Window;
            this.btn_add.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_add.FlatAppearance.BorderSize = 2;
            this.btn_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_add.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.Location = new System.Drawing.Point(298, 364);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(89, 36);
            this.btn_add.TabIndex = 21;
            this.btn_add.Text = "Add";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // lbl_gst
            // 
            this.lbl_gst.AutoSize = true;
            this.lbl_gst.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_gst.Location = new System.Drawing.Point(745, 71);
            this.lbl_gst.Name = "lbl_gst";
            this.lbl_gst.Size = new System.Drawing.Size(110, 48);
            this.lbl_gst.TabIndex = 24;
            this.lbl_gst.Text = "GST";
            // 
            // GST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.lbl_gst);
            this.Controls.Add(this.btn_edit);
            this.Controls.Add(this.btn_remove);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.tb_gst);
            this.Controls.Add(this.tb_category);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_gid);
            this.Controls.Add(this.dg_gst);
            this.Name = "GST";
            this.Text = "GST";
            this.Load += new System.EventHandler(this.GST_Load);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.GST_MouseClick);
            ((System.ComponentModel.ISupportInitialize)(this.dg_gst)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dg_gst;
        private System.Windows.Forms.Label lbl_gid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tb_category;
        private System.Windows.Forms.TextBox tb_gst;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_remove;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Label lbl_gst;
    }
}